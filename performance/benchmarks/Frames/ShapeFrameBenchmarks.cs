// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Hosting.Engine;

namespace KappaDuck.Khaos.Benchmarks.Frames;

public class ShapeFrameBenchmarks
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
    public void FrameWithRectangles()
    {
        _game.Draws = ShapeDraw.Rectangles;
        _engine.Iterate();
    }

    [Benchmark]
    public void FrameWithRectanglesInOneCall()
    {
        _game.Draws = ShapeDraw.RectanglesInOneCall;
        _engine.Iterate();
    }

    [Benchmark]
    public void FrameWithTrianglesInOneCall()
    {
        _game.Draws = ShapeDraw.TrianglesInOneCall;
        _engine.Iterate();
    }

    [Benchmark]
    public void FrameWithCircles()
    {
        _game.Draws = ShapeDraw.Circles;
        _engine.Iterate();
    }

    [Benchmark]
    public void FrameWithLines()
    {
        _game.Draws = ShapeDraw.Lines;
        _engine.Iterate();
    }
}
