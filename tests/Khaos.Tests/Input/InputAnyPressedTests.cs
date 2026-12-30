// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputAnyPressedTests
{
    private readonly TestInput _input = new();

    [Test]
    public async Task AnyPressedShouldBeFalseBeforeAnyInput()
    {
        bool pressed = _input.Everyone.AnyPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task AnyPressedShouldBeTrueForAKeyThatDrivesNoAction()
    {
        _input.Press(Scancode.F5);

        bool pressed = _input.Everyone.AnyPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task AnyPressedShouldBeTrueForAButtonOfTheMouse()
    {
        _input.Press(MouseButton.Right);

        bool pressed = _input.Everyone.AnyPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task AnyPressedShouldBeTrueForAButtonOfAGamepad()
    {
        _input.Connect(2);
        _input.Press(2, GamepadButton.North);

        bool pressed = _input.Everyone.AnyPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task AnyPressedShouldIgnoreAStick()
    {
        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftX, 1f);

        bool pressed = _input.Everyone.AnyPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task AnyPressedShouldIgnoreTheWheel()
    {
        _input.Scroll(1f);

        bool pressed = _input.Everyone.AnyPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task AnyPressedShouldIgnoreARelease()
    {
        _input.Press(Scancode.F5);
        _input.EndFrame();
        _input.Release(Scancode.F5);

        bool pressed = _input.Everyone.AnyPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task AnyPressedShouldBeFalseOnceTheFrameEnds()
    {
        _input.Press(Scancode.F5);
        _input.EndFrame();

        bool pressed = _input.Everyone.AnyPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task AnyPressedShouldBeTrueInTheFirstStepOnly()
    {
        _input.Press(Scancode.F5);
        _input.BeginStep();
        _input.EndStep();
        _input.BeginStep();

        bool pressed = _input.Everyone.AnyPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task AnyPressedShouldBeTrueInTheNextStep()
    {
        _input.Press(Scancode.F5);
        _input.EndFrame();
        _input.BeginStep();

        bool pressed = _input.Everyone.AnyPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task AnyPressedShouldBeFalseAfterAPause()
    {
        _input.Press(Scancode.F5);
        _input.ForgetPresses();

        bool pressed = _input.Everyone.AnyPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task AnyPressedOfAPlayerShouldSeeItsGamepad()
    {
        _input.Connect(1);
        _input.Press(1, GamepadButton.Start);

        bool pressed = _input.Table.Players[1].Actions.AnyPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task AnyPressedOfAPlayerShouldNotSeeTheGamepadOfAnother()
    {
        _input.Connect(1);
        _input.Press(1, GamepadButton.Start);

        bool pressed = _input.Table.Players[2].Actions.AnyPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task AnyPressedShouldIgnoreASeatThatDoesNotExist()
    {
        _input.Press(4, GamepadButton.South);

        bool pressed = _input.Everyone.AnyPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task AnyPressedShouldFollowTheKeyboard()
    {
        _input.Table.Players[1].TakeKeyboard();
        _input.Press(Scancode.F5);

        bool pressed = _input.Table.Players[1].Actions.AnyPressed;

        await pressed.Should().BeTrue();
    }
}
