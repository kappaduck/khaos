// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// Something your game keeps and draws, such as a shape or a class of your own made of several shapes.
/// </summary>
/// <remarks>
/// Implement it on a class. Draw it with <see cref="Canvas.Draw(IDrawable)"/>.
/// </remarks>
public interface IDrawable
{
    /// <summary>
    /// Draws the object on the canvas.
    /// </summary>
    /// <param name="canvas">The canvas your <c>Draw</c> method received.</param>
    void Draw(Canvas canvas);
}
