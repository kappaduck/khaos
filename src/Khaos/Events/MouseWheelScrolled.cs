// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The wheel of the mouse turned.
/// </summary>
/// <param name="Delta">
/// How far the wheel turned. Y is positive away from the player, and X is positive to the right.
/// </param>
/// <param name="Position">
/// Where the mouse is, in units of the game. It is outside of the game when the mouse is over a bar around it.
/// </param>
[KhaosEvent(SDL_EventType.MouseWheel)]
public readonly record struct MouseWheelScrolled(Vector2 Delta, Point Position)
{
    internal MouseWheelScrolled(in SDL_MouseWheelEvent native) : this(DeltaOf(in native), new Point(native.MouseX, native.MouseY))
    {
    }

    private static Vector2 DeltaOf(in SDL_MouseWheelEvent native)
    {
        Vector2 delta = new(native.X, native.Y);
        return native.Direction == SDL_MouseWheelDirection.Flipped ? -delta : delta;
    }
}
