// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The mouse moved.
/// </summary>
/// <param name="Position">
/// Where the mouse is, in units of the game. It is outside of the game when the mouse is over a bar around it.
/// </param>
/// <param name="Delta">
/// How far the mouse moved since the last time, in units of the game. A locked mouse counts in its own units.
/// </param>
[KhaosEvent(SDL_EventType.MouseMotion)]
public readonly record struct MouseMoved(Point Position, Vector2 Delta)
{
    internal MouseMoved(in SDL_MouseMotionEvent native) : this(new Point(native.X, native.Y), new Vector2(native.XRel, native.YRel))
    {
    }
}
