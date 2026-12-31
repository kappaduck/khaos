// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Benchmarks.Engine;
using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Benchmarks.Frames.Input;

public class ActionFrameBenchmarks : FrameBenchmark
{
    private readonly SteppedClock _clock = new();
    private readonly Event[] _events = new Event[64];

    [Params(0, 8, 64)]
    public int Events { get; set; }

    [GlobalSetup]
    public void StartEngine()
    {
        Loop = Headless.Start(new ActionGame(), _clock, ActionGame.Actions16());

        for (int i = 0; i < _events.Length; i++)
        {
            Scancode key = (Scancode)((int)Scancode.A + (i / 2 % ActionGame.Buttons));
            _events[i] = i % 2 == 0 ? new Event(new KeyPressed(key)) : new Event(new KeyReleased(key));
        }
    }

    [Benchmark]
    public void FrameWithActions()
    {
        for (int i = 0; i < Events; i++)
            Loop.Dispatch(in _events[i]);

        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        Loop.Iterate();
    }
}
