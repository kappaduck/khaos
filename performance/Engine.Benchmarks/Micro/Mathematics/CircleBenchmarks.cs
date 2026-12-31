// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Benchmarks.Micro.Mathematics;

public class CircleBenchmarks
{
    private const int Seed = 42;

    private readonly Circle _pond = new(new Point(640f, 360f), 300f);

    private Circle[] _circles = [];
    private Point[] _points = [];
    private Rect[] _rectangles = [];

    [Params(16, 256, 4096)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        Random random = new(Seed);

        _circles = new Circle[Count];
        _points = new Point[Count];
        _rectangles = new Rect[Count];

        for (int i = 0; i < Count; i++)
        {
            _points[i] = new Point(random.NextSingle() * 1280f, random.NextSingle() * 720f);
            _circles[i] = new Circle(_points[i], 16f);
            _rectangles[i] = new Rect(_points[i], new Size(32f, 32f));
        }
    }

    [Benchmark]
    public int Contains()
    {
        int count = 0;

        foreach (Point point in _points)
            count += _pond.Contains(point) ? 1 : 0;

        return count;
    }

    [Benchmark]
    public int IntersectsCircle()
    {
        int count = 0;

        foreach (Circle circle in _circles)
            count += _pond.Intersects(circle) ? 1 : 0;

        return count;
    }

    [Benchmark]
    public int IntersectsRect()
    {
        int count = 0;

        foreach (Rect rectangle in _rectangles)
            count += _pond.Intersects(rectangle) ? 1 : 0;

        return count;
    }
}
