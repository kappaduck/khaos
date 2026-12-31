// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Benchmarks.Micro.Graphics;

public class Camera2DBenchmarks
{
    private readonly Camera2D _camera = new(new SizeI(1280, 720)) { Center = new Point(900f, 500f), Zoom = 2f };
    private readonly Point _mouse = new(320f, 180f);

    [Params(false, true)]
    public bool Bounded { get; set; }

    [GlobalSetup]
    public void Setup() => _camera.Bounds = Bounded ? new Rect(0f, 0f, 4000f, 2000f) : null;

    [Benchmark]
    public Point ToScreen() => _camera.ToScreen(_mouse);

    [Benchmark]
    public Point ToWorld() => _camera.ToWorld(_mouse);

    [Benchmark]
    public Rect VisibleArea() => _camera.VisibleArea;
}
