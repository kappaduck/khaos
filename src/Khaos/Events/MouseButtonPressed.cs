// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Events;

/// <summary>
/// A button of the mouse went down.
/// </summary>
/// <param name="Button">The button that went down.</param>
/// <param name="Position">Where the mouse is, in the size of the game. It is outside the game over a bar.</param>
/// <param name="Clicks">1 for a click, 2 for a double click, and so on.</param>
[KhaosEvent(SDL_EventType.MouseButtonDown)]
public readonly record struct MouseButtonPressed(MouseButton Button, Point Position, int Clicks)
{
    internal MouseButtonPressed(in SDL_MouseButtonEvent native) : this((MouseButton)native.Button, new Point(native.X, native.Y), native.Clicks)
    {
    }

    /// <summary>
    /// Reads the button alone, as in <c>case MouseButtonPressed(MouseButton.Left)</c>.
    /// </summary>
    /// <param name="button">The button that went down.</param>
    public void Deconstruct(out MouseButton button) => button = Button;

    /// <summary>
    /// Reads the button and the place, as in <c>case MouseButtonPressed(MouseButton.Left, var position)</c>.
    /// </summary>
    /// <param name="button">The button that went down.</param>
    /// <param name="position">Where the mouse is, in the size of the game.</param>
    public void Deconstruct(out MouseButton button, out Point position)
    {
        button = Button;
        position = Position;
    }
}
