// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Input.Actions;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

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
        _input = new InputDevices(_keyboard, _mouse, gamepads, new InputActionTable([InputActionDefinition.Button("Jump", Scancode.Space)], _keyboard, _mouse, gamepads));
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
    public async Task AttachShouldApplyTheBindingsOfTheSettings()
    {
        InputOptions options = new() { ActionBindings = new Dictionary<string, string?[]> { ["Jump"] = ["Key.Up"] } };

        _input.Attach(new Window(), options, NullLoggerFactory.Instance);
        string bindings = string.Join(' ', _input.Actions.Button(0).Bindings.ToArray());

        await bindings.Should().BeEqualTo("Key.Up");
    }

    [Test]
    public async Task AttachShouldWarnAboutTheSettingsInTheCategoryOfTheActions()
    {
        InputOptions options = new() { ActionBindings = new Dictionary<string, string?[]> { ["Dash"] = ["Key.Up"] } };
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Warning);

        _input.Attach(new Window(), options, loggers);

        await logs.Entries.Single().Category.Should().BeEqualTo("KappaDuck.Khaos.Input.InputActions");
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
