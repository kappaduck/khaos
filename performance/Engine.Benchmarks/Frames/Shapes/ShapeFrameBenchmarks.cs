// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;

namespace KappaDuck.Khaos.Benchmarks.Frames.Shapes;

public class ShapeFrameBenchmarks : FrameBenchmark
{
    [Params(100, 1_000)]
    public int Shapes { get; set; }

    [GlobalSetup(Target = nameof(FrameWithCircles))]
    public void StartCircles() => StartDrawing(new ShapeScene(Shapes).DrawCircles);

    [GlobalSetup(Target = nameof(FrameWithLines))]
    public void StartLines() => StartDrawing(new ShapeScene(Shapes).DrawLines);

    [GlobalSetup(Target = nameof(FrameWithTrianglesInOneCall))]
    public void StartTrianglesInOneCall() => StartDrawing(new ShapeScene(Shapes).DrawTrianglesInOneCall);

    [Benchmark]
    public void FrameWithCircles() => Loop.Iterate();

    [Benchmark]
    public void FrameWithLines() => Loop.Iterate();

    [Benchmark]
    public void FrameWithTrianglesInOneCall() => Loop.Iterate();
}
