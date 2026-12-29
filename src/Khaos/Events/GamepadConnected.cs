// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// A gamepad was plugged in while the game runs, or was already plugged in when the game started.
/// </summary>
/// <param name="Seat">The seat the gamepad took, to read it with <c>Gamepads[seat]</c>.</param>
[KhaosEvent(SDL_EventType.GamepadAdded)]
public readonly record struct GamepadConnected(int Seat)
{
    internal GamepadConnected(in SDL_GamepadDeviceEvent _, in EventContext context) : this(context.Seat)
    {
    }
}
