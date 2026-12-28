// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Hosting.Logging;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Tests.Fixtures.Ponds;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class KhaosEngineTests : IDisposable
{
    private const string Category = "KappaDuck.Khaos.Hosting";
    private const byte LeftButton = 1;

    private static readonly SDL_Event _spaceDown = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Space, 0));
    private static readonly SDL_Event _spaceUp = new(new SDL_KeyboardEvent(SDL_EventType.KeyUp, (int)Scancode.Space, 0));
    private static readonly SDL_Event _windowExposed = new(SDL_EventType.WindowExposed);
    private static readonly SDL_Event _windowOccluded = new(SDL_EventType.WindowOccluded);

    private readonly Mock<Game2D> _dig = Game2D.Mock("Dig", 320, 180);
    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly WindowOptions _largeWindow = new() { Width = 640, Height = 360 };
    private readonly GraphicsOptions _unscaled = new() { VSync = VSync.Disabled, Scaling = Scaling.Disabled };

    public void Dispose()
    {
        GameMetadata.Clear();
        SDLEnvironment.Unset(NativeNames.MainCallbackRate);
        VideoDriverSetup.RestoreRenderDriver();
    }

    [Test]
    public async Task StartShouldUseTheRenderDriver()
    {
        SDLEnvironment.Unset(NativeNames.RenderDriver);
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, RenderDriver = RenderDriver.Software };

        using KhaosEngine engine = TestEngine.Start(_game, graphics);

        await SDLRender.NameOf(_game.Object.Window).Should().BeEqualTo(NativeNames.SoftwareRenderer);
    }

    [Test]
    [OffscreenOnly]
    public async Task StartShouldWarnWhenTheRenderDriverIsMissing()
    {
        SDLEnvironment.Unset(NativeNames.RenderDriver);
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, RenderDriver = RenderDriver.Direct3D11 };
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Warning);

        using KhaosEngine _ = TestEngine.Start(_game, graphics, loggers);

        await logs.Entries.Count(static log => log.Category == Category && log.Level == LogLevel.Warning).Should().BeEqualTo(1);
    }

    [Test]
    [OffscreenOnly]
    public async Task StartShouldLogTheDriversByTheirNames()
    {
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, RenderDriver = RenderDriver.Software };
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Information);

        using KhaosEngine _ = TestEngine.Start(_game, graphics, loggers);

        RecordedLog started = logs.Entries.Single(static log => log.Category == Category && log.Level == LogLevel.Information);
        await started.Message.Should().Contain("started on Offscreen with Software (native ");
    }

    [Test]
    public async Task StartShouldLogTheVersionsOnce()
    {
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Information);

        using KhaosEngine _ = TestEngine.Start(_game, loggers);

        await logs.Entries.Count(static log => log.Category == Category).Should().BeEqualTo(1);
    }

    [Test]
    [OffscreenOnly]
    public async Task StartShouldAttachTheNativeLogBeforeTheNativeSession()
    {
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Debug);

        using KhaosEngine _ = TestEngine.Start(_game, loggers);

        bool logged = logs.Entries.Any(static log => log.Category.StartsWith(NativeLog.Category, StringComparison.Ordinal) && log.Message.Contains(NativeNames.OffscreenVideoDriver, StringComparison.Ordinal));
        await logged.Should().BeTrue();
    }

    [Test]
    public async Task StartShouldLimitTheFrameRate()
    {
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, MaxFrameRate = 30 };

        using KhaosEngine _ = TestEngine.Start(_game, graphics);

        await SDLHints.Get(NativeNames.MainCallbackRate).Should().BeEqualTo("30");
    }

    [Test]
    public void StartShouldCallInitializeOnce()
    {
        using KhaosEngine _ = TestEngine.Start(_game);

        _game.Initialize().WasCalled(Times.Once);
    }

    [Test]
    public void StartShouldNotDrawAFrame()
    {
        using KhaosEngine _ = TestEngine.Start(_game);

        _game.Draw(Any(), Any()).WasNeverCalled();
    }

    [Test]
    public async Task StartShouldThrowWhenAGameIsAlreadyRunning()
    {
        using KhaosEngine _ = TestEngine.Start(_game);

        await Assert.That(static () => TestEngine.Start(Game2D.Mock(30, 30)))
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task StartShouldRethrowTheExceptionThrownInInitialize()
    {
        InvalidOperationException thrown = new("The level file is missing.");
        _game.Initialize().Throws(thrown);

        InvalidOperationException rethrown = Assert.Throws<InvalidOperationException>(() => TestEngine.Start(_game));

        await rethrown.Should().BeSameReferenceAs(thrown);
    }

    [Test]
    public async Task StartShouldStopTheNativeSessionWhenInitializeThrows()
    {
        _game.Initialize().Throws(new InvalidOperationException("The level file is missing."));

        _ = Assert.Throws<InvalidOperationException>(() => TestEngine.Start(_game));

        await SDL3.WasInit(SDL_InitFlags.None).Should().BeEqualTo(SDL_InitFlags.None);
    }

    [Test]
    public void StartShouldLetAnotherGameStartWhenInitializeThrows()
    {
        _game.Initialize().Throws(new InvalidOperationException("The level file is missing."));

        _ = Assert.Throws<InvalidOperationException>(() => TestEngine.Start(_game));

        Mock<Game2D> next = Game2D.Mock("next", 1280, 720);

        using KhaosEngine engine = TestEngine.Start(next.Object);

        next.Initialize().WasCalled(Times.Once);
    }

    [Test]
    public async Task StartShouldStopTheNativeSessionWhenTheStartupLogThrows()
    {
        using ThrowingLogProvider broken = new(Category);
        using ILoggerFactory loggers = broken.Factory(LogLevel.Information);

        _ = Assert.Throws<AggregateException>(() => TestEngine.Start(_game, loggers));

        await NativeSession.Started.Should().BeFalse();
    }

    [Test]
    public async Task StartShouldGiveTheNativeLogBackWhenTheStartupLogThrows()
    {
        using ThrowingLogProvider broken = new(Category);
        using ILoggerFactory loggers = broken.Factory(LogLevel.Information);

        _ = Assert.Throws<AggregateException>(() => TestEngine.Start(_game, loggers));

        await SDLLog.OutputFunction().Should().BeEqualTo(SDLLog.DefaultOutputFunction());
    }

    [Test]
    public async Task StartShouldClearTheExitOfThePreviousRun()
    {
        _game.Object.Exit();

        using KhaosEngine engine = TestEngine.Start(_game);

        SDL_AppResult result = engine.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Continue);
    }

    [Test]
    public async Task StartShouldKeepTheExitAskedInInitialize()
    {
        _game.Initialize().Callback(_game.Object.Exit);

        using KhaosEngine engine = TestEngine.Start(_game);

        SDL_AppResult result = engine.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Success);
    }

    [Test]
    public void IterateShouldDrawOneFrame()
    {
        using KhaosEngine engine = TestEngine.Start(_game);

        _ = engine.Iterate();

        _game.Draw(Any(), Any()).WasCalled(Times.Once);
    }

    [Test]
    public async Task IterateShouldContinueWhileTheGameRuns()
    {
        using KhaosEngine engine = TestEngine.Start(_game);

        SDL_AppResult result = engine.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Continue);
    }

    [Test]
    public async Task IterateShouldSucceedOnceTheGameExits()
    {
        using KhaosEngine engine = TestEngine.Start(_game);

        _game.Object.Exit();
        SDL_AppResult result = engine.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Success);
    }

    [Test]
    public void IterateShouldNotDrawOnceTheGameExits()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        _game.Object.Exit();

        _ = engine.Iterate();

        _game.Draw(Any(), Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldNotRunAFixedStepBeforeAStepOfTime()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        clock.Advance(SteppedClock.TicksPerStepAt60Hz - 1);
        _ = engine.Iterate();

        _game.FixedUpdate(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldRunOneFixedStepPerStepOfTime()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.FixedUpdate(Any()).WasCalled(Times.Exactly(2));
    }

    [Test]
    public void IterateShouldUpdateOncePerFrame()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public async Task IterateShouldRunTheFixedStepsThenUpdateThenDraw()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        await Assert.That(() => Mock.VerifyInOrder(() =>
        {
            _game.FixedUpdate(Any()).WasCalled();
            _game.Update(Any()).WasCalled();
            _game.Draw(Any(), Any()).WasCalled();
        })).ThrowsNothing();
    }

    [Test]
    public void IterateShouldGiveTheStepToFixedUpdate()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.FixedUpdate(static time => time.Tick == 2).WasCalled(Times.Once);
    }

    [Test]
    public async Task IterateShouldGiveTheFrameTimeToUpdate()
    {
        SteppedClock clock = new();
        Arg<GameTime> time = Any<GameTime>();
        _game.Update(time);
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        clock.Advance(SteppedClock.TicksPerFrameAt144Hz);
        _ = engine.Iterate();

        await time.Latest.Delta.Should().BeEqualTo(1f / 144);
    }

    [Test]
    public async Task IterateShouldGiveTheAlphaToDraw()
    {
        SteppedClock clock = new();
        Arg<Frame> frame = Any<Frame>();
        _game.Draw(Any(), frame);
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        clock.Advance(SteppedClock.TicksPerStepAt60Hz + (SteppedClock.TicksPerStepAt60Hz / 2));
        _ = engine.Iterate();

        await frame.Latest.Alpha.Should().BeEqualTo(0.5f);
    }

    [Test]
    public async Task IterateShouldGiveTheTimeOfUpdateToDraw()
    {
        SteppedClock clock = new();
        Arg<GameTime> time = Any<GameTime>();
        Arg<Frame> frame = Any<Frame>();
        _game.Update(time);
        _game.Draw(Any(), frame);
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        clock.Advance(SteppedClock.TicksPerFrameAt144Hz);
        _ = engine.Iterate();

        await frame.Latest.Time.Should().BeEqualTo(time.Latest);
    }

    [Test]
    public void IterateShouldNotRunAStepWhileTheClockIsFrozen()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);
        _game.Object.Clock.Freeze(TimeSpan.FromSeconds(1));

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.FixedUpdate(Any()).WasNeverCalled();
    }

    [Test]
    public async Task IterateShouldGiveTheRealTimeToUpdateWhileTheClockIsFrozen()
    {
        SteppedClock clock = new();
        Arg<GameTime> time = Any<GameTime>();
        _game.Update(time);
        using KhaosEngine engine = TestEngine.Start(_game, clock);
        _game.Object.Clock.Freeze(TimeSpan.FromSeconds(1));

        clock.Advance(SteppedClock.TicksPerFrameAt144Hz);
        _ = engine.Iterate();

        await (time.Latest.Delta, time.Latest.Real.Delta).Should().BeEqualTo((0f, 1f / 144));
    }

    [Test]
    public void IterateShouldFollowTheFixedRate()
    {
        SteppedClock clock = new();
        LoopOptions loop = new() { FixedRate = 30 };
        using KhaosEngine engine = TestEngine.Start(_game, loop, clock);

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.FixedUpdate(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldNotUpdateOnceTheGameExits()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);
        _game.Object.Exit();

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void StartShouldStartTheClockAfterInitialize()
    {
        SteppedClock clock = new();
        _game.Initialize().Callback(() => clock.Advance(SteppedClock.Frequency));
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        _ = engine.Iterate();

        _game.FixedUpdate(Any()).WasNeverCalled();
    }

    [Test]
    public void DispatchShouldPassTheEventToOnEvent()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        Event e = new(new KeyPressed(Scancode.Space));

        engine.Dispatch(in e);

        _game.OnEvent(received => received is KeyPressed { Code: Scancode.Space }).WasCalled(Times.Once);
    }

    [Test]
    public async Task DispatchShouldExitTheGameOnQuitRequested()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        Event e = new(new QuitRequested());

        engine.Dispatch(in e);

        await _game.Object.ExitRequested.Should().BeTrue();
    }

    [Test]
    public async Task DispatchShouldCallOnEventBeforeExitingOnQuitRequested()
    {
        bool exitRequestedInOnEvent = true;
        _game.OnEvent(Any()).Callback(() => exitRequestedInOnEvent = _game.Object.ExitRequested);

        using KhaosEngine engine = TestEngine.Start(_game);
        Event e = new(new QuitRequested());

        engine.Dispatch(in e);

        await exitRequestedInOnEvent.Should().BeFalse();
    }

    [Test]
    public async Task DispatchShouldNotExitTheGameOnAnotherEvent()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        Event e = new(new KeyPressed(Scancode.Escape));

        engine.Dispatch(in e);

        await _game.Object.ExitRequested.Should().BeFalse();
    }

    [Test]
    public void DispatchShouldAskTheGameOnQuitRequested()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        Event e = new(new QuitRequested());

        engine.Dispatch(in e);

        _game.OnQuitRequested().WasCalled(Times.Once);
    }

    [Test]
    public async Task DispatchShouldKeepTheGameRunningWhenItRefusesToQuit()
    {
        _game.OnQuitRequested().Callback(static () => { });

        using KhaosEngine engine = TestEngine.Start(_game);
        Event e = new(new QuitRequested());

        engine.Dispatch(in e);

        await _game.Object.ExitRequested.Should().BeFalse();
    }

    [Test]
    public async Task DispatchShouldCallOnEventBeforeOnQuitRequested()
    {
        bool onEventCalled = false;
        bool onEventCalledFirst = false;
        _game.OnEvent(Any()).Callback(() => onEventCalled = true);
        _game.OnQuitRequested().Callback(() => onEventCalledFirst = onEventCalled);

        using KhaosEngine engine = TestEngine.Start(_game);
        Event e = new(new QuitRequested());

        engine.Dispatch(in e);

        await onEventCalledFirst.Should().BeTrue();
    }

    [Test]
    public void IterateShouldNotUpdateWhileTheWindowIsMinimized()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);
        Event minimized = new(new WindowMinimized());

        engine.Dispatch(in minimized);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldNotDrawWhileTheWindowIsMinimized()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        Event minimized = new(new WindowMinimized());

        engine.Dispatch(in minimized);
        _ = engine.Iterate();

        _game.Draw(Any(), Any()).WasNeverCalled();
    }

    [Test]
    public async Task IterateShouldContinueWhileTheWindowIsMinimized()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        Event minimized = new(new WindowMinimized());

        engine.Dispatch(in minimized);
        SDL_AppResult result = engine.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Continue);
    }

    [Test]
    public async Task IterateShouldSucceedWhenTheGameExitsWhileMinimized()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        Event minimized = new(new WindowMinimized());

        engine.Dispatch(in minimized);
        _game.Object.Exit();
        SDL_AppResult result = engine.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Success);
    }

    [Test]
    public void IterateShouldUpdateOnceTheWindowIsRestored()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());

        engine.Dispatch(in minimized);
        engine.Dispatch(in restored);
        _ = engine.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public async Task IterateShouldForgetAPressMadeBeforeTheWindowWasMinimized()
    {
        using KhaosEngine engine = TestEngine.Start(_game);

        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());

        bool pressed = true;
        _game.Update(Any()).Callback(() => pressed = _game.Object.Keyboard.WasPressed(Scancode.Space));

        engine.Receive(in _spaceDown);
        engine.Dispatch(in minimized);
        engine.Dispatch(in restored);

        _ = engine.Iterate();

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task IterateShouldKeepAReleaseMadeBeforeTheWindowWasMinimized()
    {
        using KhaosEngine engine = TestEngine.Start(_game);

        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());

        bool released = false;
        _game.Update(Any()).Callback(() => released = _game.Object.Keyboard.WasReleased(Scancode.Space));

        engine.Receive(in _spaceDown);
        engine.Receive(in _spaceUp);
        engine.Dispatch(in minimized);
        engine.Dispatch(in restored);

        _ = engine.Iterate();

        await released.Should().BeTrue();
    }

    [Test]
    public void IterateShouldNotCatchUpTheTimeSpentMinimized()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);
        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());

        engine.Dispatch(in minimized);
        clock.Advance(10 * SteppedClock.Frequency);
        engine.Dispatch(in restored);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.FixedUpdate(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void IterateShouldUpdateWhileMinimizedWhenThePauseIsOff()
    {
        SteppedClock clock = new();
        LoopOptions loop = new() { PauseWhenMinimized = false };
        using KhaosEngine engine = TestEngine.Start(_game, loop, clock);
        Event minimized = new(new WindowMinimized());

        engine.Dispatch(in minimized);
        _ = engine.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void DispatchShouldPassWindowMinimizedToOnEvent()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        Event minimized = new(new WindowMinimized());

        engine.Dispatch(in minimized);

        _game.OnEvent(static received => received is WindowMinimized).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldDispatchAnEventThatHasACase()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        SDL_Event native = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Escape, 0));

        engine.Receive(in native);

        _game.OnEvent(received => received is KeyPressed { Code: Scancode.Escape }).WasCalled(Times.Once);
    }

    [Test]
    public async Task StartShouldDrawInTheUnitsOfTheWindowWhenTheScalingIsDisabled()
    {
        using KhaosEngine engine = TestEngine.Start(_game, _unscaled);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(_game.Object.Window.PixelDensity));
    }

    [Test]
    public async Task ReceiveShouldFollowThePixelDensityWhenTheWindowIsResized()
    {
        using KhaosEngine engine = TestEngine.Start(_game, _unscaled);
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(new SDL_WindowEvent(SDL_EventType.WindowResized, 1280, 720));

        engine.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(_game.Object.Window.PixelDensity));
    }

    [Test]
    public async Task ReceiveShouldFollowThePixelDensityWhenThePixelSizeChanges()
    {
        using KhaosEngine engine = TestEngine.Start(_game, _unscaled);
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(SDL_EventType.WindowPixelSizeChanged);

        engine.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(_game.Object.Window.PixelDensity));
    }

    [Test]
    public async Task ReceiveShouldFollowThePixelDensityWhenTheDisplayScaleChanges()
    {
        using KhaosEngine engine = TestEngine.Start(_game, _unscaled);
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(SDL_EventType.WindowDisplayScaleChanged);

        engine.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(_game.Object.Window.PixelDensity));
    }

    [Test]
    public async Task ReceiveShouldKeepTheScaleForAnEventThatDoesNotChangeIt()
    {
        using KhaosEngine engine = TestEngine.Start(_game, _unscaled);
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Escape, 0));

        engine.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(3f));
    }

    [Test]
    public async Task StartShouldDrawInTheSizeOfTheGame()
    {
        using KhaosEngine engine = TestEngine.Start(_dig, _largeWindow);

        await SDLRender.ReadGameSize(_dig.Object.Window).Should().BeEqualTo(new SizeI(320, 180));
    }

    [Test]
    public async Task StartShouldKeepTheProportionsOfTheGameByDefault()
    {
        using KhaosEngine engine = TestEngine.Start(_game);

        await SDLRender.ReadPresentation(_game.Object.Window).Should().BeEqualTo(SDL_RendererLogicalPresentation.Letterbox);
    }

    [Test]
    public async Task StartShouldUseTheScalingOfTheOptions()
    {
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, Scaling = Scaling.IntegerScale };

        using KhaosEngine engine = TestEngine.Start(_game, graphics);

        await SDLRender.ReadPresentation(_game.Object.Window).Should().BeEqualTo(SDL_RendererLogicalPresentation.IntegerScale);
    }

    [Test]
    public async Task StartShouldLeaveThePixelDensityToTheScaling()
    {
        using KhaosEngine engine = TestEngine.Start(_game);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(Vector2.One);
    }

    [Test]
    public async Task ReceiveShouldLeaveThePixelDensityToTheScalingWhenTheWindowIsResized()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(new SDL_WindowEvent(SDL_EventType.WindowResized, 1280, 720));

        engine.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(Vector2.One);
    }

    [Test]
    [OffscreenOnly]
    public async Task IterateShouldFillTheGameWithTheBackgroundBeforeItDraws()
    {
        PaintingGame game = new();
        GraphicsOptions graphics = new() { VSync = VSync.Disabled };

        using KhaosEngine engine = TestEngine.Start(game, graphics: graphics);

        engine.Iterate();

        await game.Corner.Should().BeEqualTo(Color.Teal);
    }

    [Test]
    [OffscreenOnly]
    public async Task IterateShouldPaintTheBarsWithTheLetterboxColor()
    {
        PaintingGame game = new();
        WindowOptions window = new() { Width = 640, Height = 480 };
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, LetterboxColor = Color.MidnightBlue };
        using KhaosEngine engine = TestEngine.Start(game, window, graphics);

        engine.Iterate();

        await game.Corner.Should().BeEqualTo(Color.MidnightBlue);
    }

    [Test]
    public void ReceiveShouldGiveAMouseMotionToTheGame()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_game.Object.Window), 320f, 180f));

        engine.Receive(in native);

        _game.OnEvent(static received => received is MouseMoved).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldGiveThePixelDensityOfTheWindow()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        SDL_Event native = new(SDL_EventType.WindowDisplayScaleChanged);
        WindowPixelDensityChanged expected = new(_game.Object.Window.PixelDensity);

        engine.Receive(in native);

        _game.OnEvent(received => received is WindowPixelDensityChanged changed && changed == expected).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldGiveARemovedScreenToTheGame()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        Display screen = Display.Primary;
        SDL_Event native = new(new SDL_DisplayEvent(SDL_EventType.DisplayRemoved, screen.Id));

        engine.Receive(in native);

        _game.OnEvent(received => received is DisplayRemoved { Display: var removed } && removed == screen).WasCalled(Times.Once);
    }

    [Test]
    public async Task ReceiveShouldApplyTheLimitsOfTheWindowAgainWhenTheScaleChanges()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        _game.Object.Window.MaximumSize = new SizeI(1920, 1080);
        SizeI limit = SDLVideo.MaximumSizeOf(_game.Object.Window);
        SDL_Event native = new(SDL_EventType.WindowDisplayScaleChanged);

        SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowMaximumSize(_game.Object.Window.Handle, 0, 0)));
        engine.Receive(in native);

        await SDLVideo.MaximumSizeOf(_game.Object.Window).Should().BeEqualTo(limit);
    }

    [Test]
    public async Task ReceiveShouldForgetTheNameOfARemovedScreen()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        Display screen = Display.Primary;
        _ = screen.Name;
        SDL_Event native = new(new SDL_DisplayEvent(SDL_EventType.DisplayRemoved, screen.Id));

        engine.Receive(in native);

        await Display.Forget(screen).Should().BeFalse();
    }

    [Test]
    public async Task DisposeShouldStopTheNativeSession()
    {
        KhaosEngine engine = TestEngine.Start(_game);

        engine.Dispose();

        await SDL3.WasInit(SDL_InitFlags.None).Should().BeEqualTo(SDL_InitFlags.None);
    }

    [Test]
    public async Task DisposeShouldGiveTheNativeLogBack()
    {
        KhaosEngine engine = TestEngine.Start(_game);

        engine.Dispose();

        await SDLLog.OutputFunction().Should().BeEqualTo(SDLLog.DefaultOutputFunction());
    }

    [Test]
    public void DisposeShouldLetAnotherGameStart()
    {
        KhaosEngine engine = TestEngine.Start(_game);
        engine.Dispose();

        Mock<Game2D> next = Game2D.Mock("next", 1280, 720);

        using KhaosEngine _ = TestEngine.Start(next);

        next.Initialize().WasCalled(Times.Once);
    }

    [Test]
    public async Task DisposeShouldNotStopTheEngineStartedAfterIt()
    {
        KhaosEngine first = TestEngine.Start(Game2D.Mock("first", 10, 10));
        first.Dispose();

        using KhaosEngine _ = TestEngine.Start(_game);

        first.Dispose();

        await NativeSession.Started.Should().BeTrue();
    }

    [Test]
    public async Task StartShouldGiveTheNameOfTheGameToTheSystem()
    {
        AppContext.SetData(GameMetadata.Name, "Rubber Duck! Deluxe");

        using KhaosEngine _ = TestEngine.Start(_game);

        string? name = SDLAppMetadata.Get(SDLAppMetadata.Name);

        await name.Should().BeEqualTo("Rubber Duck! Deluxe");
    }

    [Test]
    public async Task WindowShouldHaveTheTitleOfTheOptions()
    {
        WindowOptions options = new() { Title = "Rubber Duck!" };

        using KhaosEngine engine = TestEngine.Start(_game, options);

        await _game.Object.Window.Title.Should().BeEqualTo("Rubber Duck!");
    }

    [Test]
    public async Task WindowShouldKeepTheTitleOfTheOptionsOverTheNameOfTheGame()
    {
        AppContext.SetData(GameMetadata.Name, "Rubber Duck! Deluxe");
        WindowOptions options = new() { Title = "Rubber Duck! Not Deluxe" };

        using KhaosEngine engine = TestEngine.Start(_game, options);

        await _game.Object.Window.Title.Should().BeEqualTo("Rubber Duck! Not Deluxe");
    }

    [Test]
    public async Task WindowShouldHaveTheNameOfTheGameWhenTheOptionsHaveNoTitle()
    {
        AppContext.SetData(GameMetadata.Name, "Rubber Duck! Deluxe");

        using KhaosEngine engine = TestEngine.Start(_game, new WindowOptions());

        await _game.Object.Window.Title.Should().BeEqualTo("Rubber Duck! Deluxe");
    }

    [Test]
    public async Task WindowShouldHaveNoTitleWhenTheOptionsHaveNoTitleAndTheGameNoName()
    {
        using KhaosEngine engine = TestEngine.Start(_game, new WindowOptions());

        await _game.Object.Window.Title.Should().BeEmpty();
    }

    [Test]
    public async Task StartShouldGiveTheWindowToTheGame()
    {
        Window window = new();

        using KhaosEngine _ = TestEngine.Start(_game, window, null);

        await _game.Object.Window.Should().BeSameReferenceAs(window);
    }

    [Test]
    public async Task StartShouldGiveTheWindowToTheGameBeforeInitialize()
    {
        Window window = new();
        Window? seen = null;
        _game.Initialize().Callback(() => seen = _game.Object.Window);

        using KhaosEngine _ = TestEngine.Start(_game, window, null);

        await seen.Should().BeSameReferenceAs(window);
    }

    [Test]
    public void StartShouldLeaveTheServicesToItsCallerWhenInitializeThrows()
    {
        IDisposableMock services = IDisposable.Mock();
        _game.Initialize().Throws(new InvalidOperationException("The level file is missing."));

        _ = Assert.Throws<InvalidOperationException>(() => TestEngine.Start(_game, new Window(), services.Object));

        services.Dispose().WasNeverCalled();
    }

    [Test]
    public void DisposeShouldDisposeTheServices()
    {
        IDisposableMock services = IDisposable.Mock();
        KhaosEngine engine = TestEngine.Start(_game, new Window(), services.Object);

        engine.Dispose();

        services.Dispose().WasCalled();
    }

    [Test]
    public async Task DisposeShouldDisposeTheServicesWhileTheWindowIsOpen()
    {
        Window window = new();
        string? titleSeen = null;
        IDisposableMock services = IDisposable.Mock();
        services.Dispose().Callback(() => titleSeen = window.Title);
        KhaosEngine engine = TestEngine.Start(_game, window, services.Object);

        engine.Dispose();

        await titleSeen.Should().BeEqualTo("Test");
    }

    [Test]
    public async Task DisposeShouldStopTheNativeSessionWhenTheServicesThrow()
    {
        IDisposableMock services = IDisposable.Mock();
        services.Dispose().Throws(new InvalidOperationException("A save file is locked."));
        KhaosEngine engine = TestEngine.Start(_game, new Window(), services.Object);

        _ = Assert.Throws<InvalidOperationException>(engine.Dispose);

        await NativeSession.Started.Should().BeFalse();
    }

    [Test]
    public async Task DisposeShouldStopTheNativeSessionWhenAnAssetThrows()
    {
        KhaosEngine engine = TestEngine.Start(_game);
        _ = _game.Object.Assets.Load(Asset.Custom<FrozenPond, FrozenPondLoader>(TestAssets.Harbor));

        _ = Assert.Throws<InvalidOperationException>(engine.Dispose);

        await NativeSession.Started.Should().BeFalse();
    }

    [Test]
    public void DisposeShouldCallShutdownOnce()
    {
        KhaosEngine engine = TestEngine.Start(_game);

        engine.Dispose();
        engine.Dispose();

        _game.Shutdown().WasCalled(Times.Once);
    }

    [Test]
    public async Task DisposeShouldCallShutdownWhileTheWindowIsOpen()
    {
        string? titleSeen = null;
        _game.Shutdown().Callback(() => titleSeen = _game.Object.Window.Title);
        KhaosEngine engine = TestEngine.Start(_game);

        engine.Dispose();

        await titleSeen.Should().BeEqualTo("Test");
    }

    [Test]
    public async Task DisposeShouldCallShutdownBeforeDisposingTheServices()
    {
        bool disposed = false;
        bool disposedBeforeShutdown = true;
        IDisposableMock services = IDisposable.Mock();
        services.Dispose().Callback(() => disposed = true);
        _game.Shutdown().Callback(() => disposedBeforeShutdown = disposed);
        KhaosEngine engine = TestEngine.Start(_game, new Window(), services.Object);

        engine.Dispose();

        await disposedBeforeShutdown.Should().BeFalse();
    }

    [Test]
    public void StartShouldNotCallShutdownWhenInitializeThrows()
    {
        _game.Initialize().Throws(new InvalidOperationException("The level file is missing."));

        _ = Assert.Throws<InvalidOperationException>(() => TestEngine.Start(_game));

        _game.Shutdown().WasNeverCalled();
    }

    [Test]
    public void DisposeShouldDisposeTheServicesWhenShutdownThrows()
    {
        IDisposableMock services = IDisposable.Mock();
        _game.Shutdown().Throws(new InvalidOperationException("The save file is locked."));
        KhaosEngine engine = TestEngine.Start(_game, new Window(), services.Object);

        _ = Assert.Throws<InvalidOperationException>(engine.Dispose);

        services.Dispose().WasCalled();
    }

    [Test]
    public async Task DisposeShouldStopTheNativeSessionWhenShutdownThrows()
    {
        _game.Shutdown().Throws(new InvalidOperationException("The save file is locked."));
        KhaosEngine engine = TestEngine.Start(_game);

        _ = Assert.Throws<InvalidOperationException>(engine.Dispose);

        await NativeSession.Started.Should().BeFalse();
    }

    [Test]
    public async Task DisposeShouldCloseTheWindow()
    {
        Window window = new();
        KhaosEngine engine = TestEngine.Start(_game, window, null);

        engine.Dispose();

        await Assert.That(() => window.Title)
                    .Throws<InvalidOperationException>();
    }

    [Test]
    public async Task StartShouldGiveTheAssetsToTheGame()
    {
        AssetLibrary assets = new();

        using KhaosEngine _ = TestEngine.Start(_game, assets);

        await _game.Object.Assets.Should().BeSameReferenceAs(assets);
    }

    [Test]
    public async Task StartShouldReadyTheAssetsBeforeInitialize()
    {
        Texture? loaded = null;
        _game.Initialize().Callback(() => loaded = _game.Object.Assets.Load(Asset.Image(TestAssets.Quadrants)));

        using KhaosEngine _ = TestEngine.Start(_game);

        await loaded.Should().NotBeNull();
    }

    [Test]
    public async Task DisposeShouldCallShutdownWhileTheTexturesAreLoaded()
    {
        Texture? texture = null;
        bool loadedAtShutdown = false;
        _game.Initialize().Callback(() => texture = _game.Object.Assets.Load(Asset.Image(TestAssets.Quadrants)));
        _game.Shutdown().Callback(() => loadedAtShutdown = unsafe (texture!.Handle is not null));
        KhaosEngine engine = TestEngine.Start(_game);

        engine.Dispose();

        await loadedAtShutdown.Should().BeTrue();
    }

    [Test]
    public async Task DisposeShouldDisposeTheServicesWhileTheTexturesAreLoaded()
    {
        Texture? texture = null;
        bool loadedAtDispose = false;
        IDisposableMock services = IDisposable.Mock();
        _game.Initialize().Callback(() => texture = _game.Object.Assets.Load(Asset.Image(TestAssets.Quadrants)));
        services.Dispose().Callback(() => loadedAtDispose = unsafe (texture!.Handle is not null));
        KhaosEngine engine = TestEngine.Start(_game, new Window(), services.Object);

        engine.Dispose();

        await loadedAtDispose.Should().BeTrue();
    }

    [Test]
    public async Task DisposeShouldReleaseTheTexturesOfTheGame()
    {
        Texture? texture = null;
        _game.Initialize().Callback(() => texture = _game.Object.Assets.Load(Asset.Image(TestAssets.Quadrants)));
        KhaosEngine engine = TestEngine.Start(_game);

        engine.Dispose();

        await Assert.That(() => unsafe (texture!.Handle is not null))
                    .Throws<InvalidOperationException>()
                    .WithMessage("The texture is gone: the game has exited.");
    }

    [Test]
    public async Task StartShouldLoadTexturesWithThePixelArtOfTheGraphicsOptions()
    {
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, PixelArt = true };
        bool pixelArt = false;
        _game.Initialize().Callback(() => pixelArt = _game.Object.Assets.Load(Asset.Image(TestAssets.Quadrants)).PixelArt);

        using KhaosEngine _ = TestEngine.Start(_game, graphics);

        await pixelArt.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldLoadTheTexturesAgainWhenTheGraphicsCardIsReset()
    {
        Texture? texture = null;
        _game.Initialize().Callback(() => texture = _game.Object.Assets.Load(Asset.Image(TestAssets.Quadrants)));
        using KhaosEngine engine = TestEngine.Start(_game);
        nint before = unsafe ((nint)texture!.Handle);
        SDL_Event native = new(SDL_EventType.RenderDeviceReset);

        engine.Receive(in native);

        await unsafe ((nint)texture!.Handle).Should().NotBeEqualTo(before);
    }

    [Test]
    public async Task ReceiveShouldWarnWhenTheGraphicsCardIsReset()
    {
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Warning);
        using KhaosEngine engine = TestEngine.Start(_game, loggers);
        SDL_Event native = new(SDL_EventType.RenderDeviceReset);

        engine.Receive(in native);

        await logs.Entries.Count(static log => log.Category == Category && log.Level == LogLevel.Warning).Should().BeEqualTo(1);
    }

    [Test]
    public async Task ReceiveShouldThrowWhenTheGraphicsCardIsLost()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        SDL_Event native = new(SDL_EventType.RenderDeviceLost);

        await Assert.That(() => engine.Receive(in native))
                    .ThrowsExactly<PlatformException>();
    }

    [Test]
    public async Task StartShouldGiveTheKeyboardToTheGame()
    {
        Keyboard keyboard = new();

        using KhaosEngine engine = TestEngine.Start(_game, keyboard, new Mouse());

        await _game.Object.Keyboard.Should().BeSameReferenceAs(keyboard);
    }

    [Test]
    public async Task StartShouldGiveTheMouseToTheGame()
    {
        Mouse mouse = new();

        using KhaosEngine engine = TestEngine.Start(_game, new Keyboard(), mouse);

        await _game.Object.Mouse.Should().BeSameReferenceAs(mouse);
    }

    [Test]
    public async Task DispatchShouldUpdateTheKeyboardBeforeOnEvent()
    {
        bool downInOnEvent = false;
        _game.OnEvent(Any()).Callback(() => downInOnEvent = _game.Object.Keyboard.IsDown(Scancode.Space));

        using KhaosEngine engine = TestEngine.Start(_game);
        Event e = new(new KeyPressed(Scancode.Space));

        engine.Dispatch(in e);

        await downInOnEvent.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldLetUpdateSeeAPressShorterThanAFrame()
    {
        bool pressed = false;
        _game.Update(Any()).Callback(() => pressed = _game.Object.Keyboard.WasPressed(Scancode.Space));

        using KhaosEngine engine = TestEngine.Start(_game);

        engine.Receive(in _spaceDown);
        engine.Receive(in _spaceUp);

        _ = engine.Iterate();

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldLetAFixedStepSeeAPressShorterThanAFrame()
    {
        bool pressed = false;
        _game.FixedUpdate(Any()).Callback(() => pressed = _game.Object.Keyboard.WasPressed(Scancode.Space));

        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        engine.Receive(in _spaceDown);
        engine.Receive(in _spaceUp);

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);

        _ = engine.Iterate();

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task IterateShouldForgetAPressOnceItsFrameEnds()
    {
        bool pressed = true;
        _game.Update(Any()).Callback(() => pressed = _game.Object.Keyboard.WasPressed(Scancode.Space));

        using KhaosEngine engine = TestEngine.Start(_game);
        Event e = new(new KeyPressed(Scancode.Space));

        engine.Dispatch(in e);

        _ = engine.Iterate();
        _ = engine.Iterate();

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task IterateShouldLetOnlyOneFixedStepSeeAPress()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);

        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        Event e = new(new KeyPressed(Scancode.Space));

        engine.Dispatch(in e);
        clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);

        _ = engine.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldKeepAPressForTheNextFixedStepThroughAFrameWithoutOne()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);

        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        Event e = new(new KeyPressed(Scancode.Space));

        engine.Dispatch(in e);
        _ = engine.Iterate();

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldForgetAPressMadeWhileTheClockIsStopped()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);

        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        Event e = new(new KeyPressed(Scancode.Space));

        _game.Object.Clock.Speed = 0f;
        engine.Dispatch(in e);

        _ = engine.Iterate();

        _game.Object.Clock.Speed = 1f;
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);

        _ = engine.Iterate();

        await stepsWithPress.Should().BeEqualTo(0);
    }

    [Test]
    public async Task IterateShouldForgetThePressThatLetsTheClockGo()
    {
        int stepsWithPress = 0;

        _game.Update(Any()).Callback(() => _game.Object.Clock.Speed = 1f);
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);

        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        Event e = new(new KeyPressed(Scancode.Space));

        _game.Object.Clock.Speed = 0f;
        engine.Dispatch(in e);

        _ = engine.Iterate();

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        await stepsWithPress.Should().BeEqualTo(0);
    }

    [Test]
    public async Task IterateShouldLetAFixedStepSeeAPressMadeAfterTheClockWasStopped()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);

        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        Event e = new(new KeyPressed(Scancode.Space));

        _game.Object.Clock.Speed = 0f;
        _ = engine.Iterate();

        _game.Object.Clock.Speed = 1f;
        engine.Dispatch(in e);

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldKeepAPressMadeDuringAFreezeForTheNextFixedStep()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);

        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        Event e = new(new KeyPressed(Scancode.Space));

        _game.Object.Clock.Freeze(TimeSpan.FromMilliseconds(5));

        engine.Dispatch(in e);
        _ = engine.Iterate();

        clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldForgetAClickOnceItsFrameEnds()
    {
        bool pressed = true;
        _game.Update(Any()).Callback(() => pressed = _game.Object.Mouse.WasPressed(MouseButton.Left));

        using KhaosEngine engine = TestEngine.Start(_game);
        Event e = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));

        engine.Dispatch(in e);

        _ = engine.Iterate();
        _ = engine.Iterate();

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task IterateShouldLetOnlyOneFixedStepSeeAClick()
    {
        int stepsWithClick = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithClick += _game.Object.Mouse.WasPressed(MouseButton.Left) ? 1 : 0);

        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        Event e = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));

        engine.Dispatch(in e);
        clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);

        _ = engine.Iterate();

        await stepsWithClick.Should().BeEqualTo(1);
    }

    [Test]
    public async Task DispatchShouldReleaseTheButtonsOfTheMouseWhenTheWindowLosesFocus()
    {
        using KhaosEngine engine = TestEngine.Start(_game);

        Event pressed = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));
        Event focusLost = new(new WindowFocusLost());

        engine.Dispatch(in pressed);
        engine.Dispatch(in focusLost);

        await _game.Object.Mouse.IsDown(MouseButton.Left).Should().BeFalse();
    }

    [Test]
    public void DispatchShouldSendAReleaseForEachButtonHeldWhenTheWindowLosesFocus()
    {
        using KhaosEngine engine = TestEngine.Start(_game);

        Event left = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));
        Event right = new(new MouseButtonPressed(MouseButton.Right, Point.Zero, 1));
        Event focusLost = new(new WindowFocusLost());

        engine.Dispatch(in left);
        engine.Dispatch(in right);
        engine.Dispatch(in focusLost);

        _game.OnEvent(static received => received is MouseButtonReleased).WasCalled(Times.Exactly(2));
    }

    [Test]
    public async Task DispatchShouldSendTheReleaseBeforeTheLossOfFocus()
    {
        using KhaosEngine engine = TestEngine.Start(_game);

        Event pressed = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));
        Event focusLost = new(new WindowFocusLost());

        engine.Dispatch(in pressed);
        engine.Dispatch(in focusLost);

        await Assert.That(() => Mock.VerifyInOrder(() =>
        {
            _game.OnEvent(static received => received is MouseButtonReleased).WasCalled();
            _game.OnEvent(static received => received is WindowFocusLost).WasCalled();
        })).ThrowsNothing();
    }

    [Test]
    public void DispatchShouldDropAReleaseOfAButtonThatIsNotHeld()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        Event released = new(new MouseButtonReleased(MouseButton.Left, Point.Zero));

        engine.Dispatch(in released);

        _game.OnEvent(Any()).WasNeverCalled();
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveAMouseMotionInTheSizeOfTheGame()
    {
        using KhaosEngine engine = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_dig.Object.Window), 320f, 180f, 20f, 10f));

        engine.Receive(in native);

        _dig.OnEvent(static received => received is MouseMoved { Position: var position } && position == new Point(160f, 90f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveTheDeltaOfAMouseMotionInUnitsOfTheGame()
    {
        using KhaosEngine engine = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_dig.Object.Window), 320f, 180f, 20f, 10f));

        engine.Receive(in native);

        _dig.OnEvent(static received => received is MouseMoved { Delta: var delta } && delta == new Vector2(10f, 5f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveTheDeltaOfALockedMouseInItsOwnUnits()
    {
        using KhaosEngine engine = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_dig.Object.Window), 320f, 180f, 20f, 10f, 3));

        engine.Receive(in native);

        _dig.OnEvent(static received => received is MouseMoved { Delta: var delta } && delta == new Vector2(20f, 10f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveThePositionOfALockedMouseInTheSizeOfTheGame()
    {
        using KhaosEngine engine = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_dig.Object.Window), 320f, 180f, 20f, 10f, 3));

        engine.Receive(in native);

        _dig.OnEvent(static received => received is MouseMoved { Position: var position } && position == new Point(160f, 90f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    [Arguments(SDL3.TouchMouseID)]
    [Arguments(SDL3.PenMouseID)]
    public void ReceiveShouldGiveTheDeltaOfAFingerOrAPenInUnitsOfTheGame(uint which)
    {
        using KhaosEngine engine = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_dig.Object.Window), 320f, 180f, 20f, 10f, which));

        engine.Receive(in native);

        _dig.OnEvent(static received => received is MouseMoved { Delta: var delta } && delta == new Vector2(10f, 5f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveAMouseButtonInTheSizeOfTheGame()
    {
        using KhaosEngine engine = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseButtonEvent(SDL_EventType.MouseButtonDown, SDLVideo.IdOf(_dig.Object.Window), LeftButton, 1, 320f, 180f));

        engine.Receive(in native);

        _dig.OnEvent(static received => received is MouseButtonPressed { Position: var position } && position == new Point(160f, 90f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveTheMouseOfAWheelInTheSizeOfTheGame()
    {
        using KhaosEngine engine = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseWheelEvent(SDLVideo.IdOf(_dig.Object.Window), 0f, 1f, 320f, 180f));

        engine.Receive(in native);

        _dig.OnEvent(static received => received is MouseWheelScrolled { Position: var position } && position == new Point(160f, 90f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldLeaveTheDeltaOfAWheelAsItIs()
    {
        using KhaosEngine engine = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseWheelEvent(SDLVideo.IdOf(_dig.Object.Window), 0f, 1f, 320f, 180f));

        engine.Receive(in native);

        _dig.OnEvent(static received => received is MouseWheelScrolled { Delta: var delta } && delta == new Vector2(0f, 1f)).WasCalled(Times.Once);
    }

    [Test]
    public async Task DisposeShouldClearTheFrameRateWhilePaused()
    {
        KhaosEngine engine = TestEngine.Start(_game);
        Event minimized = new(new WindowMinimized());
        engine.Dispatch(in minimized);

        engine.Dispose();

        await SDLHints.Get(NativeNames.MainCallbackRate).Should().BeNull();
    }

    [Test]
    public void IterateShouldNotUpdateWhileTheWindowIsHidden()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);
        Event hidden = new(new WindowHidden());

        engine.Dispatch(in hidden);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldUpdateOnceTheWindowIsShown()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);
        Event hidden = new(new WindowHidden());
        Event shown = new(new WindowShown());
        engine.Dispatch(in hidden);

        engine.Dispatch(in shown);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void IterateShouldUpdateWhileTheGameHidesItsWindow()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);
        _game.Object.Window.Hide();

        SDLEvents.Dispatch(engine);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void IterateShouldStayPausedWhenTheWindowIsRestoredWhileHidden()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);
        Event minimized = new(new WindowMinimized());
        Event hidden = new(new WindowHidden());
        Event restored = new(new WindowRestored());
        engine.Dispatch(in minimized);
        engine.Dispatch(in hidden);

        engine.Dispatch(in restored);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void DispatchShouldPassWindowHiddenToOnEvent()
    {
        using KhaosEngine engine = TestEngine.Start(_game);
        Event hidden = new(new WindowHidden());

        engine.Dispatch(in hidden);

        _game.OnEvent(static received => received is WindowHidden).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldPauseTheGameWhenTheWindowIsOccluded()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);

        engine.Receive(in _windowOccluded);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void ReceiveShouldResumeTheGameWhenTheWindowIsExposed()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);
        engine.Receive(in _windowOccluded);

        engine.Receive(in _windowExposed);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldStayPausedWhenAMinimizedWindowIsExposed()
    {
        SteppedClock clock = new();
        using KhaosEngine engine = TestEngine.Start(_game, clock);
        Event minimized = new(new WindowMinimized());
        engine.Dispatch(in minimized);

        engine.Receive(in _windowExposed);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void ReceiveShouldKeepTheGameRunningWhenTheWindowIsOccludedAndThePauseIsOff()
    {
        SteppedClock clock = new();
        LoopOptions loop = new() { PauseWhenMinimized = false };
        using KhaosEngine engine = TestEngine.Start(_game, loop, clock);

        engine.Receive(in _windowOccluded);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = engine.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }
}
