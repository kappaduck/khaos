// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Testing.Headless;

namespace KappaDuck.Khaos.Benchmarks.Frames;

public class ShapeObjectFrameBenchmarks
{
    private RunningLoop _loop = null!;
    private ShapeGame _game = null!;

    [Params(100, 1_000)]
    public int Shapes { get; set; }

    [GlobalSetup]
    public void StartEngine()
    {
        _game = new ShapeGame(Shapes);
        _loop = Headless.Start(_game);
    }

    [GlobalCleanup]
    public void StopEngine() => _loop.Dispose();

    [Benchmark(Baseline = true)]
    public void FrameWithOutlinedCirclesFromMethods()
    {
        _game.Draws = ShapeDraw.OutlinedCircles;
        _loop.Iterate();
    }

    [Benchmark]
    public void FrameWithCircleShapesThatDoNotMove()
    {
        _game.Draws = ShapeDraw.CircleShapes;
        _loop.Iterate();
    }

    [Benchmark]
    public void FrameWithCircleShapesThatMove()
    {
        _game.Draws = ShapeDraw.MovingCircleShapes;
        _loop.Iterate();
    }
}
