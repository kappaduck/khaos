// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// What your game draws on. Khaos shows it to the player once <c>Draw</c> returns.
/// </summary>
/// <remarks>
/// Khaos hands it to your <c>Draw</c> method once per frame. Positions and sizes are in the units of your game.
/// </remarks>
public sealed partial class Canvas
{
    private readonly int[] _indices = new int[ShapeGeometry.RingIndices(CircleSegments.Maximum)];
    private readonly SDL_Vertex[] _vertices = new SDL_Vertex[ShapeGeometry.RingVertices(CircleSegments.Maximum)];

    private readonly Renderer _renderer;

    internal Canvas(Renderer renderer) => _renderer = renderer;

    /// <summary>
    /// Fills the whole game with one color, over what was already drawn.
    /// </summary>
    /// <remarks>
    /// A frame already starts with the color of <see cref="Game2D.Background"/>. The bars around the game keep the color
    /// of <see cref="GraphicsOptions.LetterboxColor"/>.
    /// </remarks>
    /// <param name="color">The color to fill the game with.</param>
    /// <exception cref="InvalidOperationException">The game has exited.</exception>
    /// <exception cref="PlatformException">The graphics driver could not clear the screen.</exception>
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
    /// Draws something your game keeps, such as a shape or a class of your own.
    /// </summary>
    /// <param name="drawable">The object to draw.</param>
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
