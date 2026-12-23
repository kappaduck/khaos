// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Tests.Fixtures;

internal sealed class FixedTime(DateTimeOffset utcNow, TimeSpan offset) : TimeProvider
{
    public override TimeZoneInfo LocalTimeZone { get; } = TimeZoneInfo.CreateCustomTimeZone("Khaos test", offset, "Khaos test", "Khaos test");

    public override DateTimeOffset GetUtcNow() => utcNow;
}
