// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Globalization;

namespace KappaDuck.Khaos.Allocations.Tests.Mathematics;

internal sealed class TransformAllocationTests
{
    [Test]
    public async Task CreateShouldNotAllocate()
    {
        long allocated = Allocated.By(Angle.FromDegrees(30f), static rotation => Transform.Create(new Point(10f, 20f), rotation, new(2f, 2f), new Point(8f, 8f)));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task CreateRotationShouldNotAllocate()
    {
        long allocated = Allocated.By(Angle.FromDegrees(30f), static rotation => Transform.CreateRotation(rotation));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task CreateRotationAroundACenterShouldNotAllocate()
    {
        long allocated = Allocated.By(Angle.FromDegrees(30f), static rotation => Transform.CreateRotation(rotation, new Point(2f, 2f)));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task TryFormatShouldNotAllocate()
    {
        char[] buffer = new char[128];
        Transform transform = Transform.Create(new Point(10f, 20f), Angle.FromDegrees(30f), new(2f, 2f));

        long allocated = Allocated.By((transform, buffer), static state => state.transform.TryFormat(state.buffer, out _, default, CultureInfo.InvariantCulture));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task TransformRectShouldNotAllocate()
    {
        Transform transform = Transform.Create(new Point(10f, 20f), Angle.FromDegrees(30f), new(2f, 2f));
        Rect rect = new(0f, 0f, 64f, 32f);

        long allocated = Allocated.By((transform, rect), static state => state.transform.TransformRect(state.rect));

        await allocated.Should().BeZero();
    }
}
