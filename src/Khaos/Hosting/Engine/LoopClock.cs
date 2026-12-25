// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Hosting.Engine;

internal sealed class LoopClock
{
    private readonly long _frequency;
    private readonly long _maxElapsed;
    private readonly int _rate;
    private readonly float _stepDelta;

    private long _accumulated;
    private long _elapsed;
    private long _frames;
    private long _last;
    private long _realElapsed;
    private long _steps;

    internal LoopClock(LoopOptions options, long frequency)
    {
        _frequency = frequency;
        _maxElapsed = (long)(options.MaxFrameTime.TotalSeconds * frequency);
        _rate = options.FixedRate;
        _stepDelta = 1f / options.FixedRate;

        Clock = new GameClock(frequency);
    }

    internal float Alpha => (float)((double)_accumulated / _frequency);

    internal GameClock Clock { get; }

    internal GameTime Frame { get; private set; }

    internal int Advance(long now)
    {
        long realElapsed = Math.Clamp(now - _last, 0, _maxElapsed);
        long elapsed = Clock.Scale(realElapsed);
        _last = now;

        _accumulated += elapsed * _rate;
        long steps = _accumulated / _frequency;
        _accumulated -= steps * _frequency;

        _elapsed += elapsed;
        _realElapsed += realElapsed;
        _frames++;

        Frame = new GameTime((float)Seconds(elapsed), Seconds(_elapsed), _frames, (float)Seconds(realElapsed), Seconds(_realElapsed));

        return (int)steps;
    }

    internal GameTime NextStep()
    {
        _steps++;
        return new GameTime(_stepDelta, (double)_steps / _rate, _steps);
    }

    internal void Start(long now) => _last = now;

    private double Seconds(long ticks) => (double)ticks / _frequency;
}
