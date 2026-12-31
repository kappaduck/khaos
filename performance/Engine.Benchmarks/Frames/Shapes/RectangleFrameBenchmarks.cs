// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;

namespace KappaDuck.Khaos.Benchmarks.Frames.Shapes;

public class RectangleFrameBenchmarks : FrameBenchmark
{
    [Params(100, 1_000)]
    public int Rectangles { get; set; }

    [GlobalSetup(Target = nameof(FrameWithRectangles))]
    public void StartRectangles() => StartDrawing(new ShapeScene(Rectangles).DrawRectangles);

    [GlobalSetup(Target = nameof(FrameWithRectanglesInOneCall))]
    public void StartRectanglesInOneCall() => StartDrawing(new ShapeScene(Rectangles).DrawRectanglesInOneCall);

    [Benchmark(Baseline = true)]
    public void FrameWithRectangles() => Loop.Iterate();

    [Benchmark]
    public void FrameWithRectanglesInOneCall() => Loop.Iterate();
}
