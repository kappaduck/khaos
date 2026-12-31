// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;

namespace KappaDuck.Khaos.Benchmarks.Frames.Loop;

public class TitleFrameBenchmarks : FrameBenchmark
{
    private readonly LoopGame _game = new();

    private int _frame;

    [GlobalSetup]
    public void StartEngine() => Loop = Headless.Start(_game);

    [Benchmark]
    public void FrameWithTitleCounter()
    {
        _game.Window.SetTitle($"Benchmarks - frame {_frame++}");
        Loop.Iterate();
    }

    [Benchmark(Baseline = true)]
    public void FrameWithTitleString()
    {
        _game.Window.Title = "Benchmarks - frame " + _frame++;
        Loop.Iterate();
    }
}
