// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// A button of the mouse went up.
/// </summary>
/// <param name="Button">The button that went up.</param>
/// <param name="Position">Where the mouse is, in units of the game. It is outside of the game when the mouse is over a bar around it.</param>
[KhaosEvent(SDL_EventType.MouseButtonUp)]
public readonly record struct MouseButtonReleased(MouseButton Button, Point Position)
{
    internal MouseButtonReleased(in SDL_MouseButtonEvent native) : this((MouseButton)native.Button, new Point(native.X, native.Y))
    {
    }

    /// <summary>
    /// Matches a button, as in <c>case MouseButtonReleased(MouseButton.Left)</c>.
    /// </summary>
    /// <param name="button">The button that went up.</param>
    public void Deconstruct(out MouseButton button) => button = Button;
}
