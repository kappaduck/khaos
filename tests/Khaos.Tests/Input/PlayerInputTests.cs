// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using System.Numerics;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class PlayerInputTests
{
    private readonly TestInput _input = new();

    private ReadOnlySpan<PlayerInput> Players => _input.Table.Players;

    [Test]
    public async Task PlayersShouldBeFour()
    {
        int count = Players.Length;

        await count.Should().BeEqualTo(4);
    }

    [Test]
    public async Task SeatShouldBeTheNumberOfThePlayer()
    {
        int index = Players[2].Seat;

        await index.Should().BeEqualTo(2);
    }

    [Test]
    public async Task GamepadShouldBeTheGamepadOfTheSameSeat()
    {
        Gamepad gamepad = Players[2].Gamepad;

        await gamepad.Should().BeSameReferenceAs(_input.Gamepads[2]);
    }

    [Test]
    public async Task PlayersShouldBeInTheOrderOfTheirSeats()
    {
        int[] expected = [0, 1, 2, 3];
        List<int> visited = [];

        foreach (PlayerInput player in Players)
            visited.Add(player.Seat);

        await visited.Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ActionsShouldSeeTheButtonOfTheGamepadOfTheirSeat()
    {
        _input.Connect(1);
        _input.Press(1, GamepadButton.South);

        bool down = Players[1].Actions.Button(TestInput.Jump).IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task ActionsShouldNotSeeTheButtonOfAnotherSeat()
    {
        _input.Connect(1);
        _input.Press(1, GamepadButton.South);

        bool down = Players[2].Actions.Button(TestInput.Jump).IsDown;

        await down.Should().BeFalse();
    }

    [Test]
    public async Task ActionsOfPlayerZeroShouldSeeTheKeyboard()
    {
        _input.Press(Scancode.Space);

        bool down = Players[0].Actions.Button(TestInput.Jump).IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task ActionsOfAnotherPlayerShouldNotSeeTheKeyboard()
    {
        _input.Press(Scancode.Space);

        bool down = Players[1].Actions.Button(TestInput.Jump).IsDown;

        await down.Should().BeFalse();
    }

    [Test]
    public async Task ActionsOfPlayerZeroShouldSeeTheMouse()
    {
        _input.Press(MouseButton.Left);

        bool down = Players[0].Actions.Button(TestInput.Fire).IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task ActionsOfEveryoneShouldSeeTheGamepadOfAnySeat()
    {
        _input.Connect(3);
        _input.Press(3, GamepadButton.South);

        bool down = _input.Everyone.Button(TestInput.Jump).IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task ActionsShouldCountAPressOnlyForTheSeatThatMadeIt()
    {
        _input.Connect(1);
        _input.Connect(2);
        _input.Press(1, GamepadButton.South);

        bool pressed = Players[2].Actions.Button(TestInput.Jump).WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task ActionsOfEveryoneShouldCountOnePressForTwoSeats()
    {
        _input.Connect(1);
        _input.Connect(2);
        _input.Press(1, GamepadButton.South);
        _input.EndFrame();
        _input.Press(2, GamepadButton.South);

        bool pressed = _input.Everyone.Button(TestInput.Jump).WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task ConnectedShouldBeTrueForThePlayerWithTheKeyboard()
    {
        bool connected = Players[0].Connected;

        await connected.Should().BeTrue();
    }

    [Test]
    public async Task ConnectedShouldBeFalseWithoutAKeyboardOrAGamepad()
    {
        bool connected = Players[1].Connected;

        await connected.Should().BeFalse();
    }

    [Test]
    public async Task ConnectedShouldBeTrueOnceAGamepadTakesTheSeat()
    {
        _input.Connect(1);

        bool connected = Players[1].Connected;

        await connected.Should().BeTrue();
    }

    [Test]
    public async Task ConnectedShouldFollowTheKeyboard()
    {
        Players[2].TakeKeyboard();

        bool connected = Players[2].Connected;

        await connected.Should().BeTrue();
    }

    [Test]
    public async Task ConnectedShouldBeFalseOnceAnotherPlayerTakesTheKeyboard()
    {
        Players[2].TakeKeyboard();

        bool connected = Players[0].Connected;

        await connected.Should().BeFalse();
    }

    [Test]
    public async Task TakeKeyboardShouldGiveTheKeysToThePlayer()
    {
        Players[1].TakeKeyboard();
        _input.Press(Scancode.Space);

        bool pressed = Players[1].Actions.Button(TestInput.Jump).WasPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task TakeKeyboardShouldGiveTheMouseToThePlayer()
    {
        Players[1].TakeKeyboard();
        _input.Press(MouseButton.Left);

        bool pressed = Players[1].Actions.Button(TestInput.Fire).WasPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task TakeKeyboardShouldTakeTheKeysFromTheOtherPlayer()
    {
        Players[1].TakeKeyboard();
        _input.Press(Scancode.Space);

        bool down = Players[0].Actions.Button(TestInput.Jump).IsDown;

        await down.Should().BeFalse();
    }

    [Test]
    public async Task TakeKeyboardShouldLeaveTheOtherPlayerItsGamepad()
    {
        _input.Connect(0);
        Players[1].TakeKeyboard();
        _input.Press(0, GamepadButton.South);

        bool down = Players[0].Actions.Button(TestInput.Jump).IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task TakeKeyboardShouldMoveTheStickMadeOfKeys()
    {
        Players[1].TakeKeyboard();
        _input.Press(Scancode.D);

        Vector2 value = Players[1].Actions.Stick(TestInput.Move).Value;

        await value.Should().BeEqualTo(Vector2.UnitX);
    }

    [Test]
    public async Task TakeKeyboardShouldMoveTheAxisMadeOfKeys()
    {
        Players[1].TakeKeyboard();
        _input.Press(Scancode.D);

        float value = Players[1].Actions.Axis(TestInput.Turn).Value;

        await value.Should().BeEqualTo(1f);
    }

    [Test]
    public async Task TakeKeyboardShouldReleaseWhatTheOtherPlayerHeld()
    {
        _input.Press(Scancode.Space);
        Players[1].TakeKeyboard();

        bool released = Players[0].Actions.Button(TestInput.Jump).WasReleased;

        await released.Should().BeTrue();
    }

    [Test]
    public async Task TakeKeyboardShouldNotCountAKeyHeldSinceBeforeAsAPress()
    {
        _input.Press(Scancode.Space);
        Players[1].TakeKeyboard();

        bool pressed = Players[1].Actions.Button(TestInput.Jump).WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task TakeKeyboardShouldLeaveTheActionsOfEveryoneAlone()
    {
        Players[1].TakeKeyboard();
        _input.Press(Scancode.Space);

        bool pressed = _input.Everyone.Button(TestInput.Jump).WasPressed;

        await pressed.Should().BeTrue();
    }
}
