// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;

namespace KappaDuck.Khaos.Benchmarks.Frames.Shapes;

public class ShapeObjectFrameBenchmarks : FrameBenchmark
{
    [Params(100, 1_000)]
    public int Shapes { get; set; }

    [GlobalSetup(Target = nameof(FrameWithOutlinedCirclesFromMethods))]
    public void StartOutlinedCirclesFromMethods() => StartDrawing(new CircleScene(Shapes).DrawWithMethods);

    [GlobalSetup(Target = nameof(FrameWithCircleShapesThatDoNotMove))]
    public void StartCircleShapesThatDoNotMove() => StartDrawing(new CircleScene(Shapes).DrawShapes);

    [GlobalSetup(Target = nameof(FrameWithCircleShapesThatMove))]
    public void StartCircleShapesThatMove() => StartDrawing(new CircleScene(Shapes).DrawMovingShapes);

    [Benchmark(Baseline = true)]
    public void FrameWithOutlinedCirclesFromMethods() => Loop.Iterate();

    [Benchmark]
    public void FrameWithCircleShapesThatDoNotMove() => Loop.Iterate();

    [Benchmark]
    public void FrameWithCircleShapesThatMove() => Loop.Iterate();
}
