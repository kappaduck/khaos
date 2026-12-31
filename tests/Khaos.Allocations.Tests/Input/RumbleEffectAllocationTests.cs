// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Input.Gamepads;

namespace KappaDuck.Khaos.Allocations.Tests.Input;

internal sealed class RumbleEffectAllocationTests
{
    private static readonly RumbleEffect _fade = RumbleEffect.Fade(1f, 0f, TimeSpan.FromMinutes(1));
    private static readonly TimeSpan _oneSecond = TimeSpan.FromSeconds(1);

    [Test]
    public async Task ConstantShouldNotAllocate()
    {
        long allocated = Allocated.By(_oneSecond, static duration => RumbleEffect.Constant(1f, 0.5f, duration));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task FadeShouldNotAllocate()
    {
        long allocated = Allocated.By(_oneSecond, static duration => RumbleEffect.Fade(1f, 0f, duration));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task PulseShouldNotAllocate()
    {
        long allocated = Allocated.By(_oneSecond, static length => RumbleEffect.Pulse(1f, length, 3));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task StrengthsAtShouldNotAllocate()
    {
        long allocated = Allocated.By(_fade, static fade => fade.StrengthsAt(0.5d));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task TryAdvanceRumbleShouldNotAllocateWhileAnEffectPlays()
    {
        CurrentRumble rumble = new();
        rumble.Start(in _fade);

        long allocated = Allocated.By(rumble, static playing => playing.TryAdvance(0.25f, out _));

        await allocated.Should().BeZero();
    }
}
