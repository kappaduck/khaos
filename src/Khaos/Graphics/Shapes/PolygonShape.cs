// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Graphics.Shapes;

/// <summary>
/// A shape of any number of corners your game keeps and draws, such as a triangle, an arrow or a star, with a fill color and
/// an optional outline.
/// </summary>
/// <remarks>
/// Its <see cref="Transformable.Position"/> is where the (0, 0) of its points goes.
/// </remarks>
public sealed class PolygonShape : Shape
{
    private int[] _fill = [];
    private int[] _hollows = [];
    private Point[] _inner = [];
    private Vector2[] _moves = [];
    private Point[] _points = [];
    private int[] _remaining = [];

    private Rect _bounds;
    private int _inside;
    private bool _mustCut;
    private float _thickness;

    /// <summary>
    /// Creates a polygon from its corners, in the order they go around it.
    /// </summary>
    /// <param name="points">The corners of the polygon, in units. Fewer than three draw nothing.</param>
    public PolygonShape(params ReadOnlySpan<Point> points) => Points = points;

    /// <summary>
    /// Creates a polygon whose sides are all the same, around (0, 0), with a corner at the top.
    /// </summary>
    /// <param name="radius">How far each corner is from the center, in units.</param>
    /// <param name="sides">How many sides it has, at least 3.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sides"/> is less than 3.</exception>
    public PolygonShape(float radius, int sides) => Points = CornersAround(radius, sides);

    /// <summary>
    /// Creates a polygon whose sides are all the same, at the given position, with a corner at the top.
    /// </summary>
    /// <param name="position">Where the center goes, in units.</param>
    /// <param name="radius">How far each corner is from the center, in units.</param>
    /// <param name="sides">How many sides it has, at least 3.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sides"/> is less than 3.</exception>
    public PolygonShape(Point position, float radius, int sides) : this(radius, sides) => Position = position;

    /// <summary>
    /// Gets or sets the corners of the polygon, in units, in the order they go around it. The outline is drawn inside them.
    /// </summary>
    /// <remarks>
    /// The polygon keeps a copy. It can have hollows, but its sides do not cross.
    /// </remarks>
    public ReadOnlySpan<Point> Points
    {
        get => _points;
        set
        {
            if (value.SequenceEqual(_points))
                return;

            if (value.Length != _points.Length)
            {
                _points = new Point[value.Length];
                _hollows = new int[value.Length];
                _inner = new Point[value.Length];
                _moves = new Vector2[value.Length];
                _remaining = new int[value.Length];
                _fill = new int[PolygonGeometry.FillIndices(value.Length)];
            }

            value.CopyTo(_points);
            _mustCut = true;
            Reshape();
        }
    }

    private protected override Rect Bounds => _bounds;

    private protected override void BuildFill(TriangleBuffer triangles, float pixelsPerUnit)
    {
        if (_mustCut || Outline != _thickness)
            Cut();

        if (_inside == 0)
            return;

        if (Outline > 0f)
            triangles.Reserve(_points.Length + ShapeGeometry.PolygonOutlineVertices(_points.Length), _fill.Length + ShapeGeometry.PolygonOutlineIndices(_points.Length));

        triangles.AddPolygon(_inner, _fill, new SDL_FColor(FillColor));
    }

    private protected override void BuildOutline(TriangleBuffer triangles, float pixelsPerUnit)
    {
        if (_inside != 0)
            triangles.AddPolygonOutline(_points, _inner, new SDL_FColor(OutlineColor));
    }

    private void Cut()
    {
        _inside = PolygonGeometry.InsideOf(_points);
        _thickness = Outline;
        _mustCut = false;

        if (_inside == 0)
            return;

        _bounds = PolygonGeometry.BoundsOf(_points);
        PolygonGeometry.Inset(_points, _inside, Outline, _inner, _moves, _hollows);
        PolygonGeometry.Triangulate(_inner, _inside, _fill, _remaining, _hollows);
    }

    private static Point[] CornersAround(float radius, int sides)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(sides, 3);

        Point[] corners = new Point[sides];

        for (int i = 0; i < sides; i++)
        {
            (float sin, float cos) = MathF.SinCos(i * MathF.Tau / sides);
            corners[i] = (Point)(new Vector2(sin, -cos) * radius);
        }

        return corners;
    }
}
