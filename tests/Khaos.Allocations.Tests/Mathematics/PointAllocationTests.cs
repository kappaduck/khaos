// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Allocations.Tests.Mathematics;

internal sealed class PointAllocationTests
{
    [Test]
    public async Task ClampShouldNotAllocate()
    {
        Point point = new(1000f, -20f);
        Rect bounds = new(0f, 0f, 960f, 540f);

        long allocated = Allocated.By((point, bounds), static state => state.point.Clamp(state.bounds));

        await allocated.Should().BeZero();
    }
}
