// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Benchmarks.Micro.Graphics.Rendering;

public class VertexBenchmarks
{
    private const int Seed = 42;

    private readonly Rect _bounds = new(0f, 0f, 100f, 100f);
    private readonly Matrix3x2 _matrix = Transform.Create(new Point(320f, 180f), Angle.FromDegrees(30f), new Vector2(2f, 2f)).Matrix;
    private readonly Rect _wholeImage = new(0f, 0f, 1f, 1f);

    private SDL_Vertex[] _transformed = [];
    private SDL_Vertex[] _vertices = [];

    [Params(4, 32, 256)]
    public int Vertices { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        Random random = new(Seed);

        _transformed = new SDL_Vertex[Vertices];
        _vertices = new SDL_Vertex[Vertices];

        for (int i = 0; i < Vertices; i++)
            _vertices[i] = new SDL_Vertex(new Point(random.NextSingle() * 100f, random.NextSingle() * 100f), new SDL_FColor(Color.Teal));
    }

    [Benchmark]
    public float StretchImage()
    {
        ShapeGeometry.StretchImage(_vertices, _bounds, _wholeImage);
        return _vertices[0].Position.X;
    }

    [Benchmark]
    public float TransformVertices()
    {
        ShapeGeometry.Transform(_vertices, _matrix, _transformed);
        return _transformed[0].Position.X;
    }
}
