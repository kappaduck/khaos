// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Testing.Headless;

namespace KappaDuck.Khaos.Benchmarks.Frames;

public class FrameBenchmarks
{
    private readonly FrameGame _game = new();

    private RunningLoop _loop = null!;

    private int _frame;

    [GlobalSetup]
    public void StartEngine() => _loop = Headless.Start(_game);

    [GlobalCleanup]
    public void StopEngine() => _loop.Dispose();

    [Benchmark(Baseline = true)]
    public void EmptyFrame() => _loop.Iterate();

    [Benchmark]
    public void FrameWithTitleCounter()
    {
        _game.Window.SetTitle($"Benchmarks - frame {_frame++}");
        _loop.Iterate();
    }

    [Benchmark]
    public void FrameWithTitleString()
    {
        _game.Window.Title = "Benchmarks - frame " + _frame++;
        _loop.Iterate();
    }
}
