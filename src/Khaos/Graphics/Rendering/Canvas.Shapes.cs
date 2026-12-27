// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Graphics.Rendering;

public sealed partial class Canvas
{
    /// <summary>
    /// Draws the outline of a circle.
    /// </summary>
    /// <remarks>
    /// The outline stays inside the circle, so its outer edge is the circle you gave.
    /// </remarks>
    /// <param name="circle">The circle to outline, in units.</param>
    /// <param name="color">The color of the outline. Its alpha lets what is behind show through.</param>
    /// <param name="thickness">How thick the outline is, in units. 1 by default.</param>
    /// <exception cref="InvalidOperationException">The game has exited.</exception>
    /// <exception cref="PlatformException">The graphics driver could not draw the circle.</exception>
    public void Draw(Circle circle, Color color, float thickness = 1f)
    {
        if (!ShapeGeometry.CanBeSeen(circle.Radius) || !ShapeGeometry.CanBeSeen(thickness))
            return;

        int segments = CircleSegments.For(circle.Radius * PixelsPerUnit);

        Span<SDL_Vertex> vertices = stackalloc SDL_Vertex[ShapeGeometry.RingVertices(segments)];
        Span<int> indices = stackalloc int[ShapeGeometry.RingIndices(segments)];

        ShapeGeometry.WriteRing(circle.Center, circle.Radius, thickness, segments, new SDL_FColor(color), vertices, indices);
        DrawTriangles(vertices, indices);
    }

    /// <summary>
    /// Draws the outline of a rectangle.
    /// </summary>
    /// <remarks>
    /// The outline stays inside the rectangle, so its outer edge is the rectangle you gave.
    /// </remarks>
    /// <param name="rectangle">The rectangle to outline, in units.</param>
    /// <param name="color">The color of the outline. Its alpha lets what is behind show through.</param>
    /// <param name="thickness">How thick the outline is, in units. 1 by default.</param>
    /// <exception cref="InvalidOperationException">The game has exited.</exception>
    /// <exception cref="PlatformException">The graphics driver could not draw the rectangle.</exception>
    public void Draw(Rect rectangle, Color color, float thickness = 1f)
    {
        if (!ShapeGeometry.CanBeSeen(rectangle) || !ShapeGeometry.CanBeSeen(thickness))
            return;

        Span<SDL_Vertex> vertices = stackalloc SDL_Vertex[ShapeGeometry.RectangleOutlineVertices];
        Span<int> indices = stackalloc int[ShapeGeometry.RectangleOutlineIndices];

        ShapeGeometry.WriteRectangleOutline(rectangle, thickness, new SDL_FColor(color), vertices, indices);
        DrawTriangles(vertices, indices);
    }

    /// <summary>
    /// Draws a straight line between two points.
    /// </summary>
    /// <remarks>
    /// The line is centered on the two points and ends flat at both.
    /// </remarks>
    /// <param name="from">Where the line starts, in units.</param>
    /// <param name="to">Where the line ends, in units.</param>
    /// <param name="color">The color of the line. Its alpha lets what is behind show through.</param>
    /// <param name="thickness">How thick the line is, in units. 1 by default.</param>
    /// <exception cref="InvalidOperationException">The game has exited.</exception>
    /// <exception cref="PlatformException">The graphics driver could not draw the line.</exception>
    public void DrawLine(Point from, Point to, Color color, float thickness = 1f)
    {
        if (from == to || !ShapeGeometry.CanBeSeen(thickness))
            return;

        Span<SDL_Vertex> vertices = stackalloc SDL_Vertex[ShapeGeometry.LineVertices];
        Span<int> indices = stackalloc int[ShapeGeometry.LineIndices];

        ShapeGeometry.WriteLine(from, to, thickness, new SDL_FColor(color), vertices, indices);
        DrawTriangles(vertices, indices);
    }

    /// <summary>
    /// Fills a circle with one color.
    /// </summary>
    /// <param name="circle">The circle to fill, in units.</param>
    /// <param name="color">The color to fill it with. Its alpha lets what is behind show through.</param>
    /// <exception cref="InvalidOperationException">The game has exited.</exception>
    /// <exception cref="PlatformException">The graphics driver could not draw the circle.</exception>
    public void Fill(Circle circle, Color color)
    {
        if (!ShapeGeometry.CanBeSeen(circle.Radius))
            return;

        int segments = CircleSegments.For(circle.Radius * PixelsPerUnit);

        Span<SDL_Vertex> vertices = stackalloc SDL_Vertex[ShapeGeometry.DiscVertices(segments)];
        Span<int> indices = stackalloc int[ShapeGeometry.DiscIndices(segments)];

        ShapeGeometry.WriteDisc(circle.Center, circle.Radius, segments, new SDL_FColor(color), vertices, indices);
        DrawTriangles(vertices, indices);
    }

    /// <summary>
    /// Fills a rectangle with one color.
    /// </summary>
    /// <param name="rectangle">The rectangle to fill, in units.</param>
    /// <param name="color">The color to fill it with. Its alpha lets what is behind show through.</param>
    /// <exception cref="InvalidOperationException">The game has exited.</exception>
    /// <exception cref="PlatformException">The graphics driver could not draw the rectangle.</exception>
    public void Fill(Rect rectangle, Color color)
    {
        if (!ShapeGeometry.CanBeSeen(rectangle))
            return;

        Span<SDL_Vertex> vertices = stackalloc SDL_Vertex[ShapeGeometry.RectangleVertices];
        Span<int> indices = stackalloc int[ShapeGeometry.RectangleIndices];

        ShapeGeometry.WriteRectangle(rectangle, new SDL_FColor(color), vertices, indices);
        DrawTriangles(vertices, indices);
    }

    internal void DrawTriangles(ReadOnlySpan<SDL_Vertex> vertices, ReadOnlySpan<int> indices)
    {
        SDL_Renderer* handle = _renderer.Handle;

        if (indices.IsEmpty)
            return;

        ReadOnlySpan<SDL_Vertex> transformed = ApplyTransform(vertices);

        SDL3.ThrowIfFailed(unsafe (SDL3.RenderGeometry(handle, null, in transformed[0], transformed.Length, in indices[0], indices.Length)));
    }
}
