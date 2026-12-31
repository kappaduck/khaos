// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Graphics;

public sealed partial class Canvas
{
    private static readonly SDL_FColor _untinted = new(Color.White);
    private static readonly Rect _wholeImage = new(0f, 0f, 1f, 1f);

    /// <summary>
    /// Draws an image at its real size, where one pixel of the image covers one logical unit.
    /// </summary>
    /// <param name="texture">The image to draw.</param>
    /// <param name="position">Where the top-left corner of the image goes, in units. The top-left corner of the game by default.</param>
    /// <exception cref="ArgumentNullException"><paramref name="texture"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The game has exited, and the texture is gone.</exception>
    /// <exception cref="PlatformException">The graphics driver could not draw the image.</exception>
    public void Draw(Texture texture, Point position = default)
    {
        ArgumentNullException.ThrowIfNull(texture);
        DrawImage(texture, _wholeImage, new Rect(position, texture.Size));
    }

    /// <summary>
    /// Draws an image stretched over a rectangle.
    /// </summary>
    /// <param name="texture">The image to draw.</param>
    /// <param name="destination">The rectangle the image fills, in units.</param>
    /// <exception cref="ArgumentNullException"><paramref name="texture"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The game has exited, and the texture is gone.</exception>
    /// <exception cref="PlatformException">The graphics driver could not draw the image.</exception>
    public void Draw(Texture texture, Rect destination)
    {
        ArgumentNullException.ThrowIfNull(texture);
        DrawImage(texture, _wholeImage, destination);
    }

    /// <summary>
    /// Draws a part of an image stretched over a rectangle, such as one frame of a sprite sheet.
    /// </summary>
    /// <param name="texture">The image to draw.</param>
    /// <param name="region">The part of the image to draw, in pixels of the image.</param>
    /// <param name="destination">The rectangle that part fills, in units.</param>
    /// <exception cref="ArgumentNullException"><paramref name="texture"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The game has exited, and the texture is gone.</exception>
    /// <exception cref="PlatformException">The graphics driver could not draw the image.</exception>
    public void Draw(Texture texture, RectI region, Rect destination)
    {
        ArgumentNullException.ThrowIfNull(texture);

        if (region.IsEmpty)
            return;

        DrawImage(texture, ShapeGeometry.TextureCoordinates(region, texture.Size), destination);
    }

    /// <summary>
    /// Draws triangles that show an image, three vertices for each one.
    /// </summary>
    /// <remarks>
    /// Each vertex takes a place in the image with its <see cref="Vertex.TextureCoordinates"/>, and its color multiplies
    /// the image there.
    /// </remarks>
    /// <param name="texture">The image the triangles show.</param>
    /// <param name="vertices">The corners of the triangles, three by three, in any order around each one.</param>
    /// <exception cref="ArgumentNullException"><paramref name="texture"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The number of vertices is not a multiple of three.</exception>
    /// <exception cref="InvalidOperationException">The game has exited, and the texture is gone.</exception>
    /// <exception cref="PlatformException">The graphics driver could not draw the triangles.</exception>
    public void DrawTriangles(Texture texture, params ReadOnlySpan<Vertex> vertices)
    {
        ArgumentNullException.ThrowIfNull(texture);
        DrawVertices(texture.Handle, texture.Size, vertices);
    }

    internal void DrawTriangles(Texture texture, ReadOnlySpan<SDL_Vertex> vertices, ReadOnlySpan<int> indices)
    {
        SDL_Renderer* handle = _renderer.Handle;
        SDL_Texture* image = texture.Handle;

        if (indices.IsEmpty)
            return;

        ReadOnlySpan<SDL_Vertex> transformed = ApplyTransform(vertices);
        SDL3.ThrowIfFailed(unsafe (SDL3.RenderGeometry(handle, image, in transformed[0], transformed.Length, in indices[0], indices.Length)));
    }

    private void DrawImage(Texture texture, Rect textureCoordinates, Rect destination)
    {
        if (!ShapeGeometry.CanBeSeen(destination))
            return;

        Span<SDL_Vertex> vertices = _vertices.AsSpan(0, ShapeGeometry.ImageVertices);
        Span<int> indices = _indices.AsSpan(0, ShapeGeometry.ImageIndices);

        ShapeGeometry.WriteImage(destination, textureCoordinates, _untinted, vertices, indices);
        DrawTriangles(texture, vertices, indices);
    }
}
