// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// What your game draws on, in <see cref="Game2D.Draw"/>.
/// </summary>
/// <remarks>
/// Places and sizes are in units of the game. What you draw last goes on top.
/// </remarks>
public sealed partial class Canvas
{
    private readonly int[] _indices = new int[ShapeGeometry.RingIndices(CircleSegments.Maximum)];
    private readonly SDL_Vertex[] _vertices = new SDL_Vertex[ShapeGeometry.RingVertices(CircleSegments.Maximum)];

    private readonly Renderer _renderer;

    internal Canvas(Renderer renderer) => _renderer = renderer;

    /// <summary>
    /// Fills the whole game with one color, over everything drawn before.
    /// </summary>
    /// <remarks>
    /// Each frame already starts with the color of <see cref="Game2D.Background"/>. The bars around the game keep the
    /// one of <see cref="GraphicsOptions.LetterboxColor"/>.
    /// </remarks>
    /// <param name="color">The color to fill the game with.</param>
    /// <exception cref="InvalidOperationException">The game has exited.</exception>
    /// <exception cref="PlatformException">The graphics card could not draw it.</exception>
    public void Clear(Color color)
    {
        if (!_renderer.HasBars)
        {
            ClearWindow(color);
            return;
        }

        ClearWindow(_renderer.LetterboxColor);

        if (_cameraDepth == 0)
        {
            FillGame(color);
            return;
        }

        SetViewport(null);
        FillGame(color);
        SetViewport(_cameraViewport);
    }

    /// <summary>
    /// Draws something that your game keeps, such as a sprite, a shape or a class of your own.
    /// </summary>
    /// <param name="drawable">What to draw.</param>
    /// <exception cref="ArgumentNullException"><paramref name="drawable"/> is <see langword="null"/>.</exception>
    public void Draw(IDrawable drawable)
    {
        ArgumentNullException.ThrowIfNull(drawable);
        drawable.Draw(this);
    }

    private void ClearWindow(Color color)
    {
        SDL3.ThrowIfFailed(unsafe (SDL3.SetRenderDrawColor(_renderer.Handle, color.R, color.G, color.B, color.A)));
        SDL3.ThrowIfFailed(unsafe (SDL3.RenderClear(_renderer.Handle)));
    }

    private void FillGame(Color color)
    {
        SDL_Renderer* handle = _renderer.Handle;

        SDL3.ThrowIfFailed(unsafe (SDL3.SetRenderDrawBlendMode(handle, SDL_BlendMode.None)));
        SDL3.ThrowIfFailed(unsafe (SDL3.SetRenderDrawColor(handle, color.R, color.G, color.B, color.A)));
        SDL3.ThrowIfFailed(unsafe (SDL3.RenderFillRect(handle, null)));
        SDL3.ThrowIfFailed(unsafe (SDL3.SetRenderDrawBlendMode(handle, SDL_BlendMode.Blend)));
    }
}
