// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Graphics.Rendering;

/// <summary>
/// Keeps a transform or a camera pushed on the canvas until it is disposed, which a <see langword="using"/> does.
/// </summary>
/// <remarks>
/// <see cref="Canvas.Push(Mathematics.Transform)"/> and <see cref="Canvas.Push(Camera2D)"/> give it. It cannot be kept
/// in a field or across an <see langword="await"/>, so a push never outlives the <c>Draw</c> that made it.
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
    /// Gives the canvas back what it had before the push.
    /// </summary>
    /// <exception cref="InvalidOperationException">The scope is disposed twice, or before a scope pushed inside it.</exception>
    public void Dispose() => _canvas?.Pop(_depth);
}
