// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Hosting.Engine;

namespace KappaDuck.Khaos.Benchmarks.Frames;

public class ShapeObjectFrameBenchmarks
{
    private KhaosEngine _engine = null!;
    private ShapeGame _game = null!;

    [Params(100, 1_000)]
    public int Shapes { get; set; }

    [GlobalSetup]
    public void StartEngine()
    {
        _game = new ShapeGame(Shapes);
        _engine = Headless.Start(_game);
    }

    [GlobalCleanup]
    public void StopEngine() => _engine.Dispose();

    [Benchmark(Baseline = true)]
    public void FrameWithOutlinedCirclesFromMethods()
    {
        _game.Draws = ShapeDraw.OutlinedCircles;
        _engine.Iterate();
    }

    [Benchmark]
    public void FrameWithCircleShapesThatDoNotMove()
    {
        _game.Draws = ShapeDraw.CircleShapes;
        _engine.Iterate();
    }

    [Benchmark]
    public void FrameWithCircleShapesThatMove()
    {
        _game.Draws = ShapeDraw.MovingCircleShapes;
        _engine.Iterate();
    }
}
