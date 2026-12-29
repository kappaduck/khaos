// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// A stick or a trigger of a gamepad moved.
/// </summary>
/// <param name="Seat">The seat of the gamepad.</param>
/// <param name="Axis">The stick direction or the trigger that moved.</param>
/// <param name="Value">
/// Where it is now, from -1 to 1 for a stick and from 0 to 1 for a trigger. It is the raw value, without the dead zone.
/// </param>
[KhaosEvent(SDL_EventType.GamepadAxisMotion)]
public readonly record struct GamepadAxisMoved(int Seat, GamepadAxis Axis, float Value)
{
    private const float MaxValue = 32767f;

    internal GamepadAxisMoved(in SDL_GamepadAxisEvent native, in EventContext context)
        : this(context.Seat, (GamepadAxis)native.Axis, MathF.Max(native.Value / MaxValue, -1f))
    {
    }
}
