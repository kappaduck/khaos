// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;

namespace KappaDuck.Khaos.Benchmarks.Frames.Events;

public class EventFrameBenchmarks : FrameBenchmark
{
    private int _frame;

    [Params(0, 8, 64)]
    public int Events { get; set; }

    [GlobalSetup]
    public void StartEngine() => Loop = Headless.Start(new EventGame());

    [Benchmark]
    public void FrameWithEvents()
    {
        QueuedEvents.Push(Events, _frame++);

        SDLEvents.Dispatch(Loop);
        Loop.Iterate();
    }
}
