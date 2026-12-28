// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Allocations.Tests.Input;

internal sealed class KeyboardAllocationTests
{
    private readonly Keyboard _keyboard = new();

    [Test]
    public async Task IsDownShouldNotAllocate()
    {
        long allocated = Allocated.By(_keyboard, static keyboard => keyboard.IsDown(Scancode.Space));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task WasPressedShouldNotAllocate()
    {
        long allocated = Allocated.By(_keyboard, static keyboard => keyboard.WasPressed(Scancode.Space));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task WasReleasedShouldNotAllocate()
    {
        long allocated = Allocated.By(_keyboard, static keyboard => keyboard.WasReleased(Scancode.Space));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ApplyShouldNotAllocate()
    {
        Event pressed = new(new KeyPressed(Scancode.Space));

        long allocated = Allocated.By((_keyboard, pressed), static state => state._keyboard.Apply(in state.pressed));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task EndStepShouldNotAllocate()
    {
        long allocated = Allocated.By(_keyboard, static keyboard => keyboard.EndStep());

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task EndFrameShouldNotAllocate()
    {
        long allocated = Allocated.By(_keyboard, static keyboard => keyboard.EndFrame());

        await allocated.Should().BeZero();
    }
}
