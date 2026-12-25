// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class LoopClockTests
{
    private const long OneSecond = SteppedClock.Frequency;
    private const long OneStep = SteppedClock.TicksPerStepAt60Hz;

    private readonly LoopClock _clock = new(new LoopOptions(), SteppedClock.Frequency);

    [Test]
    public async Task AdvanceShouldRunNoStepBeforeAStepOfTime()
    {
        int steps = _clock.Advance(OneStep - 1);

        await steps.Should().BeZero();
    }

    [Test]
    public async Task AdvanceShouldRunOneStepAfterAStepOfTime()
    {
        int steps = _clock.Advance(OneStep);

        await steps.Should().BeEqualTo(1);
    }

    [Test]
    public async Task AdvanceShouldKeepTheTimeLeftForTheNextFrame()
    {
        _ = _clock.Advance(OneStep / 2);

        int steps = _clock.Advance(OneStep);

        await steps.Should().BeEqualTo(1);
    }

    [Test]
    public async Task AdvanceShouldRunSixtyStepsPerSecondOnA144HzScreen()
    {
        int steps = Enumerable.Range(1, 144).Sum(frame => _clock.Advance(frame * SteppedClock.TicksPerFrameAt144Hz));

        await steps.Should().BeEqualTo(60);
    }

    [Test]
    public async Task AdvanceShouldRunTwoStepsPerFrameOnA30HzScreen()
    {
        int[] steps = [.. Enumerable.Range(1, 30).Select(frame => _clock.Advance(frame * SteppedClock.TicksPerFrameAt30Hz))];

        await steps.Should().All(static step => step == 2);
    }

    [Test]
    public async Task AdvanceShouldCapALongFrameAtAQuarterOfASecond()
    {
        int steps = _clock.Advance(2 * OneSecond);

        await steps.Should().BeEqualTo(15);
    }

    [Test]
    public async Task AdvanceShouldFollowTheMaxFrameTime()
    {
        LoopClock clock = new(new LoopOptions { MaxFrameTime = TimeSpan.FromSeconds(0.5) }, SteppedClock.Frequency);

        int steps = clock.Advance(2 * OneSecond);

        await steps.Should().BeEqualTo(30);
    }

    [Test]
    public async Task AdvanceShouldFollowTheFixedRate()
    {
        LoopClock clock = new(new LoopOptions { FixedRate = 120 }, SteppedClock.Frequency);

        int steps = clock.Advance(OneStep);

        await steps.Should().BeEqualTo(2);
    }

    [Test]
    public async Task AdvanceShouldIgnoreTimeGoingBackwards()
    {
        _ = _clock.Advance(OneStep / 2);

        int steps = _clock.Advance(0);

        await steps.Should().BeZero();
    }

    [Test]
    public async Task AdvanceShouldNotDriftOverAnHour()
    {
        const int frames = 3_600 * 144;

        int steps = Enumerable.Range(1, frames).Sum(frame => _clock.Advance(frame * SteppedClock.TicksPerFrameAt144Hz));

        await steps.Should().BeEqualTo(3_600 * 60);
    }

    [Test]
    public async Task StartShouldMeasureTheFirstFrameFromNow()
    {
        _clock.Start(OneSecond);

        int steps = _clock.Advance(OneSecond + OneStep);

        await steps.Should().BeEqualTo(1);
    }

    [Test]
    public async Task AlphaShouldBeZeroRightOnAStep()
    {
        _ = _clock.Advance(OneStep);

        await _clock.Alpha.Should().BeZero();
    }

    [Test]
    public async Task AlphaShouldBeHalfHalfwayToTheNextStep()
    {
        _ = _clock.Advance(OneStep + (OneStep / 2));

        await _clock.Alpha.Should().BeEqualTo(0.5f);
    }

    [Test]
    public async Task NextStepShouldGiveTheFixedDelta()
    {
        GameTime step = _clock.NextStep();

        await step.Delta.Should().BeEqualTo(1f / 60);
    }

    [Test]
    public async Task NextStepShouldCountTheSteps()
    {
        _ = _clock.NextStep();

        GameTime step = _clock.NextStep();

        await step.Tick.Should().BeEqualTo(2L);
    }

    [Test]
    public async Task NextStepShouldComputeTheTotalFromTheTick()
    {
        _ = _clock.NextStep();
        _ = _clock.NextStep();

        GameTime step = _clock.NextStep();

        await step.Total.Should().BeEqualTo(3.0 / 60);
    }

    [Test]
    public async Task FrameShouldGiveTheTimeSinceTheLastFrame()
    {
        _ = _clock.Advance(SteppedClock.TicksPerFrameAt144Hz);

        await _clock.Frame.Delta.Should().BeEqualTo(1f / 144);
    }

    [Test]
    public async Task FrameShouldCapTheDeltaOfALongFrame()
    {
        _ = _clock.Advance(2 * OneSecond);

        await _clock.Frame.Delta.Should().BeEqualTo(0.25f);
    }

    [Test]
    public async Task FrameShouldAddUpTheTotal()
    {
        _ = _clock.Advance(OneSecond / 4);
        _ = _clock.Advance(OneSecond / 2);

        await _clock.Frame.Total.Should().BeEqualTo(0.5);
    }

    [Test]
    public async Task FrameShouldCountTheFrames()
    {
        _ = _clock.Advance(OneStep);
        _ = _clock.Advance(2 * OneStep);

        await _clock.Frame.Tick.Should().BeEqualTo(2L);
    }

    [Test]
    public async Task StartShouldNotCountThePause()
    {
        _ = _clock.Advance(OneStep);
        _clock.Start(10 * OneSecond);

        int steps = _clock.Advance((10 * OneSecond) + OneStep);

        await steps.Should().BeEqualTo(1);
    }

    [Test]
    public async Task StartShouldKeepTheTimeLeftBeforeThePause()
    {
        _ = _clock.Advance(OneStep / 2);
        _clock.Start(10 * OneSecond);

        int steps = _clock.Advance((10 * OneSecond) + (OneStep / 2));

        await steps.Should().BeEqualTo(1);
    }

    [Test]
    public async Task StartShouldGiveUpdateTheTimeSinceTheRestart()
    {
        _ = _clock.Advance(OneStep);
        _clock.Start(10 * OneSecond);

        _ = _clock.Advance((10 * OneSecond) + SteppedClock.TicksPerFrameAt144Hz);

        await _clock.Frame.Delta.Should().BeEqualTo(1f / 144);
    }

    [Test]
    [Arguments(0f, 0)]
    [Arguments(0.1f, 60)]
    [Arguments(0.5f, 300)]
    [Arguments(4f, 2_400)]
    public async Task AdvanceShouldFollowTheSpeed(float speed, int expected)
    {
        const int tenSeconds = 10 * 144;
        _clock.Clock.Speed = speed;

        int steps = Enumerable.Range(1, tenSeconds).Sum(frame => _clock.Advance(frame * SteppedClock.TicksPerFrameAt144Hz));

        await steps.Should().BeEqualTo(expected);
    }

    [Test]
    public async Task AdvanceShouldCapALongFrameBeforeItFollowsTheSpeed()
    {
        _clock.Clock.Speed = 4f;

        int steps = _clock.Advance(2 * OneSecond);

        await steps.Should().BeEqualTo(60);
    }

    [Test]
    public async Task AdvanceShouldRunNoStepWhileTheClockIsFrozen()
    {
        _clock.Clock.Freeze(TimeSpan.FromSeconds(0.25));

        int steps = _clock.Advance(OneSecond / 4);

        await steps.Should().BeZero();
    }

    [Test]
    public async Task AdvanceShouldCountTheTimeAfterTheFreeze()
    {
        _clock.Clock.Freeze(TimeSpan.FromSeconds(0.125));

        int steps = _clock.Advance((OneSecond / 8) + OneStep);

        await steps.Should().BeEqualTo(1);
    }

    [Test]
    public async Task AdvanceShouldEndTheFreeze()
    {
        _clock.Clock.Freeze(TimeSpan.FromSeconds(0.125));

        _ = _clock.Advance(OneSecond / 8);

        await _clock.Clock.Frozen.Should().BeFalse();
    }

    [Test]
    [Arguments(0.25, 0.125)]
    [Arguments(0.125, 0.25)]
    public async Task AdvanceShouldKeepTheFreezeThatEndsLast(double first, double second)
    {
        _clock.Clock.Freeze(TimeSpan.FromSeconds(first));
        _clock.Clock.Freeze(TimeSpan.FromSeconds(second));

        int steps = _clock.Advance(OneSecond / 4);

        await steps.Should().BeZero();
    }

    [Test]
    public async Task AlphaShouldStandStillWhileTheClockIsFrozen()
    {
        _ = _clock.Advance(OneStep / 2);
        _clock.Clock.Freeze(TimeSpan.FromSeconds(0.25));

        _ = _clock.Advance(OneStep);

        await _clock.Alpha.Should().BeEqualTo(0.5f);
    }

    [Test]
    public async Task FrameShouldSlowDownWithTheClock()
    {
        _clock.Clock.Speed = 0.5f;

        _ = _clock.Advance(OneSecond / 4);

        await _clock.Frame.Should().BeEqualTo(new GameTime(0.125f, 0.125, 1, 0.25f, 0.25));
    }

    [Test]
    public async Task FrameShouldKeepTheRealTimeWhileTheClockIsFrozen()
    {
        _clock.Clock.Freeze(TimeSpan.FromSeconds(1));

        _ = _clock.Advance(OneSecond / 4);

        await _clock.Frame.Should().BeEqualTo(new GameTime(0f, 0.0, 1, 0.25f, 0.25));
    }

    [Test]
    public async Task NextStepShouldKeepItsLengthWhenTheClockIsSlow()
    {
        _clock.Clock.Speed = 0.5f;

        GameTime step = _clock.NextStep();

        await step.Should().BeEqualTo(new GameTime(1f / 60, 1.0 / 60, 1));
    }
}
