// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input.Actions;

internal struct PushDirection
{
    private const float BackAt = 0.3f;
    private const float PushedAt = 0.5f;

    internal int Way { get; private set; }

    internal bool Move(float value)
    {
        int way = WayOf(value);

        if (way == Way)
            return false;

        Way = way;
        return true;
    }

    internal static int ZoneOf(float value)
    {
        float distance = MathF.Abs(value);

        if (distance >= PushedAt)
            return 2 * MathF.Sign(value);

        return distance >= BackAt ? MathF.Sign(value) : 0;
    }

    private readonly int WayOf(float value)
    {
        if (MathF.Abs(value) >= PushedAt)
            return MathF.Sign(value);

        return value * Way >= BackAt ? Way : 0;
    }
}
