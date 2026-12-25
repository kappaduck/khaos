// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Allocations.Tests.Graphics;

internal sealed class Camera2DAllocationTests
{
    private readonly Camera2D _camera = new(new SizeI(640, 360))
    {
        Bounds = new Rect(0f, 0f, 3200f, 1800f),
        Center = new Point(1000f, 500f),
        Rotation = Angle.FromDegrees(30f),
        Zoom = 2f,
    };

    [Test]
    public async Task ToWorldShouldNotAllocate()
    {
        long allocated = Allocated.By(_camera, static camera => camera.ToWorld(new Point(320f, 180f)));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task VisibleAreaShouldNotAllocate()
    {
        long allocated = Allocated.By(_camera, static camera => camera.VisibleArea);

        await allocated.Should().BeZero();
    }
}
