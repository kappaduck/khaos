// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;

namespace KappaDuck.Khaos.Benchmarks.Frames.Loop;

public class FixedStepFrameBenchmarks : FrameBenchmark
{
    private readonly SteppedClock _clock = new();

    [Params(0, 1, 2, 4)]
    public int Steps { get; set; }

    [GlobalSetup]
    public void StartEngine() => Loop = Headless.Start(new LoopGame(), _clock);

    [Benchmark]
    public void FrameWithFixedSteps()
    {
        _clock.Advance(Steps * SteppedClock.TicksPerStepAt60Hz);
        Loop.Iterate();
    }
}
