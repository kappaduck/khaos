// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;

namespace KappaDuck.Khaos.Benchmarks.Frames.Sprites;

public class AnimatedSpriteFrameBenchmarks : FrameBenchmark
{
    [Params(100, 1_000)]
    public int Sprites { get; set; }

    [GlobalSetup]
    public void StartAnimatedSprites()
    {
        SheetScene scene = new(Sprites);
        StartDrawing(scene.DrawAnimatedSprites, scene.Load);
    }

    [Benchmark]
    public void FrameWithAnimatedSprites() => Loop.Iterate();
}
