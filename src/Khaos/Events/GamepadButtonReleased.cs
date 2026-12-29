// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// A button of a gamepad went up.
/// </summary>
/// <param name="Seat">The seat of the gamepad.</param>
/// <param name="Button">The button that went up.</param>
[KhaosEvent(SDL_EventType.GamepadButtonUp)]
public readonly record struct GamepadButtonReleased(int Seat, GamepadButton Button)
{
    internal GamepadButtonReleased(in SDL_GamepadButtonEvent native, in EventContext context) : this(context.Seat, (GamepadButton)native.Button)
    {
    }

    /// <summary>
    /// Reads the button alone, of any seat, as in <c>case GamepadButtonReleased(GamepadButton.Start)</c>.
    /// </summary>
    /// <param name="button">The button that went up.</param>
    public void Deconstruct(out GamepadButton button) => button = Button;
}
