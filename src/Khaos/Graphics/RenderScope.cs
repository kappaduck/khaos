// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// Ends a <see cref="Canvas.Push(Mathematics.Transform)"/> or a <see cref="Canvas.Push(Camera2D)"/> at the end of its
/// <see langword="using"/>.
/// </summary>
/// <remarks>
/// It cannot go in a field, nor cross an <see langword="await"/>.
/// </remarks>
public readonly ref struct RenderScope
{
    private readonly Canvas? _canvas;
    private readonly int _depth;

    internal RenderScope(Canvas canvas, int depth)
    {
        _canvas = canvas;
        _depth = depth;
    }

    /// <summary>
    /// Ends the push. A <see langword="using"/> calls it for you.
    /// </summary>
    /// <exception cref="InvalidOperationException">The push has already ended, or another one inside of it is still open.</exception>
    public void Dispose() => _canvas?.Pop(_depth);
}
