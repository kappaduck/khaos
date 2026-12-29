// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;

namespace KappaDuck.Khaos.Tests;

[NotInParallel(Sequential.Engine)]
internal sealed class GameClockTests
{
    private static readonly TimeSpan _halfASecond = TimeSpan.FromSeconds(0.5);

    private readonly GameClock _clock = new LoopClock(new LoopOptions(), SteppedClock.Frequency).Clock;

    [Test]
    public async Task SpeedShouldBeOneByDefault()
    {
        await _clock.Speed.Should().BeEqualTo(1f);
    }

    [Test]
    [Arguments(0f)]
    [Arguments(0.5f)]
    [Arguments(100f)]
    public async Task SpeedShouldKeepAValueItAccepts(float speed)
    {
        _clock.Speed = speed;

        await _clock.Speed.Should().BeEqualTo(speed);
    }

    [Test]
    [Arguments(-0.5f)]
    [Arguments(100.5f)]
    [Arguments(float.NaN)]
    [Arguments(float.PositiveInfinity)]
    public async Task SpeedShouldThrowForAValueItCannotFollow(float speed)
    {
        await Assert.That(() => _clock.Speed = speed)
                    .ThrowsExactly<ArgumentOutOfRangeException>()
                    .WithMessageContaining("from 0 to 100");
    }

    [Test]
    public async Task SpeedShouldThrowOnAnotherThread()
    {
        await Assert.That(() => OtherThread.Call(() => _clock.Speed = 0.5f))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }

    [Test]
    public async Task FrozenShouldBeFalseByDefault()
    {
        await _clock.Frozen.Should().BeFalse();
    }

    [Test]
    public async Task FreezeShouldFreezeTheClock()
    {
        _clock.Freeze(_halfASecond);

        await _clock.Frozen.Should().BeTrue();
    }

    [Test]
    public async Task FreezeShouldDoNothingForNoTime()
    {
        _clock.Freeze(TimeSpan.Zero);

        await _clock.Frozen.Should().BeFalse();
    }

    [Test]
    public async Task FreezeShouldThrowForANegativeDuration()
    {
        await Assert.That(() => _clock.Freeze(-_halfASecond))
                    .ThrowsExactly<ArgumentOutOfRangeException>()
                    .WithParameterName("duration");
    }

    [Test]
    public async Task FreezeShouldThrowOnAnotherThread()
    {
        await Assert.That(() => OtherThread.Call(() => _clock.Freeze(_halfASecond)))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }
}
