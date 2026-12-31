// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Benchmarks.Micro.Graphics;

public class CanvasPushBenchmarks
{
    private readonly Camera2D _camera = new(new SizeI(640, 360)) { Zoom = 2f };
    private readonly Transform _transform = Transform.Create(new Point(20f, 10f), Angle.FromDegrees(30f), Vector2.One);

    private Canvas _canvas = null!;
    private TestGraphics _graphics = null!;

    [GlobalSetup]
    public void Setup()
    {
        _graphics = Headless.StartGraphics();
        _canvas = new Canvas(_graphics.Renderer);
    }

    [GlobalCleanup]
    public void Cleanup() => _graphics.Dispose();

    [Benchmark]
    public Matrix3x2 PushCamera()
    {
        using RenderScope scope = _canvas.Push(_camera);
        return _canvas.Transform.Matrix;
    }

    [Benchmark]
    public Matrix3x2 PushTransform()
    {
        using RenderScope scope = _canvas.Push(_transform);
        return _canvas.Transform.Matrix;
    }

    [Benchmark]
    public Matrix3x2 PushTransformInsideAnother()
    {
        using RenderScope body = _canvas.Push(_transform);
        using RenderScope arm = _canvas.Push(_transform);

        return _canvas.Transform.Matrix;
    }
}
