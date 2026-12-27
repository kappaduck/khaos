// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Graphics.Shapes;

/// <summary>
/// A rectangle your game keeps and draws, with a fill color and an optional outline.
/// </summary>
/// <remarks>
/// Its <see cref="Transformable.Position"/> is where its top-left corner goes.
/// </remarks>
public sealed class RectangleShape : Shape
{
    /// <summary>
    /// Creates a rectangle without a size.
    /// </summary>
    public RectangleShape()
    {
    }

    /// <summary>
    /// Creates a rectangle of the given size.
    /// </summary>
    /// <param name="size">The size of the rectangle, in units.</param>
    public RectangleShape(Size size) => Size = size;

    /// <summary>
    /// Gets or sets the size of the rectangle, in units. The outline is drawn inside it.
    /// </summary>
    public Size Size
    {
        get;
        set => Reshape(ref field, value);
    }

    private protected override Rect Bounds => new(Point.Zero, Size);

    private protected override void BuildFill(TriangleBuffer triangles, float pixelsPerUnit)
    {
        if (ShapeGeometry.CanBeSeen(Bounds))
            triangles.AddRectangle(ShapeGeometry.Inset(Bounds, Outline), new SDL_FColor(FillColor));
    }

    private protected override void BuildOutline(TriangleBuffer triangles, float pixelsPerUnit)
    {
        if (ShapeGeometry.CanBeSeen(Bounds))
            triangles.AddRectangleOutline(Bounds, Outline, new SDL_FColor(OutlineColor));
    }
}
