// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Events.Internals;

internal readonly struct EventContext(float contentScale, float pixelDensity)
{
    internal float ContentScale { get; } = contentScale;

    internal float PixelDensity { get; } = pixelDensity;

    internal int Seat { get; init; }
}
