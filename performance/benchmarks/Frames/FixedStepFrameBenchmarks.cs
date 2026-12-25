// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Testing.Headless;

namespace KappaDuck.Khaos.Benchmarks.Frames;

public class FixedStepFrameBenchmarks
{
    private readonly SteppedClock _clock = new();

    private KhaosEngine _engine = null!;

    [Params(0, 1, 2, 4)]
    public int Steps { get; set; }

    [GlobalSetup]
    public void StartEngine() => _engine = Headless.Start(new FrameGame(), _clock);

    [GlobalCleanup]
    public void StopEngine() => _engine.Dispose();

    [Benchmark]
    public void FrameWithFixedSteps()
    {
        _clock.Advance(Steps * SteppedClock.TicksPerStepAt60Hz);
        _engine.Iterate();
    }
}
