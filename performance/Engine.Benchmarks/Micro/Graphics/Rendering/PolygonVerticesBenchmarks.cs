// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Benchmarks.Micro.Graphics.Rendering;

public class PolygonVerticesBenchmarks
{
    private readonly SDL_FColor _color = new(Color.Teal);

    private int[] _indices = [];
    private Point[] _inner = [];
    private Point[] _star = [];
    private int[] _triangles = [];
    private SDL_Vertex[] _vertices = [];

    [Params(10, 40, 160)]
    public int Corners { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _indices = new int[ShapeGeometry.PolygonOutlineIndices(Corners)];
        _inner = new Point[Corners];
        _star = new Point[Corners];
        _triangles = new int[PolygonGeometry.FillIndices(Corners)];
        _vertices = new SDL_Vertex[ShapeGeometry.PolygonOutlineVertices(Corners)];

        for (int i = 0; i < Corners; i++)
        {
            (float sin, float cos) = MathF.SinCos(i * MathF.Tau / Corners);
            _star[i] = (Point)(new Vector2(cos, sin) * (i % 2 == 0 ? 200f : 160f));
        }

        int[] hollows = new int[Corners];
        int inside = PolygonGeometry.InsideOf(_star);

        PolygonGeometry.Inset(_star, inside, 2f, _inner, new Vector2[Corners], hollows);
        PolygonGeometry.Triangulate(_inner, inside, _triangles, new int[Corners], hollows);
    }

    [Benchmark]
    public int WritePolygon()
    {
        ShapeGeometry.WritePolygon(_inner, _triangles, _color, _vertices, _indices);
        return _indices[0];
    }

    [Benchmark]
    public int WritePolygonOutline()
    {
        ShapeGeometry.WritePolygonOutline(_star, _inner, _color, _vertices, _indices);
        return _indices[0];
    }
}
