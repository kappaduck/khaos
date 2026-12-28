// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// The mouse moved.
/// </summary>
/// <param name="Position">Where the mouse is now, in the size of the game. It is outside the game over a bar.</param>
/// <param name="Delta">
/// How far the mouse moved since its last move, in units of the game, or in its own units while it is locked.
/// </param>
[KhaosEvent(SDL_EventType.MouseMotion)]
public readonly record struct MouseMoved(Point Position, Vector2 Delta)
{
    internal MouseMoved(in SDL_MouseMotionEvent native) : this(new Point(native.X, native.Y), new Vector2(native.XRel, native.YRel))
    {
    }
}
