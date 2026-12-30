// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputDevicesTests
{
    private static readonly Event _spacePressed = new(new KeyPressed(Scancode.Space));
    private static readonly Event _leftPressed = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));
    private static readonly Event _leftReleased = new(new MouseButtonReleased(MouseButton.Left, Point.Zero));

    private readonly Keyboard _keyboard = new();
    private readonly Mouse _mouse = new();
    private readonly InputDevices _input;

    public InputDevicesTests()
    {
        GamepadSeats gamepads = new();
        _input = new InputDevices(_keyboard, _mouse, gamepads, new InputActionTable([], _keyboard, _mouse, gamepads));
    }

    [Test]
    public async Task ApplyShouldPressTheKeyOnTheKeyboard()
    {
        _input.Apply(in _spacePressed);

        await _keyboard.IsDown(Scancode.Space).Should().BeTrue();
    }

    [Test]
    public async Task ApplyShouldPressTheButtonOnTheMouse()
    {
        _input.Apply(in _leftPressed);

        await _mouse.IsDown(MouseButton.Left).Should().BeTrue();
    }

    [Test]
    public async Task EndFrameShouldForgetThePressesOfTheFrame()
    {
        _input.Apply(in _spacePressed);

        _input.EndFrame();

        await _keyboard.WasPressed(Scancode.Space).Should().BeFalse();
    }

    [Test]
    public async Task BeginStepShouldShowThePressesOfTheStep()
    {
        _input.Apply(in _spacePressed);
        _input.EndFrame();

        _input.BeginStep(1f / 60);

        await _keyboard.WasPressed(Scancode.Space).Should().BeTrue();
    }

    [Test]
    public async Task EndStepShouldForgetThePressesOfTheStep()
    {
        _input.Apply(in _spacePressed);
        _input.EndFrame();
        _input.BeginStep(1f / 60);

        _input.EndStep();

        await _keyboard.WasPressed(Scancode.Space).Should().BeFalse();
    }

    [Test]
    public async Task IgnoresShouldBeTrueForAReleaseOfAButtonThatIsUp()
    {
        bool ignored = _input.Ignores(in _leftReleased);

        await ignored.Should().BeTrue();
    }

    [Test]
    public async Task IgnoresShouldBeFalseForAReleaseOfAButtonThatIsDown()
    {
        _input.Apply(in _leftPressed);

        bool ignored = _input.Ignores(in _leftReleased);

        await ignored.Should().BeFalse();
    }

    [Test]
    public async Task IgnoresShouldBeFalseForAnotherEvent()
    {
        bool ignored = _input.Ignores(in _spacePressed);

        await ignored.Should().BeFalse();
    }

    [Test]
    public async Task TryReleaseMouseButtonShouldGiveTheReleaseOfAHeldButton()
    {
        _input.Apply(in _leftPressed);

        _ = _input.TryReleaseMouseButton(out Event released);

        await (released is MouseButtonReleased { Button: MouseButton.Left }).Should().BeTrue();
    }

    [Test]
    public async Task TryReleaseMouseButtonShouldReturnFalseWhenNoButtonIsHeld()
    {
        bool released = _input.TryReleaseMouseButton(out _);

        await released.Should().BeFalse();
    }
}
