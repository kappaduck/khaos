// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;
using KappaDuck.Khaos.Benchmarks.Frames.Events;
using KappaDuck.Khaos.Events;

namespace KappaDuck.Khaos.Benchmarks.Micro.Events;

public class CustomEventBenchmarks
{
    private RunningLoop _loop = null!;
    private int _points;

    [GlobalSetup]
    public void StartEngine() => _loop = Headless.Start(new EventGame());

    [GlobalCleanup]
    public void StopEngine() => _loop.Dispose();

    [Benchmark]
    public bool PushAndReceive()
    {
        bool pushed = EventQueue.TryPush(new ScoreChanged(_points++));
        SDLEvents.Dispatch(_loop);

        return pushed;
    }
}
