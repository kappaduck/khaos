// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// A gamepad was unplugged. All of its buttons are up, and its sticks are back in the middle.
/// </summary>
/// <param name="Seat">The seat that the gamepad left, free for another one.</param>
[KhaosEvent(SDL_EventType.GamepadRemoved)]
public readonly record struct GamepadDisconnected(int Seat)
{
    internal GamepadDisconnected(in SDL_GamepadDeviceEvent _, in EventContext context) : this(context.Seat)
    {
    }
}
