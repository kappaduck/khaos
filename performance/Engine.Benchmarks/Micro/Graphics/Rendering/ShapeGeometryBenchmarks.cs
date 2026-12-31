// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Benchmarks.Micro.Graphics.Rendering;

public class ShapeGeometryBenchmarks
{
    private readonly SDL_FColor _color = new(Color.Teal);
    private readonly int[] _indices = new int[ShapeGeometry.RingIndices(CircleSegments.Maximum)];
    private readonly SDL_Vertex[] _vertices = new SDL_Vertex[ShapeGeometry.RingVertices(CircleSegments.Maximum)];

    [Params(8, 32, 128)]
    public int Segments { get; set; }

    [Benchmark(Baseline = true)]
    public int WriteRectangle()
    {
        ShapeGeometry.WriteRectangle(new Rect(10f, 20f, 30f, 40f), _color, _vertices, _indices);
        return _indices[5];
    }

    [Benchmark]
    public int WriteRectangleOutline()
    {
        ShapeGeometry.WriteRectangleOutline(new Rect(10f, 20f, 30f, 40f), 2f, _color, _vertices, _indices);
        return _indices[23];
    }

    [Benchmark]
    public int WriteDisc()
    {
        ShapeGeometry.WriteDisc(new Point(50f, 60f), 20f, Segments, _color, _vertices, _indices);
        return _indices[2];
    }

    [Benchmark]
    public int WriteRing()
    {
        ShapeGeometry.WriteRing(new Point(50f, 60f), 20f, 3f, Segments, _color, _vertices, _indices);
        return _indices[5];
    }

    [Benchmark]
    public int CircleSegmentsFor() => CircleSegments.For(Segments * 4f);
}
