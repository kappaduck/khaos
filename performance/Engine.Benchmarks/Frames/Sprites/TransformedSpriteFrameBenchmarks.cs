// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;
using KappaDuck.Khaos.Graphics;

namespace KappaDuck.Khaos.Benchmarks.Frames.Sprites;

public class TransformedSpriteFrameBenchmarks : FrameBenchmark
{
    [Params(100, 1_000)]
    public int Sprites { get; set; }

    [GlobalSetup(Target = nameof(FrameWithSpritesInCamera))]
    public void StartSpritesInCamera() => Start(static scene => scene.DrawInCamera);

    [GlobalSetup(Target = nameof(FrameWithSpritesThatTurn))]
    public void StartSpritesThatTurn() => Start(static scene => scene.DrawTurningSprites);

    [Benchmark]
    public void FrameWithSpritesInCamera() => Loop.Iterate();

    [Benchmark]
    public void FrameWithSpritesThatTurn() => Loop.Iterate();

    private void Start(Func<SpriteScene, Action<Canvas>> drawing)
    {
        SpriteScene scene = new(Sprites);
        StartDrawing(drawing(scene), scene.Load);
    }
}
