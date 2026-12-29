// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// A gamepad was unplugged while the game runs. Its buttons are released and its sticks are back at rest.
/// </summary>
/// <param name="Seat">The seat the gamepad left. It stays free until a gamepad takes it.</param>
[KhaosEvent(SDL_EventType.GamepadRemoved)]
public readonly record struct GamepadDisconnected(int Seat)
{
    internal GamepadDisconnected(in SDL_GamepadDeviceEvent _, in EventContext context) : this(context.Seat)
    {
    }
}
