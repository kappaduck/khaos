// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputDevicesTests
{
    private static readonly Event _spacePressed = new(new KeyPressed(Scancode.Space));

    private readonly Keyboard _keyboard = new();
    private readonly InputDevices _input;

    public InputDevicesTests()
    {
        _input = new InputDevices(_keyboard);
    }

    [Test]
    public async Task ApplyShouldPressTheKeyOnTheKeyboard()
    {
        _input.Apply(in _spacePressed);

        await _keyboard.IsDown(Scancode.Space).Should().BeTrue();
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
    public async Task GiveToShouldGiveTheGameItsKeyboard()
    {
        Game2D game = Game2D.Mock(30, 30).Object;

        _input.GiveTo(game);

        await game.Keyboard.Should().BeSameReferenceAs(_keyboard);
    }
}
