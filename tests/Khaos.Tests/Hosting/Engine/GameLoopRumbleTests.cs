// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameLoopRumbleTests : IDisposable
{
    private const long QuarterSecond = SteppedClock.Frequency / 4;
    private const ushort Full = ushort.MaxValue;
    private const ushort Silent = ushort.MinValue;
    private const ushort ThreeQuarters = 49151;

    private static readonly RumbleEffect _fade = RumbleEffect.Fade(1f, 0f, TimeSpan.FromSeconds(1));
    private static readonly RumbleEffect _halfSecond = RumbleEffect.Constant(1f, 1f, TimeSpan.FromSeconds(0.5));
    private static readonly Event _hidden = new(new WindowHidden());
    private static readonly Event _minimized = new(new WindowMinimized());
    private static readonly TimeSpan _oneSecond = TimeSpan.FromSeconds(1);
    private static readonly Event _restored = new(new WindowRestored());
    private static readonly RumbleEffect _twoPulses = RumbleEffect.Pulse(1f, TimeSpan.FromSeconds(0.25), 2);

    private readonly SteppedClock _clock = new();
    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly GamepadSeats _gamepads = new();

    private readonly RunningLoop _loop;
    private readonly VirtualGamepad _plugged;

    public GameLoopRumbleTests()
    {
        _loop = TestEngine.Start(_game, _gamepads, _clock);
        _plugged = VirtualGamepad.AttachTo(_loop);
    }

    public void Dispose()
    {
        _plugged.Dispose();
        _loop.Dispose();
        GameMetadata.Clear();
    }

    [Test]
    public async Task RumbleShouldStartAnEffectRightAway()
    {
        _gamepads[0].Rumble(_fade);

        await (_plugged.StrongMotor, _plugged.WeakMotor).Should().BeEqualTo((Full, Full));
    }

    [Test]
    public async Task RumbleShouldReplaceTheEffectThatPlays()
    {
        _gamepads[0].Rumble(_fade);

        _gamepads[0].Rumble(0f, 1f, _oneSecond);

        await (_plugged.StrongMotor, _plugged.WeakMotor).Should().BeEqualTo((Silent, Full));
    }

    [Test]
    public async Task RumbleShouldDoNothingWithAnEffectOnAnEmptySeat()
    {
        await Assert.That(() => _gamepads[1].Rumble(_fade))
                    .ThrowsNothing();
    }

    [Test]
    public async Task IterateShouldFollowTheEffectAsTimePasses()
    {
        _gamepads[0].Rumble(_fade);

        _clock.Advance(QuarterSecond);
        _ = _loop.Iterate();

        await _plugged.StrongMotor.Should().BeEqualTo(ThreeQuarters);
    }

    [Test]
    public async Task IterateShouldFollowTheEffectInRealTimeWhileTheClockIsFrozen()
    {
        _gamepads[0].Rumble(_fade);
        _game.Object.Clock.Freeze(_oneSecond);

        _clock.Advance(QuarterSecond);
        _ = _loop.Iterate();

        await _plugged.StrongMotor.Should().BeEqualTo(ThreeQuarters);
    }

    [Test]
    public async Task IterateShouldRestTheMotorsBetweenTwoPulses()
    {
        _gamepads[0].Rumble(_twoPulses);

        _clock.Advance(QuarterSecond);
        _ = _loop.Iterate();

        await _plugged.StrongMotor.Should().BeEqualTo(Silent);
    }

    [Test]
    public async Task IterateShouldDriveTheMotorsAgainAtTheNextPulse()
    {
        _gamepads[0].Rumble(_twoPulses);
        _clock.Advance(QuarterSecond);

        _ = _loop.Iterate();

        _clock.Advance(QuarterSecond);
        _ = _loop.Iterate();

        await _plugged.StrongMotor.Should().BeEqualTo(Full);
    }

    [Test]
    public async Task IterateShouldStopTheMotorsAtTheEndOfTheEffect()
    {
        _gamepads[0].Rumble(_halfSecond);
        _clock.Advance(QuarterSecond);

        _ = _loop.Iterate();

        _clock.Advance(QuarterSecond);
        _ = _loop.Iterate();

        await (_plugged.StrongMotor, _plugged.WeakMotor).Should().BeEqualTo((Silent, Silent));
    }

    [Test]
    public async Task IterateShouldLeaveTheMotorsAloneWhileTheStrengthsStay()
    {
        _gamepads[0].Rumble(_halfSecond);

        _clock.Advance(QuarterSecond);
        _ = _loop.Iterate();

        await _plugged.RumbleCalls.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldLeaveTheMotorsAloneOnceTheEffectWasStopped()
    {
        _gamepads[0].Rumble(_twoPulses);
        _gamepads[0].StopRumble();

        _clock.Advance(QuarterSecond);
        _ = _loop.Iterate();

        _clock.Advance(QuarterSecond);
        _ = _loop.Iterate();

        await _plugged.StrongMotor.Should().BeEqualTo(Silent);
    }

    [Test]
    public async Task DispatchShouldStopTheMotorsWhenTheWindowIsMinimized()
    {
        _gamepads[0].Rumble(_halfSecond);

        _loop.Dispatch(in _minimized);

        await (_plugged.StrongMotor, _plugged.WeakMotor).Should().BeEqualTo((Silent, Silent));
    }

    [Test]
    public async Task DispatchShouldStopTheTriggersWhenTheWindowIsMinimized()
    {
        _gamepads[0].RumbleTriggers(1f, 1f, _oneSecond);

        _loop.Dispatch(in _minimized);

        await (_plugged.LeftTriggerMotor, _plugged.RightTriggerMotor).Should().BeEqualTo((Silent, Silent));
    }

    [Test]
    public async Task IterateShouldDriveTheMotorsAgainOnceTheWindowIsRestored()
    {
        _gamepads[0].Rumble(_halfSecond);
        _loop.Dispatch(in _minimized);

        _loop.Dispatch(in _restored);
        _ = _loop.Iterate();

        await (_plugged.StrongMotor, _plugged.WeakMotor).Should().BeEqualTo((Full, Full));
    }

    [Test]
    public async Task IterateShouldGoOnWithTheEffectFromWhereItWasOnceTheWindowIsRestored()
    {
        _gamepads[0].Rumble(_fade);
        _clock.Advance(QuarterSecond);

        _ = _loop.Iterate();

        _loop.Dispatch(in _minimized);
        _clock.Advance(4 * QuarterSecond);

        _loop.Dispatch(in _restored);
        _ = _loop.Iterate();

        await _plugged.StrongMotor.Should().BeEqualTo(ThreeQuarters);
    }

    [Test]
    public async Task IterateShouldLeaveTheTriggersStoppedOnceTheWindowIsRestored()
    {
        _gamepads[0].RumbleTriggers(1f, 1f, _oneSecond);
        _loop.Dispatch(in _minimized);

        _loop.Dispatch(in _restored);
        _ = _loop.Iterate();

        await (_plugged.LeftTriggerMotor, _plugged.RightTriggerMotor).Should().BeEqualTo((Silent, Silent));
    }

    [Test]
    public async Task ReceiveShouldDropTheEffectOfAGamepadThatLeft()
    {
        _gamepads[0].Rumble(_twoPulses);
        _plugged.Detach();

        VirtualGamepad.DeliverEventsTo(_loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(_loop);

        _clock.Advance(QuarterSecond);
        _ = _loop.Iterate();

        _clock.Advance(QuarterSecond);
        _ = _loop.Iterate();

        await second.RumbleCalls.Should().BeZero();
    }

    [Test]
    public async Task DisposeShouldStopTheMotors()
    {
        _gamepads[0].Rumble(_halfSecond);

        _loop.Dispose();

        await (_plugged.StrongMotor, _plugged.WeakMotor).Should().BeEqualTo((Silent, Silent));
    }

    [Test]
    public async Task DisposeShouldStopTheTriggers()
    {
        _gamepads[0].RumbleTriggers(1f, 1f, _oneSecond);

        _loop.Dispose();

        await (_plugged.LeftTriggerMotor, _plugged.RightTriggerMotor).Should().BeEqualTo((Silent, Silent));
    }

    [Test]
    public async Task DispatchShouldStopTheMotorsWhenTheWindowIsHidden()
    {
        _gamepads[0].Rumble(_halfSecond);

        _loop.Dispatch(in _hidden);

        await (_plugged.StrongMotor, _plugged.WeakMotor).Should().BeEqualTo((Silent, Silent));
    }
}
