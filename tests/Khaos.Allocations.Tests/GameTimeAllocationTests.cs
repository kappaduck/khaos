// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Allocations.Tests;

internal sealed class GameTimeAllocationTests
{
    private static readonly GameTime _slowed = new(0.25f, 1.5, 3, 0.5f, 2.0);

    [Test]
    public async Task RealShouldNotAllocate()
    {
        long allocated = Allocated.By(_slowed, static time => time.Real);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task EqualsShouldNotAllocate()
    {
        long allocated = Allocated.By(_slowed, static time => time == time.Real);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task GetHashCodeShouldNotAllocate()
    {
        long allocated = Allocated.By(_slowed, static time => time.GetHashCode());

        await allocated.Should().BeZero();
    }
}
