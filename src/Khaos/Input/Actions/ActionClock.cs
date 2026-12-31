// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input.Actions;

internal struct ActionClock
{
    private double _before;

    internal double Now { get; private set; }

    internal readonly bool Reaches(double since, float interval)
        => Math.Floor((Now - since) / interval) > Math.Floor((_before - since) / interval);

    internal readonly float Since(double start) => (float)(Now - start);

    internal void Advance(float seconds)
    {
        _before = Now;
        Now += seconds;
    }
}
