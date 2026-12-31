// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;
using KappaDuck.Khaos.Graphics;

namespace KappaDuck.Khaos.Benchmarks.Frames.Sprites;

public class SpriteFrameBenchmarks : FrameBenchmark
{
    [Params(100, 1_000)]
    public int Sprites { get; set; }

    [GlobalSetup(Target = nameof(FrameWithTextureMethods))]
    public void StartTextureMethods() => Start(static scene => scene.DrawWithMethods);

    [GlobalSetup(Target = nameof(FrameWithSpritesThatDoNotMove))]
    public void StartSpritesThatDoNotMove() => Start(static scene => scene.DrawSprites);

    [GlobalSetup(Target = nameof(FrameWithSpritesThatMove))]
    public void StartSpritesThatMove() => Start(static scene => scene.DrawMovingSprites);

    [GlobalSetup(Target = nameof(FrameWithSpritesInOneCall))]
    public void StartSpritesInOneCall() => Start(static scene => scene.DrawInOneCall);

    [Benchmark(Baseline = true)]
    public void FrameWithTextureMethods() => Loop.Iterate();

    [Benchmark]
    public void FrameWithSpritesThatDoNotMove() => Loop.Iterate();

    [Benchmark]
    public void FrameWithSpritesThatMove() => Loop.Iterate();

    [Benchmark]
    public void FrameWithSpritesInOneCall() => Loop.Iterate();

    private void Start(Func<SpriteScene, Action<Canvas>> drawing)
    {
        SpriteScene scene = new(Sprites);
        StartDrawing(drawing(scene), scene.Load);
    }
}
