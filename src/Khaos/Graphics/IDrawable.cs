// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// Something that your game can draw, such as a sprite, a shape or a class of your own.
/// </summary>
/// <remarks>
/// Write it on a class of your game, then draw it with <see cref="Canvas.Draw(IDrawable)"/>.
/// </remarks>
public interface IDrawable
{
    /// <summary>
    /// Draws it.
    /// </summary>
    /// <param name="canvas">What to draw on.</param>
    void Draw(Canvas canvas);
}
