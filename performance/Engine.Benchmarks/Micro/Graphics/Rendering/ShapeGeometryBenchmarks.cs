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
    private readonly int[] _indices = new int[ShapeGeometry.RectangleOutlineIndices];
    private readonly Rect _rectangle = new(10f, 20f, 30f, 40f);
    private readonly SDL_Vertex[] _vertices = new SDL_Vertex[ShapeGeometry.RectangleOutlineVertices];

    [Benchmark]
    public int WriteRectangle()
    {
        ShapeGeometry.WriteRectangle(_rectangle, _color, _vertices, _indices);
        return _indices[5];
    }

    [Benchmark]
    public int WriteRectangleOutline()
    {
        ShapeGeometry.WriteRectangleOutline(_rectangle, 2f, _color, _vertices, _indices);
        return _indices[23];
    }
}
