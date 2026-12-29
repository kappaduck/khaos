// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Hosting.Engine;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class FramePacingTests : IDisposable
{
    private readonly GraphicsOptions _graphics = new() { MaxFrameRate = 30 };
    private readonly LoopOptions _loop = new();
    private readonly LoopOptions _noPause = new() { PauseWhenMinimized = false };
    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata());

    public void Dispose()
    {
        SDLEnvironment.Unset(NativeNames.MainCallbackRate);
        _session.Dispose();
    }

    [Test]
    public async Task LimitShouldNotLimitTheFrameRateByDefault()
    {
        FramePacing pacing = new(new GraphicsOptions(), _loop, NullLogger.Instance);

        pacing.Limit();

        await SDLHints.Get(NativeNames.MainCallbackRate).Should().BeEqualTo("0");
    }

    [Test]
    public async Task LimitShouldLetAnEnvironmentVariableWinOverMaxFrameRate()
    {
        SDLEnvironment.Set(NativeNames.MainCallbackRate, "45");
        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);

        pacing.Limit();

        await SDLHints.Get(NativeNames.MainCallbackRate).Should().BeEqualTo("45");
    }

    [Test]
    public async Task PausedShouldBeFalseAtFirst()
    {
        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);

        await pacing.Paused.Should().BeFalse();
    }

    [Test]
    public async Task PauseShouldSetPaused()
    {
        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);

        _ = pacing.Pause(PauseCause.Minimized);

        await pacing.Paused.Should().BeTrue();
    }

    [Test]
    public async Task PauseShouldReturnTrueWhenItPauses()
    {
        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);

        bool paused = pacing.Pause(PauseCause.Minimized);

        await paused.Should().BeTrue();
    }

    [Test]
    public async Task PauseShouldWaitForEvents()
    {
        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);
        pacing.Limit();

        _ = pacing.Pause(PauseCause.Minimized);

        string? hint = SDLHints.Get(NativeNames.MainCallbackRate);
        await hint.Should().BeEqualTo(NativeNames.WaitForEvents);
    }

    [Test]
    public async Task PauseShouldWaitForEventsEvenWhenAnEnvironmentVariableSetsTheRate()
    {
        SDLEnvironment.Set(NativeNames.MainCallbackRate, "45");
        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);

        pacing.Limit();

        _ = pacing.Pause(PauseCause.Minimized);

        string? hint = SDLHints.Get(NativeNames.MainCallbackRate);
        await hint.Should().BeEqualTo(NativeNames.WaitForEvents);
    }

    [Test]
    public async Task PauseShouldNotSetPausedWhenThePauseIsOff()
    {
        FramePacing pacing = new(_graphics, _noPause, NullLogger.Instance);

        _ = pacing.Pause(PauseCause.Minimized);

        await pacing.Paused.Should().BeFalse();
    }

    [Test]
    public async Task PauseShouldReturnFalseWhenThePauseIsOff()
    {
        FramePacing pacing = new(_graphics, _noPause, NullLogger.Instance);

        bool paused = pacing.Pause(PauseCause.Minimized);

        await paused.Should().BeFalse();
    }

    [Test]
    public async Task PauseShouldKeepTheFrameRateWhenThePauseIsOff()
    {
        FramePacing pacing = new(_graphics, _noPause, NullLogger.Instance);
        pacing.Limit();

        _ = pacing.Pause(PauseCause.Minimized);

        string? hint = SDLHints.Get(NativeNames.MainCallbackRate);
        await hint.Should().BeEqualTo("30");
    }

    [Test]
    public async Task ResumeShouldClearPaused()
    {
        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);
        _ = pacing.Pause(PauseCause.Minimized);

        _ = pacing.Resume(PauseCause.Minimized);

        await pacing.Paused.Should().BeFalse();
    }

    [Test]
    public async Task ResumeShouldReturnFalseWhenNotPaused()
    {
        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);

        bool resumed = pacing.Resume(PauseCause.Minimized);

        await resumed.Should().BeFalse();
    }

    [Test]
    public async Task ResumeShouldBringBackTheFrameRate()
    {
        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);
        pacing.Limit();

        _ = pacing.Pause(PauseCause.Minimized);
        _ = pacing.Resume(PauseCause.Minimized);

        string? hint = SDLHints.Get(NativeNames.MainCallbackRate);
        await hint.Should().BeEqualTo("30");
    }

    [Test]
    public async Task ResumeShouldBringBackTheEnvironmentRate()
    {
        SDLEnvironment.Set(NativeNames.MainCallbackRate, "45");

        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);
        pacing.Limit();

        _ = pacing.Pause(PauseCause.Minimized);
        _ = pacing.Resume(PauseCause.Minimized);

        string? hint = SDLHints.Get(NativeNames.MainCallbackRate);
        await hint.Should().BeEqualTo("45");
    }

    [Test]
    public async Task PauseShouldReturnFalseWhenAlreadyPaused()
    {
        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);

        _ = pacing.Pause(PauseCause.Minimized);
        bool paused = pacing.Pause(PauseCause.Hidden);

        await paused.Should().BeFalse();
    }

    [Test]
    public async Task ResumeShouldKeepPausedWhileTheWindowIsStillHidden()
    {
        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);

        _ = pacing.Pause(PauseCause.Minimized);
        _ = pacing.Pause(PauseCause.Hidden);

        _ = pacing.Resume(PauseCause.Minimized);

        await pacing.Paused.Should().BeTrue();
    }

    [Test]
    public async Task ResumeShouldReturnTrueOnceTheLastCauseIsGone()
    {
        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);

        _ = pacing.Pause(PauseCause.Minimized);
        _ = pacing.Pause(PauseCause.Hidden);
        _ = pacing.Resume(PauseCause.Minimized);

        bool resumed = pacing.Resume(PauseCause.Hidden);

        await resumed.Should().BeTrue();
    }

    [Test]
    public async Task ResumeShouldReturnFalseForACauseThatDidNotPause()
    {
        FramePacing pacing = new(_graphics, _loop, NullLogger.Instance);
        _ = pacing.Pause(PauseCause.Minimized);

        bool resumed = pacing.Resume(PauseCause.Hidden);

        await resumed.Should().BeFalse();
    }
}
