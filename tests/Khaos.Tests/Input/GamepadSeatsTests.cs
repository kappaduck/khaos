// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using System.Diagnostics;
using System.Reflection;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class GamepadSeatsTests
{
    private static readonly int[] _everySeat = [0, 1, 2, 3];

    private readonly GamepadSeats _gamepads = new();

    public static IEnumerable<Func<Event>> EventsPastTheLastSeat { get; } =
    [
        static () => new Event(new GamepadAxisMoved(4, GamepadAxis.LeftX, 1f)),
        static () => new Event(new GamepadButtonPressed(4, GamepadButton.South)),
        static () => new Event(new GamepadButtonReleased(4, GamepadButton.South)),
        static () => new Event(new GamepadConnected(4)),
        static () => new Event(new GamepadDisconnected(4))
    ];

    [Test]
    public async Task CountShouldBeFour()
    {
        int count = _gamepads.Count;

        await count.Should().BeEqualTo(4);
    }

    [Test]
    public async Task IndexerShouldReturnTheGamepadOfTheSeat()
    {
        Gamepad gamepad = _gamepads[3];

        await gamepad.Seat.Should().BeEqualTo(3);
    }

    [Test]
    public async Task IndexerShouldReturnTheSameGamepadEveryTime()
    {
        Gamepad first = _gamepads[1];

        Gamepad second = _gamepads[1];

        await second.Should().BeSameReferenceAs(first);
    }

    [Test]
    public async Task IndexerShouldThrowPastTheLastSeat()
    {
        await Assert.That(() => _gamepads[4])
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task IndexerShouldThrowBelowTheFirstSeat()
    {
        await Assert.That(() => _gamepads[-1])
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task GetEnumeratorShouldVisitTheSeatsInOrder()
    {
        List<int> visited = [];

        foreach (Gamepad gamepad in _gamepads)
            visited.Add(gamepad.Seat);

        await visited.Should().BeEquivalentTo(_everySeat, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task GetEnumeratorShouldVisitTheSeatsInOrderThroughTheInterface()
    {
        IEnumerable<Gamepad> gamepads = _gamepads;
        List<int> visited = [];

        foreach (Gamepad gamepad in gamepads)
            visited.Add(gamepad.Seat);

        await visited.Should().BeEquivalentTo(_everySeat, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ConnectedCountShouldBeZeroBeforeAnyGamepad()
    {
        int connected = _gamepads.ConnectedCount;

        await connected.Should().BeZero();
    }

    [Test]
    public async Task ApplyShouldConnectTheGamepadOfTheSeat()
    {
        _gamepads.Apply(new Event(new GamepadConnected(1)));

        bool connected = _gamepads[1].Connected;

        await connected.Should().BeTrue();
    }

    [Test]
    public async Task ApplyShouldLeaveTheOtherSeatsAlone()
    {
        _gamepads.Apply(new Event(new GamepadConnected(1)));

        bool connected = _gamepads[0].Connected;

        await connected.Should().BeFalse();
    }

    [Test]
    public async Task ConnectedCountShouldCountTheGamepadsThatAreConnected()
    {
        _gamepads.Apply(new Event(new GamepadConnected(0)));
        _gamepads.Apply(new Event(new GamepadConnected(2)));

        int connected = _gamepads.ConnectedCount;

        await connected.Should().BeEqualTo(2);
    }

    [Test]
    public async Task FirstConnectedShouldBeTheFirstSeatWhileNoGamepadIsConnected()
    {
        Gamepad gamepad = _gamepads.FirstConnected;

        await gamepad.Seat.Should().BeZero();
    }

    [Test]
    public async Task FirstConnectedShouldBeTheConnectedGamepadOfTheLowestSeat()
    {
        _gamepads.Apply(new Event(new GamepadConnected(3)));
        _gamepads.Apply(new Event(new GamepadConnected(1)));

        Gamepad gamepad = _gamepads.FirstConnected;

        await gamepad.Seat.Should().BeEqualTo(1);
    }

    [Test]
    public async Task FirstConnectedShouldBeTheNextGamepadOnceTheFirstOneLeaves()
    {
        _gamepads.Apply(new Event(new GamepadConnected(0)));
        _gamepads.Apply(new Event(new GamepadConnected(2)));
        _gamepads.Apply(new Event(new GamepadDisconnected(0)));

        Gamepad gamepad = _gamepads.FirstConnected;

        await gamepad.Seat.Should().BeEqualTo(2);
    }

    [Test]
    public async Task ApplyShouldDisconnectTheGamepadOfTheSeat()
    {
        _gamepads.Apply(new Event(new GamepadConnected(1)));

        Event disconnected = new(new GamepadDisconnected(1));
        _gamepads.Apply(in disconnected);

        await _gamepads[1].Connected.Should().BeFalse();
    }

    [Test]
    public async Task ApplyShouldPressTheButtonOfTheSeat()
    {
        _gamepads.Apply(new Event(new GamepadButtonPressed(2, GamepadButton.South)));

        bool down = _gamepads[2].IsDown(GamepadButton.South);

        await down.Should().BeTrue();
    }

    [Test]
    public async Task ApplyShouldReleaseTheButtonOfTheSeat()
    {
        _gamepads.Apply(new Event(new GamepadButtonPressed(2, GamepadButton.South)));

        Event released = new(new GamepadButtonReleased(2, GamepadButton.South));
        _gamepads.Apply(in released);

        await _gamepads[2].IsDown(GamepadButton.South).Should().BeFalse();
    }

    [Test]
    public async Task ApplyShouldMoveTheAxisOfTheSeat()
    {
        Event moved = new(new GamepadAxisMoved(3, GamepadAxis.RightTrigger, 0.5f));

        _gamepads.Apply(in moved);

        await _gamepads[3].RightTrigger.Should().BeEqualTo(0.5f);
    }

    [Test]
    [MethodDataSource(nameof(EventsPastTheLastSeat))]
    public async Task ApplyShouldIgnoreASeatThatDoesNotExist(Event e)
    {
        await Assert.That(() => _gamepads.Apply(in e))
                    .ThrowsNothing();
    }

    [Test]
    public async Task ApplyShouldIgnoreAnEventThatIsNotOfAGamepad()
    {
        Event quit = new(new QuitRequested());

        _gamepads.Apply(in quit);

        await _gamepads.ConnectedCount.Should().BeZero();
    }

    [Test]
    public async Task EndFrameShouldEndTheFrameOfEveryGamepad()
    {
        _gamepads.Apply(new Event(new GamepadButtonPressed(0, GamepadButton.South)));
        _gamepads.Apply(new Event(new GamepadButtonPressed(3, GamepadButton.South)));

        _gamepads.EndFrame();

        await _gamepads.Any(static gamepad => gamepad.WasPressed(GamepadButton.South)).Should().BeFalse();
    }

    [Test]
    public async Task BeginStepShouldStartAStepOfEveryGamepad()
    {
        _gamepads.Apply(new Event(new GamepadButtonPressed(0, GamepadButton.South)));
        _gamepads.Apply(new Event(new GamepadButtonPressed(3, GamepadButton.South)));
        _gamepads.EndFrame();

        _gamepads.BeginStep();

        await (_gamepads[0].WasPressed(GamepadButton.South), _gamepads[3].WasPressed(GamepadButton.South)).Should().BeEqualTo((true, true));
    }

    [Test]
    public async Task EndStepShouldEndTheStepOfEveryGamepad()
    {
        _gamepads.Apply(new Event(new GamepadButtonPressed(0, GamepadButton.South)));
        _gamepads.Apply(new Event(new GamepadButtonPressed(3, GamepadButton.South)));

        _gamepads.EndFrame();
        _gamepads.BeginStep();

        _gamepads.EndStep();

        await _gamepads.Any(static gamepad => gamepad.WasPressed(GamepadButton.South)).Should().BeFalse();
    }

    [Test]
    public async Task DebugViewShouldListTheFourSeats()
    {
        Gamepad[] seats = new GamepadSeats.DebugView(_gamepads).Gamepads;

        await seats.Should().BeEquivalentTo(_gamepads, EqualityComparer<Gamepad>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task DebuggerTypeProxyShouldBeTheDebugView()
    {
        DebuggerTypeProxyAttribute? proxy = typeof(GamepadSeats).GetCustomAttribute<DebuggerTypeProxyAttribute>();
        string? name = proxy?.ProxyTypeName;

        await name.Should().BeEqualTo(typeof(GamepadSeats.DebugView).AssemblyQualifiedName);
    }

    [Test]
    public async Task DebuggerDisplayShouldGiveTheCount()
    {
        DebuggerDisplayAttribute? display = typeof(GamepadSeats).GetCustomAttribute<DebuggerDisplayAttribute>();
        string? value = display?.Value;

        await value.Should().BeEqualTo("Count = {Count}");
    }
}
