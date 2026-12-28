// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Testing.Headless;

namespace KappaDuck.Khaos.Benchmarks.Frames;

public class EventFrameBenchmarks
{
    private RunningLoop _loop = null!;

    private int _frame;

    [Params(0, 8, 64)]
    public int Events { get; set; }

    [GlobalSetup]
    public void StartEngine() => _loop = Headless.Start(new FrameGame());

    [GlobalCleanup]
    public void StopEngine() => _loop.Dispose();

    [Benchmark]
    public void FrameWithEvents()
    {
        QueuedEvents.Push(Events, _frame++);
        SDLEvents.Dispatch(_loop);
        _loop.Iterate();
    }
}
