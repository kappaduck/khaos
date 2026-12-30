// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputWheelTests
{
    private readonly TestInput _input = new();

    public InputWheelTests() => Jump.Rebind(MouseWheel.Up, Scancode.Space);

    private InputButton Jump => _input.Everyone.Button(TestInput.Jump);

    [Test]
    public async Task WasPressedShouldBeTrueOnceTheWheelTurnsByANotch()
    {
        _input.Scroll(1f);

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseWhenTheWheelTurnsTheOtherWay()
    {
        _input.Scroll(-1f);

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldFollowTheWheelTowardThePlayer()
    {
        Jump.Rebind(MouseWheel.Down);
        _input.Scroll(-1f);

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldWaitForAWholeNotchOfATouchpad()
    {
        _input.Scroll(0.4f);

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldAddThePartsOfANotch()
    {
        _input.Scroll(0.5f);
        _input.Scroll(0.5f);

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseOnceTheFrameEnds()
    {
        _input.Scroll(1f);
        _input.EndFrame();

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeTrueInTheNextStep()
    {
        _input.Scroll(1f);
        _input.EndFrame();
        _input.BeginStep();

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseWhileAnotherBindingIsHeld()
    {
        _input.Press(Scancode.Space);
        _input.EndFrame();
        _input.Scroll(1f);

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldBeTrueWithThePress()
    {
        _input.Scroll(1f);

        bool released = Jump.WasReleased;

        await released.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldStayFalseForTheWheel()
    {
        _input.Scroll(1f);

        bool down = Jump.IsDown;

        await down.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedOfThePlayerWithTheKeyboardShouldSeeTheWheel()
    {
        _input.Table.Players[1].TakeKeyboard();
        _input.Scroll(1f);

        bool pressed = _input.Table.Players[1].Actions.Button(TestInput.Jump).WasPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedOfAnotherPlayerShouldNotSeeTheWheel()
    {
        _input.Scroll(1f);

        bool pressed = _input.Table.Players[1].Actions.Button(TestInput.Jump).WasPressed;

        await pressed.Should().BeFalse();
    }
}
