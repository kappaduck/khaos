// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;

namespace KappaDuck.Khaos.Input;

internal sealed class InputDevices(Keyboard keyboard)
{
    internal void Apply(in Event e) => keyboard.Apply(in e);

    internal void BeginStep() => keyboard.BeginStep();

    internal void EndFrame() => keyboard.EndFrame();

    internal void EndStep() => keyboard.EndStep();

    internal void GiveTo(Game2D game) => game.Keyboard = keyboard;

    internal void ForgetPresses() => keyboard.ForgetPresses();
}
