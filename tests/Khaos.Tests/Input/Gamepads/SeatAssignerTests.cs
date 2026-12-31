// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Gamepads;

namespace KappaDuck.Khaos.Tests.Input.Gamepads;

internal sealed class SeatAssignerTests
{
    private static readonly GamepadIdentity _playStation = new(2, 0, string.Empty, null);
    private static readonly GamepadIdentity _xbox = new(1, 0, string.Empty, null);
    private static readonly GamepadIdentity _xboxOfAlice = new(1, 0, string.Empty, "alice");
    private static readonly GamepadIdentity _xboxOfBob = new(1, 0, string.Empty, "bob");
    private static readonly GamepadIdentity _xboxOfCarol = new(1, 0, string.Empty, "carol");

    private readonly SeatAssigner _seats = new();

    [Test]
    public async Task AssignShouldGiveTheFirstSeatToTheFirstGamepad()
    {
        int seat = _seats.Assign(10, in _xbox);

        await seat.Should().BeZero();
    }

    [Test]
    public async Task AssignShouldGiveTheNextSeatToASecondGamepad()
    {
        _ = _seats.Assign(10, in _xbox);

        int seat = _seats.Assign(11, in _playStation);

        await seat.Should().BeEqualTo(1);
    }

    [Test]
    public async Task AssignShouldReturnMinusOneWhenEverySeatIsTaken()
    {
        _ = _seats.Assign(10, in _xbox);
        _ = _seats.Assign(11, in _xbox);
        _ = _seats.Assign(12, in _xbox);
        _ = _seats.Assign(13, in _xbox);

        int seat = _seats.Assign(14, in _xbox);

        await seat.Should().BeEqualTo(-1);
    }

    [Test]
    public async Task AssignShouldReturnMinusOneForAGamepadThatAlreadyHasASeat()
    {
        _ = _seats.Assign(10, in _xbox);

        int seat = _seats.Assign(10, in _xbox);

        await seat.Should().BeEqualTo(-1);
    }

    [Test]
    public async Task SeatOfShouldReturnMinusOneForAGamepadWithoutASeat()
    {
        int seat = _seats.SeatOf(10);

        await seat.Should().BeEqualTo(-1);
    }

    [Test]
    public async Task SeatOfShouldNotTakeAnEmptySeatForAGamepadWithoutANumber()
    {
        int seat = _seats.SeatOf(0);

        await seat.Should().BeEqualTo(-1);
    }

    [Test]
    public async Task SeatOfShouldReturnTheSeatOfTheGamepad()
    {
        _ = _seats.Assign(10, in _xbox);
        _ = _seats.Assign(11, in _playStation);

        int seat = _seats.SeatOf(11);

        await seat.Should().BeEqualTo(1);
    }

    [Test]
    public async Task SeatOfShouldReturnMinusOneOnceTheSeatIsVacated()
    {
        _ = _seats.Assign(10, in _xbox);

        _seats.Vacate(0);

        int seat = _seats.SeatOf(10);

        await seat.Should().BeEqualTo(-1);
    }

    [Test]
    public async Task AssignShouldKeepTheSeatOfAGamepadThatLeftForIt()
    {
        _ = _seats.Assign(10, in _xbox);
        _ = _seats.Assign(11, in _xbox);
        _seats.Vacate(0);

        int seat = _seats.Assign(12, in _playStation);

        await seat.Should().BeEqualTo(2);
    }

    [Test]
    public async Task AssignShouldGiveAVacatedSeatToANewGamepadOnceEverySeatWasUsed()
    {
        _ = _seats.Assign(10, in _xbox);
        _ = _seats.Assign(11, in _xbox);
        _ = _seats.Assign(12, in _xbox);
        _ = _seats.Assign(13, in _xbox);
        _seats.Vacate(0);

        int seat = _seats.Assign(14, in _playStation);

        await seat.Should().BeZero();
    }

    [Test]
    public async Task AssignShouldGiveItsSeatBackToAGamepadOfTheSameModel()
    {
        _ = _seats.Assign(10, in _xbox);
        _ = _seats.Assign(11, in _playStation);
        _seats.Vacate(0);
        _seats.Vacate(1);

        int seat = _seats.Assign(12, in _playStation);

        await seat.Should().BeEqualTo(1);
    }

    [Test]
    public async Task AssignShouldGiveItsSeatBackToTheSameModelUnderAnotherName()
    {
        GamepadIdentity left = new(1, 0, "Xbox Controller", null);
        GamepadIdentity arrives = new(1, 0, "Xbox Wireless Controller", null);
        _ = _seats.Assign(10, in left);
        _seats.Vacate(0);

        int seat = _seats.Assign(11, in arrives);

        await seat.Should().BeZero();
    }

    [Test]
    public async Task AssignShouldGiveTheLowestSeatOfItsModelToAGamepadWithoutASerial()
    {
        _ = _seats.Assign(10, in _playStation);
        _ = _seats.Assign(11, in _xbox);
        _ = _seats.Assign(12, in _xbox);
        _seats.Vacate(0);
        _seats.Vacate(1);
        _seats.Vacate(2);

        int seat = _seats.Assign(13, in _xbox);

        await seat.Should().BeEqualTo(1);
    }

    [Test]
    public async Task AssignShouldGiveItsSeatBackToAGamepadWithTheSameSerial()
    {
        _ = _seats.Assign(10, in _xboxOfAlice);
        _ = _seats.Assign(11, in _xboxOfBob);
        _seats.Vacate(0);
        _seats.Vacate(1);

        int seat = _seats.Assign(12, in _xboxOfBob);

        await seat.Should().BeEqualTo(1);
    }

    [Test]
    public async Task AssignShouldGiveTheLowestSeatOfItsModelToAGamepadWithAnotherSerial()
    {
        _ = _seats.Assign(10, in _xboxOfAlice);
        _ = _seats.Assign(11, in _xboxOfBob);
        _seats.Vacate(0);
        _seats.Vacate(1);

        int seat = _seats.Assign(12, in _xboxOfCarol);

        await seat.Should().BeZero();
    }

    [Test]
    public async Task AssignShouldNotGiveASeatThatIsStillTaken()
    {
        _ = _seats.Assign(10, in _xboxOfAlice);
        _ = _seats.Assign(11, in _playStation);
        _seats.Vacate(1);

        int seat = _seats.Assign(12, in _xboxOfAlice);

        await seat.Should().BeEqualTo(2);
    }

    [Test]
    public async Task AssignShouldGiveASeatAgainToAGamepadThatLeft()
    {
        _ = _seats.Assign(10, in _xbox);
        _seats.Vacate(0);

        int seat = _seats.Assign(10, in _xbox);

        await seat.Should().BeZero();
    }

    [Test]
    public async Task AssignShouldNotGiveTheSeatOfAnUnknownGamepadToAnotherOne()
    {
        GamepadIdentity left = new(0, 0, "Pond Pad", null);
        GamepadIdentity arrives = new(0, 0, "Meadow Pad", null);
        _ = _seats.Assign(10, in left);
        _seats.Vacate(0);

        int seat = _seats.Assign(11, in arrives);

        await seat.Should().BeEqualTo(1);
    }
}
