// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace KappaDuck.Khaos.Benchmarks.Micro.Graphics;

public class RebuiltShapeBenchmarks
{
    private const float Thickness = 2f;

    private readonly CircleShape _circle = new(24f) { OutlineThickness = Thickness };
    private readonly RectangleShape _rectangle = new(new Size(32f, 32f)) { OutlineThickness = Thickness };
    private readonly PolygonShape _star = new(CornersOfStar()) { OutlineThickness = Thickness };

    private bool _thick;

    [Benchmark]
    public void RebuildCircle() => Rebuild(_circle, 1f);

    [Benchmark]
    public void RebuildRectangle() => Rebuild(_rectangle, 1f);

    [Benchmark]
    public void RebuildStar() => Rebuild(_star, 1f);

    [Benchmark]
    public void RebuildStarWithNewOutline()
    {
        _thick = !_thick;
        _star.OutlineThickness = _thick ? Thickness * 2f : Thickness;

        Rebuild(_star, 1f);
    }

    private static Point[] CornersOfStar()
    {
        Point[] corners = new Point[10];

        for (int i = 0; i < corners.Length; i++)
        {
            (float sin, float cos) = MathF.SinCos(i * MathF.Tau / corners.Length);
            corners[i] = (Point)(new Vector2(cos, sin) * (i % 2 == 0 ? 32f : 16f));
        }

        return corners;
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Rebuild")]
    private static extern safe void Rebuild(Shape shape, float pixelsPerUnit);
}
