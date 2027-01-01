// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// A rectangle that your game keeps and draws.
/// </summary>
/// <remarks>
/// Its <see cref="Transformable.Position"/> is where its top-left corner goes.
/// </remarks>
public sealed class RectangleShape : Shape
{
    /// <summary>
    /// Creates a rectangle with a size of 0.
    /// </summary>
    public RectangleShape()
    {
    }

    /// <summary>
    /// Creates a rectangle of this size.
    /// </summary>
    /// <param name="size">The size of the rectangle, in units.</param>
    public RectangleShape(Size size) => Size = size;

    /// <summary>
    /// Creates a rectangle of this size, at this place.
    /// </summary>
    /// <param name="position">Where the top-left corner goes, in units.</param>
    /// <param name="size">The size of the rectangle, in units.</param>
    public RectangleShape(Point position, Size size)
    {
        Position = position;
        Size = size;
    }

    /// <summary>
    /// Creates a rectangle from its place and its size.
    /// </summary>
    /// <param name="x">Where the left side goes, in units.</param>
    /// <param name="y">Where the top goes, in units.</param>
    /// <param name="width">The width of the rectangle, in units.</param>
    /// <param name="height">The height of the rectangle, in units.</param>
    public RectangleShape(float x, float y, float width, float height) : this(new Point(x, y), new Size(width, height))
    {
    }

    /// <summary>
    /// The size of the rectangle, in units. The outline is inside of it.
    /// </summary>
    public Size Size
    {
        get;
        set => Reshape(ref field, value);
    }

    private protected override Rect Bounds => new(Point.Zero, Size);

    private protected override void BuildFill(TriangleBuffer triangles, float pixelsPerUnit)
    {
        if (!ShapeGeometry.CanBeSeen(Bounds))
            return;

        if (Outline > 0f)
            triangles.Reserve(ShapeGeometry.RectangleVertices + ShapeGeometry.RectangleOutlineVertices, ShapeGeometry.RectangleIndices + ShapeGeometry.RectangleOutlineIndices);

        triangles.AddRectangle(ShapeGeometry.Inset(Bounds, Outline), new SDL_FColor(FillColor));
    }

    private protected override void BuildOutline(TriangleBuffer triangles, float pixelsPerUnit)
    {
        if (ShapeGeometry.CanBeSeen(Bounds))
            triangles.AddRectangleOutline(Bounds, Outline, new SDL_FColor(OutlineColor));
    }
}
