// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;
using KappaDuck.Khaos.Graphics;

namespace KappaDuck.Khaos.Benchmarks.Frames.Sprites;

public class TileFrameBenchmarks : FrameBenchmark
{
    [Params(100, 1_000)]
    public int Tiles { get; set; }

    [GlobalSetup(Target = nameof(FrameWithTiles))]
    public void StartTiles() => Start(static scene => scene.DrawTiles);

    [GlobalSetup(Target = nameof(FrameWithTilesOfTwoTextures))]
    public void StartTilesOfTwoTextures() => Start(static scene => scene.DrawTilesOfTwoTextures);

    [Benchmark(Baseline = true)]
    public void FrameWithTiles() => Loop.Iterate();

    [Benchmark]
    public void FrameWithTilesOfTwoTextures() => Loop.Iterate();

    private void Start(Func<SheetScene, Action<Canvas>> drawing)
    {
        SheetScene scene = new(Tiles);
        StartDrawing(drawing(scene), scene.Load);
    }
}
