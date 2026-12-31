// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Benchmarks.Micro.Graphics.Rendering;

public class CircleGeometryBenchmarks
{
    private readonly SDL_FColor _color = new(Color.Teal);
    private readonly int[] _indices = new int[ShapeGeometry.RingIndices(CircleSegments.Maximum)];
    private readonly SDL_Vertex[] _vertices = new SDL_Vertex[ShapeGeometry.RingVertices(CircleSegments.Maximum)];

    [Params(8, 32, 128)]
    public int Segments { get; set; }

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
}
