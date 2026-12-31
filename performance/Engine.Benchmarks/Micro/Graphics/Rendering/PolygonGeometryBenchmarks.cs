// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Benchmarks.Micro.Graphics.Rendering;

public class PolygonGeometryBenchmarks
{
    private int[] _hollows = [];
    private int[] _indices = [];
    private Point[] _inner = [];
    private Vector2[] _moves = [];
    private int[] _remaining = [];
    private Point[] _star = [];

    [Params(10, 40, 160)]
    public int Corners { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _hollows = new int[Corners];
        _indices = new int[PolygonGeometry.FillIndices(Corners)];
        _inner = new Point[Corners];
        _moves = new Vector2[Corners];
        _remaining = new int[Corners];
        _star = new Point[Corners];

        for (int i = 0; i < Corners; i++)
        {
            (float sin, float cos) = MathF.SinCos(i * MathF.Tau / Corners);
            _star[i] = (Point)(new Vector2(cos, sin) * (i % 2 == 0 ? 200f : 160f));
        }
    }

    [Benchmark(Baseline = true)]
    public int InsideOf() => PolygonGeometry.InsideOf(_star);

    [Benchmark]
    public Point Inset()
    {
        PolygonGeometry.Inset(_star, 1, 2f, _inner, _moves, _hollows);
        return _inner[0];
    }

    [Benchmark]
    public int Triangulate()
    {
        PolygonGeometry.Triangulate(_star, 1, _indices, _remaining, _hollows);
        return _indices[0];
    }
}
