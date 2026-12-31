// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Input.Gamepads;

namespace KappaDuck.Khaos.Tests.Input.Gamepads;

internal sealed class CurrentRumbleTests
{
    private const float OneFrame = 1f / 64f;
    private const float QuarterSecond = 0.25f;
    private const float HalfSecond = 0.5f;
    private const float JustBeforeRenewal = 29f;

    private static readonly RumbleEffect _fade = RumbleEffect.Fade(1f, 0f, TimeSpan.FromSeconds(1));
    private static readonly RumbleEffect _oneSecond = RumbleEffect.Constant(1f, 0f, TimeSpan.FromSeconds(1));
    private static readonly RumbleEffect _twoMinutes = RumbleEffect.Constant(1f, 1f, TimeSpan.FromMinutes(2));
    private static readonly RumbleEffect _twoPulses = RumbleEffect.Pulse(1f, TimeSpan.FromSeconds(0.25), 2);

    private CurrentRumble _rumble;

    [Test]
    public async Task TryAdvanceShouldAskForNothingBeforeAnyEffect()
    {
        bool asked = _rumble.TryAdvance(OneFrame, out _);

        await asked.Should().BeFalse();
    }

    [Test]
    public async Task TryAdvanceShouldAskForTheMotorsAsSoonAsAnEffectPlays()
    {
        _rumble.Start(in _oneSecond);

        bool asked = _rumble.TryAdvance(0f, out _);

        await asked.Should().BeTrue();
    }

    [Test]
    public async Task TryAdvanceShouldAskForTheStrengthsOfTheEffect()
    {
        _rumble.Start(in _oneSecond);

        _ = _rumble.TryAdvance(0f, out MotorCommand command);

        await (command.Strong, command.Weak).Should().BeEqualTo((ushort.MaxValue, ushort.MinValue));
    }

    [Test]
    public async Task TryAdvanceShouldAskForTheTimeTheEffectHasLeft()
    {
        _rumble.Start(in _oneSecond);
        _ = _rumble.TryAdvance(0f, out _);
        _rumble.SendAgain();

        _ = _rumble.TryAdvance(QuarterSecond, out MotorCommand command);

        await command.Milliseconds.Should().BeEqualTo(750u);
    }

    [Test]
    public async Task TryAdvanceShouldAskForNothingWhileTheStrengthsStay()
    {
        _rumble.Start(in _oneSecond);
        _ = _rumble.TryAdvance(0f, out _);

        bool asked = _rumble.TryAdvance(OneFrame, out _);

        await asked.Should().BeFalse();
    }

    [Test]
    public async Task TryAdvanceShouldAskToStopTheMotorsAtTheEndOfTheEffect()
    {
        _rumble.Start(in _oneSecond);
        _ = _rumble.TryAdvance(0f, out _);
        _ = _rumble.TryAdvance(HalfSecond, out _);

        bool asked = _rumble.TryAdvance(HalfSecond, out MotorCommand command);

        await (asked, command).Should().BeEqualTo((true, MotorCommand.Stop));
    }

    [Test]
    public async Task TryAdvanceShouldAskForNothingOnceTheEffectIsOver()
    {
        _rumble.Start(in _oneSecond);
        _ = _rumble.TryAdvance(0f, out _);
        _ = _rumble.TryAdvance(1f, out _);

        bool asked = _rumble.TryAdvance(OneFrame, out _);

        await asked.Should().BeFalse();
    }

    [Test]
    public async Task TryAdvanceShouldAskToStopTheMotorsForAnEffectThatLastsNoTime()
    {
        RumbleEffect noTime = RumbleEffect.Constant(1f, 1f, TimeSpan.Zero);
        _rumble.Start(in noTime);

        bool asked = _rumble.TryAdvance(0f, out MotorCommand command);

        await (asked, command).Should().BeEqualTo((true, MotorCommand.Stop));
    }

    [Test]
    public async Task TryAdvanceShouldAskForNothingWhileAFadeMovesLessThanAVisibleStep()
    {
        _rumble.Start(in _fade);
        _ = _rumble.TryAdvance(0f, out _);

        bool asked = _rumble.TryAdvance(OneFrame, out _);

        await asked.Should().BeFalse();
    }

    [Test]
    public async Task TryAdvanceShouldAskForTheMotorsOnceAFadeMovedByAVisibleStep()
    {
        _rumble.Start(in _fade);
        _ = _rumble.TryAdvance(0f, out _);

        bool asked = _rumble.TryAdvance(4 * OneFrame, out _);

        await asked.Should().BeTrue();
    }

    [Test]
    public async Task TryAdvanceShouldAskToRestTheMotorsBetweenTwoPulses()
    {
        _rumble.Start(in _twoPulses);
        _ = _rumble.TryAdvance(0f, out _);

        _ = _rumble.TryAdvance(QuarterSecond, out MotorCommand command);

        await (command.Strong, command.Weak).Should().BeEqualTo((ushort.MinValue, ushort.MinValue));
    }

    [Test]
    public async Task TryAdvanceShouldAskForTheMotorsAgainAtTheNextPulse()
    {
        _rumble.Start(in _twoPulses);
        _ = _rumble.TryAdvance(0f, out _);
        _ = _rumble.TryAdvance(QuarterSecond, out _);

        _ = _rumble.TryAdvance(QuarterSecond, out MotorCommand command);

        await (command.Strong, command.Weak).Should().BeEqualTo((ushort.MaxValue, ushort.MaxValue));
    }

    [Test]
    public async Task TryAdvanceShouldAskForAVeryWeakPulseToRestToo()
    {
        RumbleEffect weak = RumbleEffect.Pulse(0.01f, TimeSpan.FromSeconds(0.25), 2);
        _rumble.Start(in weak);
        _ = _rumble.TryAdvance(0f, out _);

        bool asked = _rumble.TryAdvance(QuarterSecond, out _);

        await asked.Should().BeTrue();
    }

    [Test]
    public async Task TryAdvanceShouldAskAgainBeforeTheMotorsStopOnTheirOwn()
    {
        _rumble.Start(in _twoMinutes);
        _ = _rumble.TryAdvance(0f, out _);
        _ = _rumble.TryAdvance(JustBeforeRenewal, out _);

        bool asked = _rumble.TryAdvance(1f, out _);

        await asked.Should().BeTrue();
    }

    [Test]
    public async Task TryAdvanceShouldNotAskAgainWhileTheMotorsStillHaveTime()
    {
        _rumble.Start(in _twoMinutes);
        _ = _rumble.TryAdvance(0f, out _);

        bool asked = _rumble.TryAdvance(JustBeforeRenewal, out _);

        await asked.Should().BeFalse();
    }

    [Test]
    public async Task TryAdvanceShouldAcceptAnEffectWithoutAnEnd()
    {
        RumbleEffect endless = RumbleEffect.Constant(1f, 1f, TimeSpan.MaxValue);
        _rumble.Start(in endless);

        await Assert.That(() => _rumble.TryAdvance(0f, out _)).ThrowsNothing();
    }

    [Test]
    public async Task TryAdvanceShouldAskForNothingRightAfterARenewal()
    {
        _rumble.Start(in _twoMinutes);
        _ = _rumble.TryAdvance(0f, out _);
        _ = _rumble.TryAdvance(JustBeforeRenewal, out _);
        _ = _rumble.TryAdvance(1f, out _);

        bool asked = _rumble.TryAdvance(OneFrame, out _);

        await asked.Should().BeFalse();
    }

    [Test]
    public async Task StartShouldStartTheNewEffectFromItsBeginning()
    {
        _rumble.Start(in _fade);
        _ = _rumble.TryAdvance(HalfSecond, out _);

        _rumble.Start(in _oneSecond);
        _ = _rumble.TryAdvance(0f, out MotorCommand command);

        await command.Should().BeEqualTo(new MotorCommand(ushort.MaxValue, ushort.MinValue, 1000u));
    }

    [Test]
    public async Task StartShouldStartAgainAnEffectThatIsStillPlaying()
    {
        _rumble.Start(in _oneSecond);
        _ = _rumble.TryAdvance(0f, out _);
        _ = _rumble.TryAdvance(HalfSecond, out _);

        _rumble.Start(in _oneSecond);
        bool asked = _rumble.TryAdvance(0f, out MotorCommand command);

        await (asked, command).Should().BeEqualTo((true, new MotorCommand(ushort.MaxValue, ushort.MinValue, 1000u)));
    }

    [Test]
    public async Task SendAgainShouldMakeTheNextAdvanceAskForTheMotorsAgain()
    {
        _rumble.Start(in _oneSecond);
        _ = _rumble.TryAdvance(0f, out _);

        _rumble.SendAgain();
        bool asked = _rumble.TryAdvance(OneFrame, out _);

        await asked.Should().BeTrue();
    }

    [Test]
    public async Task StopShouldLeaveNothingToAskFor()
    {
        _rumble.Start(in _oneSecond);
        _rumble.Stop();

        bool asked = _rumble.TryAdvance(OneFrame, out _);

        await asked.Should().BeFalse();
    }
}
