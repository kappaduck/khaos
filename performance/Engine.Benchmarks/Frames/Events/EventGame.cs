// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Benchmarks.Frames.Events;

internal sealed class EventGame() : Game2D("Benchmarks", 1280, 720)
{
    internal int Jumps { get; private set; }

    internal int Score { get; private set; }

    internal SizeI WindowSize { get; private set; }

    protected internal override void Draw(Canvas canvas, Frame frame)
    {
    }

    protected internal override void OnEvent(Event e)
    {
        switch (e)
        {
            case KeyPressed { Code: Scancode.Space }:
                Jumps++;
                break;
            case WindowResized resized:
                WindowSize = resized.Size;
                break;
            case CustomEvent { FrameEvents: ScoreChanged changed }:
                Score = changed.Points;
                break;
        }
    }
}
