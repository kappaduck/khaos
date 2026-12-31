// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;
using KappaDuck.Khaos.Graphics;

namespace KappaDuck.Khaos.Benchmarks.Frames.Shapes;

public class KeptShapeFrameBenchmarks : FrameBenchmark
{
    [Params(100, 1_000)]
    public int Shapes { get; set; }

    [GlobalSetup(Target = nameof(FrameWithHexagons))]
    public void StartHexagons() => Start(static scene => scene.DrawHexagons);

    [GlobalSetup(Target = nameof(FrameWithRectangleOutlines))]
    public void StartRectangleOutlines() => Start(static scene => scene.DrawRectangleOutlines);

    [GlobalSetup(Target = nameof(FrameWithRectangleShapes))]
    public void StartRectangleShapes() => Start(static scene => scene.DrawRectangles);

    [GlobalSetup(Target = nameof(FrameWithTexturedRectangles))]
    public void StartTexturedRectangles() => Start(static scene => scene.DrawTexturedRectangles);

    [Benchmark]
    public void FrameWithHexagons() => Loop.Iterate();

    [Benchmark]
    public void FrameWithRectangleOutlines() => Loop.Iterate();

    [Benchmark]
    public void FrameWithRectangleShapes() => Loop.Iterate();

    [Benchmark]
    public void FrameWithTexturedRectangles() => Loop.Iterate();

    private void Start(Func<KeptShapeScene, Action<Canvas>> drawing)
    {
        KeptShapeScene scene = new(Shapes);
        StartDrawing(drawing(scene), scene.Load);
    }
}
