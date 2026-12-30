// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Graphics.Shapes;

/// <summary>
/// A circle your game keeps and draws, with a fill color and an optional outline.
/// </summary>
/// <remarks>
/// Its <see cref="Transformable.Position"/> is where its center goes.
/// </remarks>
public sealed class CircleShape : Shape
{
    /// <summary>
    /// Creates a circle without a radius.
    /// </summary>
    public CircleShape()
    {
    }

    /// <summary>
    /// Creates a circle of the given radius.
    /// </summary>
    /// <param name="radius">The radius of the circle, in units.</param>
    public CircleShape(float radius) => Radius = radius;

    /// <summary>
    /// Creates a circle of the given radius, at the given position.
    /// </summary>
    /// <param name="position">Where the center goes, in units.</param>
    /// <param name="radius">The radius of the circle, in units.</param>
    public CircleShape(Point position, float radius)
    {
        Position = position;
        Radius = radius;
    }

    /// <summary>
    /// Gets or sets the radius of the circle, in units. The outline is drawn inside it.
    /// </summary>
    public float Radius
    {
        get;
        set => Reshape(ref field, value);
    }

    private protected override Rect Bounds => new(-Radius, -Radius, Radius * 2f, Radius * 2f);

    private protected override void BuildFill(TriangleBuffer triangles, float pixelsPerUnit)
    {
        if (!ShapeGeometry.CanBeSeen(Radius))
            return;

        int segments = CircleSegments.For(Radius * pixelsPerUnit);

        if (Outline > 0f)
            triangles.Reserve(ShapeGeometry.DiscVertices(segments) + ShapeGeometry.RingVertices(segments), ShapeGeometry.DiscIndices(segments) + ShapeGeometry.RingIndices(segments));

        triangles.AddDisc(Point.Zero, MathF.Max(Radius - Outline, 0f), segments, new SDL_FColor(FillColor));
    }

    private protected override void BuildOutline(TriangleBuffer triangles, float pixelsPerUnit)
    {
        if (ShapeGeometry.CanBeSeen(Radius))
            triangles.AddRing(Point.Zero, Radius, Outline, CircleSegments.For(Radius * pixelsPerUnit), new SDL_FColor(OutlineColor));
    }
}
