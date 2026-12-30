// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using TUnit.Core.Executors;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class RumbleEffectTests
{
    private static readonly TimeSpan _belowZero = TimeSpan.FromSeconds(-1);
    private static readonly TimeSpan _oneSecond = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan _quarterSecond = TimeSpan.FromSeconds(0.25);

    [Test]
    public async Task DefaultShouldBeSilent()
    {
        RumbleEffect effect = default;

        (float strong, float weak) = effect.StrengthsAt(0d);

        await (strong, weak).Should().BeEqualTo((0f, 0f));
    }

    [Test]
    public async Task DefaultShouldLastNoTime()
    {
        RumbleEffect effect = default;

        await effect.Duration.Should().BeEqualTo(TimeSpan.Zero);
    }

    [Test]
    public async Task ConstantShouldLastItsDuration()
    {
        RumbleEffect effect = RumbleEffect.Constant(0.25f, 0.75f, _oneSecond);

        await effect.Duration.Should().BeEqualTo(_oneSecond);
    }

    [Test]
    public async Task ConstantShouldKeepItsTwoStrengthsUntilItsEnd()
    {
        RumbleEffect effect = RumbleEffect.Constant(0.25f, 0.75f, _oneSecond);

        (float strong, float weak) = effect.StrengthsAt(0.5d);

        await (strong, weak).Should().BeEqualTo((0.25f, 0.75f));
    }

    [Test]
    public async Task ConstantShouldBeSilentPastItsEnd()
    {
        RumbleEffect effect = RumbleEffect.Constant(0.25f, 0.75f, _oneSecond);

        (float strong, float weak) = effect.StrengthsAt(1d);

        await (strong, weak).Should().BeEqualTo((0f, 0f));
    }

    [Test]
    public async Task ConstantShouldKeepAStrengthBetweenZeroAndOne()
    {
        RumbleEffect effect = RumbleEffect.Constant(-1f, 2f, _oneSecond);

        (float strong, float weak) = effect.StrengthsAt(0d);

        await (strong, weak).Should().BeEqualTo((0f, 1f));
    }

    [Test]
    public async Task ConstantShouldRefuseADurationBelowZero()
    {
        await Assert.That(static () => RumbleEffect.Constant(1f, 1f, _belowZero))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task PulseShouldLastItsPulsesAndTheRestsBetweenThem()
    {
        RumbleEffect effect = RumbleEffect.Pulse(0.5f, _quarterSecond, 3);

        await effect.Duration.Should().BeEqualTo(TimeSpan.FromSeconds(1.25));
    }

    [Test]
    public async Task PulseShouldRumbleDuringAPulse()
    {
        RumbleEffect effect = RumbleEffect.Pulse(0.5f, _quarterSecond, 3);

        (float strong, float weak) = effect.StrengthsAt(0.125d);

        await (strong, weak).Should().BeEqualTo((0.5f, 0.5f));
    }

    [Test]
    public async Task PulseShouldRestBetweenTwoPulses()
    {
        RumbleEffect effect = RumbleEffect.Pulse(0.5f, _quarterSecond, 3);

        (float strong, float weak) = effect.StrengthsAt(0.375d);

        await (strong, weak).Should().BeEqualTo((0f, 0f));
    }

    [Test]
    public async Task PulseShouldRumbleAgainAtTheNextPulse()
    {
        RumbleEffect effect = RumbleEffect.Pulse(0.5f, _quarterSecond, 3);

        (float strong, float weak) = effect.StrengthsAt(0.625d);

        await (strong, weak).Should().BeEqualTo((0.5f, 0.5f));
    }

    [Test]
    public async Task PulseShouldBeSilentPastItsLastPulse()
    {
        RumbleEffect effect = RumbleEffect.Pulse(0.5f, _quarterSecond, 3);

        (float strong, float weak) = effect.StrengthsAt(1.25d);

        await (strong, weak).Should().BeEqualTo((0f, 0f));
    }

    [Test]
    public async Task PulseShouldKeepItsStrengthBetweenZeroAndOne()
    {
        RumbleEffect effect = RumbleEffect.Pulse(2f, _quarterSecond, 3);

        (float strong, float weak) = effect.StrengthsAt(0d);

        await (strong, weak).Should().BeEqualTo((1f, 1f));
    }

    [Test]
    public async Task PulseShouldRefuseALengthBelowZero()
    {
        await Assert.That(static () => RumbleEffect.Pulse(1f, _belowZero, 3))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task PulseShouldRefuseACountBelowOne()
    {
        await Assert.That(static () => RumbleEffect.Pulse(1f, _quarterSecond, 0))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task FadeShouldLastItsDuration()
    {
        RumbleEffect effect = RumbleEffect.Fade(1f, 0f, _oneSecond);

        await effect.Duration.Should().BeEqualTo(_oneSecond);
    }

    [Test]
    public async Task FadeShouldStartAtItsFirstStrength()
    {
        RumbleEffect effect = RumbleEffect.Fade(1f, 0f, _oneSecond);

        (float strong, float weak) = effect.StrengthsAt(0d);

        await (strong, weak).Should().BeEqualTo((1f, 1f));
    }

    [Test]
    public async Task FadeShouldBeHalfwayAtHalfItsDuration()
    {
        RumbleEffect effect = RumbleEffect.Fade(1f, 0f, _oneSecond);

        (float strong, float weak) = effect.StrengthsAt(0.5d);

        await (strong, weak).Should().BeEqualTo((0.5f, 0.5f));
    }

    [Test]
    public async Task FadeShouldBeHalfwayAtHalfALongerDuration()
    {
        RumbleEffect effect = RumbleEffect.Fade(1f, 0f, TimeSpan.FromSeconds(4));

        (float strong, float weak) = effect.StrengthsAt(2d);

        await (strong, weak).Should().BeEqualTo((0.5f, 0.5f));
    }

    [Test]
    public async Task FadeShouldGrowWhenItsLastStrengthIsTheHighest()
    {
        RumbleEffect effect = RumbleEffect.Fade(0f, 1f, _oneSecond);

        (float strong, float weak) = effect.StrengthsAt(0.75d);

        await (strong, weak).Should().BeEqualTo((0.75f, 0.75f));
    }

    [Test]
    public async Task FadeShouldBeSilentPastItsEnd()
    {
        RumbleEffect effect = RumbleEffect.Fade(0f, 1f, _oneSecond);

        (float strong, float weak) = effect.StrengthsAt(1d);

        await (strong, weak).Should().BeEqualTo((0f, 0f));
    }

    [Test]
    public async Task FadeShouldKeepItsStrengthsBetweenZeroAndOne()
    {
        RumbleEffect effect = RumbleEffect.Fade(2f, 2f, _oneSecond);

        (float strong, float weak) = effect.StrengthsAt(0.5d);

        await (strong, weak).Should().BeEqualTo((1f, 1f));
    }

    [Test]
    public async Task FadeShouldRefuseADurationBelowZero()
    {
        await Assert.That(static () => RumbleEffect.Fade(1f, 0f, _belowZero))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task EqualsShouldBeTrueForTwoEffectsMadeTheSameWay()
    {
        RumbleEffect first = RumbleEffect.Pulse(0.5f, _quarterSecond, 3);
        RumbleEffect second = RumbleEffect.Pulse(0.5f, _quarterSecond, 3);

        bool equal = first.Equals(second);

        await equal.Should().BeTrue();
    }

    [Test]
    public async Task EqualsShouldBeFalseForTwoEffectsOfDifferentShapes()
    {
        RumbleEffect constant = RumbleEffect.Constant(0.5f, 0.5f, _oneSecond);
        RumbleEffect fade = RumbleEffect.Fade(0.5f, 0.5f, _oneSecond);

        bool equal = constant.Equals(fade);

        await equal.Should().BeFalse();
    }

    [Test]
    public async Task DurationShouldStayAboveZeroForAsManyPulsesAsPossible()
    {
        RumbleEffect effect = RumbleEffect.Pulse(1f, _quarterSecond, int.MaxValue);

        await effect.Duration.Should().BeGreaterThan(TimeSpan.Zero);
    }

    [Test]
    public async Task DurationShouldAcceptTheLongestTimeSpan()
    {
        RumbleEffect effect = RumbleEffect.Constant(1f, 1f, TimeSpan.MaxValue);

        await Assert.That(() => effect.Duration).ThrowsNothing();
    }

    [Test]
    [Culture("en-US")]
    public async Task ToStringShouldDescribeAConstant()
    {
        string text = RumbleEffect.Constant(0.5f, 1f, TimeSpan.FromSeconds(0.5)).ToString();

        await text.Should().BeEqualTo("Constant rumble 0.5 and 1 for 0.5 s");
    }

    [Test]
    [Culture("en-US")]
    public async Task ToStringShouldDescribeAFade()
    {
        string text = RumbleEffect.Fade(1f, 0f, TimeSpan.FromSeconds(2)).ToString();

        await text.Should().BeEqualTo("Fade from 1 to 0 over 2 s");
    }

    [Test]
    [Culture("en-US")]
    public async Task ToStringShouldDescribeAPulse()
    {
        string text = RumbleEffect.Pulse(0.8f, TimeSpan.FromSeconds(0.1), 3).ToString();

        await text.Should().BeEqualTo("3 pulses of 0.8, 0.1 s each");
    }

    [Test]
    [Culture("en-US")]
    public async Task ToStringShouldDescribeOnePulseInTheSingular()
    {
        string text = RumbleEffect.Pulse(0.8f, TimeSpan.FromSeconds(0.1), 1).ToString();

        await text.Should().BeEqualTo("1 pulse of 0.8, 0.1 s each");
    }
}
