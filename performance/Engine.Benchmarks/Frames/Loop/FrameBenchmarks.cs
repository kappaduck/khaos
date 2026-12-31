// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;

namespace KappaDuck.Khaos.Benchmarks.Frames.Loop;

public class FrameBenchmarks : FrameBenchmark
{
    [GlobalSetup(Target = nameof(EmptyFrame))]
    public void StartEngine() => Loop = Headless.Start(new LoopGame());

    [GlobalSetup(Target = nameof(EmptyFrameWithBars))]
    public void StartEngineWithBars() => Loop = Headless.StartWithBars(new LoopGame());

    [Benchmark]
    public void EmptyFrame() => Loop.Iterate();

    [Benchmark]
    public void EmptyFrameWithBars() => Loop.Iterate();
}
