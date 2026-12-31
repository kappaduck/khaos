// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;

namespace KappaDuck.Khaos.Benchmarks.Frames.Loop;

internal sealed class LoopGame() : Game2D("Benchmarks", 1280, 720)
{
    internal float Height { get; private set; }

    internal double Seconds { get; private set; }

    protected internal override void Draw(Canvas canvas, Frame frame)
    {
    }

    protected internal override void FixedUpdate(GameTime time) => Height += 9.81f * time.Delta;

    protected internal override void Update(GameTime time) => Seconds = time.Total;
}
