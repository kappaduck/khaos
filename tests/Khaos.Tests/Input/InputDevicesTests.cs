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
        _input = new InputDevices(_keyboard, _mouse);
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

        _input.BeginStep();

        await _keyboard.WasPressed(Scancode.Space).Should().BeTrue();
    }

    [Test]
    public async Task EndStepShouldForgetThePressesOfTheStep()
    {
        _input.Apply(in _spacePressed);
        _input.EndFrame();
        _input.BeginStep();

        _input.EndStep();

        await _keyboard.WasPressed(Scancode.Space).Should().BeFalse();
    }

    [Test]
    public async Task IgnoresShouldBeTrueForAReleaseOfAButtonThatIsUp()
    {
        await _input.Ignores(in _leftReleased).Should().BeTrue();
    }

    [Test]
    public async Task IgnoresShouldBeFalseForAReleaseOfAButtonThatIsDown()
    {
        _input.Apply(in _leftPressed);

        await _input.Ignores(in _leftReleased).Should().BeFalse();
    }

    [Test]
    public async Task IgnoresShouldBeFalseForAnotherEvent()
    {
        await _input.Ignores(in _spacePressed).Should().BeFalse();
    }

    [Test]
    public async Task TryReleaseAMouseButtonShouldGiveTheReleaseOfAHeldButton()
    {
        _input.Apply(in _leftPressed);

        _ = _input.TryReleaseAMouseButton(out Event released);

        await (released is MouseButtonReleased { Button: MouseButton.Left }).Should().BeTrue();
    }

    [Test]
    public async Task TryReleaseAMouseButtonShouldReturnFalseWhenNoButtonIsHeld()
    {
        await _input.TryReleaseAMouseButton(out _).Should().BeFalse();
    }

    [Test]
    public async Task GiveToShouldGiveTheGameItsKeyboard()
    {
        Game2D game = Game2D.Mock(30, 30).Object;

        _input.GiveTo(game);

        await game.Keyboard.Should().BeSameReferenceAs(_keyboard);
    }

    [Test]
    public async Task GiveToShouldGiveTheGameItsMouse()
    {
        Game2D game = Game2D.Mock(30, 30).Object;

        _input.GiveTo(game);

        await game.Mouse.Should().BeSameReferenceAs(_mouse);
    }
}
