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
    private readonly Point _from = new(12f, 34f);
    private readonly int[] _indices = new int[ShapeGeometry.RectangleOutlineIndices];
    private readonly Rect _rectangle = new(10f, 20f, 30f, 40f);
    private readonly Point _to = new(560f, 78f);
    private readonly SDL_Vertex[] _vertices = new SDL_Vertex[ShapeGeometry.RectangleOutlineVertices];
    private readonly Rect _wholeImage = new(0f, 0f, 1f, 1f);

    [Benchmark]
    public int WriteImage()
    {
        ShapeGeometry.WriteImage(_rectangle, _wholeImage, _color, _vertices, _indices);
        return _indices[5];
    }

    [Benchmark]
    public int WriteLine()
    {
        ShapeGeometry.WriteLine(_from, _to, 2f, _color, _vertices, _indices);
        return _indices[5];
    }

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
