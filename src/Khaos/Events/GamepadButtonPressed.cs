// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// A button of a gamepad went down.
/// </summary>
/// <param name="Seat">The seat of the gamepad.</param>
/// <param name="Button">The button that went down.</param>
[KhaosEvent(SDL_EventType.GamepadButtonDown)]
public readonly record struct GamepadButtonPressed(int Seat, GamepadButton Button)
{
    internal GamepadButtonPressed(in SDL_GamepadButtonEvent native, in EventContext context) : this(context.Seat, (GamepadButton)native.Button)
    {
    }

    /// <summary>
    /// Reads the button alone, of any seat, as in <c>case GamepadButtonPressed(GamepadButton.Start)</c>.
    /// </summary>
    /// <param name="button">The button that went down.</param>
    public void Deconstruct(out GamepadButton button) => button = Button;
}
