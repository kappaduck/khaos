// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Allocations.Tests.Input;

internal sealed class MouseAllocationTests
{
    private readonly Mouse _mouse = new();

    [Test]
    public async Task IsDownShouldNotAllocate()
    {
        long allocated = Allocated.By(_mouse, static mouse => mouse.IsDown(MouseButton.Left));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task WasPressedShouldNotAllocate()
    {
        long allocated = Allocated.By(_mouse, static mouse => mouse.WasPressed(MouseButton.Left));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task WasReleasedShouldNotAllocate()
    {
        long allocated = Allocated.By(_mouse, static mouse => mouse.WasReleased(MouseButton.Left));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task PositionShouldNotAllocate()
    {
        long allocated = Allocated.By(_mouse, static mouse => mouse.Position);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task WasPressedShouldNotAllocateWithAPlace()
    {
        long allocated = Allocated.By(_mouse, static mouse => mouse.WasPressed(MouseButton.Left, out _));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DeltaShouldNotAllocate()
    {
        long allocated = Allocated.By(_mouse, static mouse => mouse.Delta);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task WheelShouldNotAllocate()
    {
        long allocated = Allocated.By(_mouse, static mouse => mouse.Wheel);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task WheelNotchesShouldNotAllocate()
    {
        long allocated = Allocated.By(_mouse, static mouse => mouse.WheelNotches);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ApplyShouldNotAllocate()
    {
        Event moved = new(new MouseMoved(new Point(40f, 30f), new Vector2(5f, 0f)));

        long allocated = Allocated.By((_mouse, moved), static state => state._mouse.Apply(in state.moved));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task EndStepShouldNotAllocate()
    {
        long allocated = Allocated.By(_mouse, static mouse => mouse.EndStep());

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task EndFrameShouldNotAllocate()
    {
        long allocated = Allocated.By(_mouse, static mouse => mouse.EndFrame());

        await allocated.Should().BeZero();
    }
}
