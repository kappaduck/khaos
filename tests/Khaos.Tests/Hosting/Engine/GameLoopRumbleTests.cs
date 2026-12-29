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
    private static readonly TimeSpan _oneSecond = TimeSpan.FromSeconds(1);
    private static readonly RumbleEffect _twoPulses = RumbleEffect.Pulse(1f, TimeSpan.FromSeconds(0.25), 2);

    private readonly SteppedClock _clock = new();
    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly GamepadSeats _gamepads = new();

    public void Dispose() => GameMetadata.Clear();

    [Test]
    public async Task RumbleShouldStartAnEffectRightAway()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        _gamepads[0].Rumble(in _fade);

        await (plugged.StrongMotor, plugged.WeakMotor).Should().BeEqualTo((Full, Full));
    }

    [Test]
    public async Task RumbleShouldReplaceTheEffectThatPlays()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _fade);

        _gamepads[0].Rumble(0f, 1f, _oneSecond);

        await (plugged.StrongMotor, plugged.WeakMotor).Should().BeEqualTo((Silent, Full));
    }

    [Test]
    public async Task RumbleShouldDoNothingWithAnEffectOnAnEmptySeat()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);

        await Assert.That(() => _gamepads[0].Rumble(in _fade))
                    .ThrowsNothing();
    }

    [Test]
    public async Task IterateShouldFollowTheEffectAsTimePasses()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _fade);

        _clock.Advance(QuarterSecond);
        _ = loop.Iterate();

        await plugged.StrongMotor.Should().BeEqualTo(ThreeQuarters);
    }

    [Test]
    public async Task IterateShouldFollowTheEffectInRealTimeWhileTheClockIsFrozen()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _fade);
        _game.Object.Clock.Freeze(_oneSecond);

        _clock.Advance(QuarterSecond);
        _ = loop.Iterate();

        await plugged.StrongMotor.Should().BeEqualTo(ThreeQuarters);
    }

    [Test]
    public async Task IterateShouldRestTheMotorsBetweenTwoPulses()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _twoPulses);

        _clock.Advance(QuarterSecond);
        _ = loop.Iterate();

        await plugged.StrongMotor.Should().BeEqualTo(Silent);
    }

    [Test]
    public async Task IterateShouldDriveTheMotorsAgainAtTheNextPulse()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _twoPulses);
        _clock.Advance(QuarterSecond);
        _ = loop.Iterate();

        _clock.Advance(QuarterSecond);
        _ = loop.Iterate();

        await plugged.StrongMotor.Should().BeEqualTo(Full);
    }

    [Test]
    public async Task IterateShouldStopTheMotorsAtTheEndOfTheEffect()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _halfSecond);
        _clock.Advance(QuarterSecond);
        _ = loop.Iterate();

        _clock.Advance(QuarterSecond);
        _ = loop.Iterate();

        await (plugged.StrongMotor, plugged.WeakMotor).Should().BeEqualTo((Silent, Silent));
    }

    [Test]
    public async Task IterateShouldLeaveTheMotorsAloneWhileTheStrengthsStay()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _halfSecond);

        _clock.Advance(QuarterSecond);
        _ = loop.Iterate();

        await plugged.RumbleCalls.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldLeaveTheMotorsAloneOnceTheEffectWasStopped()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _twoPulses);
        _gamepads[0].StopRumble();

        _clock.Advance(QuarterSecond);
        _ = loop.Iterate();
        _clock.Advance(QuarterSecond);
        _ = loop.Iterate();

        await plugged.StrongMotor.Should().BeEqualTo(Silent);
    }

    [Test]
    public async Task DispatchShouldStopTheMotorsWhenTheWindowIsMinimized()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _halfSecond);
        Event minimized = new(new WindowMinimized());

        loop.Dispatch(in minimized);

        await (plugged.StrongMotor, plugged.WeakMotor).Should().BeEqualTo((Silent, Silent));
    }

    [Test]
    public async Task DispatchShouldStopTheTriggersWhenTheWindowIsMinimized()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].RumbleTriggers(1f, 1f, _oneSecond);
        Event minimized = new(new WindowMinimized());

        loop.Dispatch(in minimized);

        await (plugged.LeftTriggerMotor, plugged.RightTriggerMotor).Should().BeEqualTo((Silent, Silent));
    }

    [Test]
    public async Task IterateShouldDriveTheMotorsAgainOnceTheWindowIsRestored()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _halfSecond);
        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());
        loop.Dispatch(in minimized);

        loop.Dispatch(in restored);
        _ = loop.Iterate();

        await (plugged.StrongMotor, plugged.WeakMotor).Should().BeEqualTo((Full, Full));
    }

    [Test]
    public async Task IterateShouldGoOnWithTheEffectFromWhereItWasOnceTheWindowIsRestored()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _fade);
        _clock.Advance(QuarterSecond);
        _ = loop.Iterate();
        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());
        loop.Dispatch(in minimized);
        _clock.Advance(4 * QuarterSecond);

        loop.Dispatch(in restored);
        _ = loop.Iterate();

        await plugged.StrongMotor.Should().BeEqualTo(ThreeQuarters);
    }

    [Test]
    public async Task IterateShouldLeaveTheTriggersStoppedOnceTheWindowIsRestored()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].RumbleTriggers(1f, 1f, _oneSecond);
        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());
        loop.Dispatch(in minimized);

        loop.Dispatch(in restored);
        _ = loop.Iterate();

        await (plugged.LeftTriggerMotor, plugged.RightTriggerMotor).Should().BeEqualTo((Silent, Silent));
    }

    [Test]
    public async Task ReceiveShouldDropTheEffectOfAGamepadThatLeft()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad first = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _twoPulses);
        first.Detach();
        VirtualGamepad.DeliverEventsTo(loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(loop);

        _clock.Advance(QuarterSecond);
        _ = loop.Iterate();
        _clock.Advance(QuarterSecond);
        _ = loop.Iterate();

        await second.RumbleCalls.Should().BeZero();
    }

    [Test]
    public async Task DisposeShouldStopTheMotors()
    {
        RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _halfSecond);

        loop.Dispose();

        await (plugged.StrongMotor, plugged.WeakMotor).Should().BeEqualTo((Silent, Silent));
    }

    [Test]
    public async Task DisposeShouldStopTheTriggers()
    {
        RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].RumbleTriggers(1f, 1f, _oneSecond);

        loop.Dispose();

        await (plugged.LeftTriggerMotor, plugged.RightTriggerMotor).Should().BeEqualTo((Silent, Silent));
    }

    [Test]
    public async Task DispatchShouldStopTheMotorsWhenTheWindowIsHidden()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, _clock);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        _gamepads[0].Rumble(in _halfSecond);
        Event hidden = new(new WindowHidden());

        loop.Dispatch(in hidden);

        await (plugged.StrongMotor, plugged.WeakMotor).Should().BeEqualTo((Silent, Silent));
    }
}
