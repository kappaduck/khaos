// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameLoopTests : IDisposable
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
    public void StartShouldCallInitializeOnce()
    {
        using RunningLoop _ = TestEngine.Start(_game);

        _game.Initialize().WasCalled(Times.Once);
    }

    [Test]
    public void StartShouldNotDrawAFrame()
    {
        using RunningLoop _ = TestEngine.Start(_game);

        _game.Draw(Any(), Any()).WasNeverCalled();
    }

    [Test]
    public async Task StartShouldClearTheExitOfThePreviousRun()
    {
        _game.Object.Exit();

        using RunningLoop loop = TestEngine.Start(_game);

        SDL_AppResult result = loop.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Continue);
    }

    [Test]
    public async Task StartShouldKeepTheExitAskedInInitialize()
    {
        _game.Initialize().Callback(_game.Object.Exit);

        using RunningLoop loop = TestEngine.Start(_game);

        SDL_AppResult result = loop.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Success);
    }

    [Test]
    public void IterateShouldDrawOneFrame()
    {
        using RunningLoop loop = TestEngine.Start(_game);

        _ = loop.Iterate();

        _game.Draw(Any(), Any()).WasCalled(Times.Once);
    }

    [Test]
    public async Task IterateShouldContinueWhileTheGameRuns()
    {
        using RunningLoop loop = TestEngine.Start(_game);

        SDL_AppResult result = loop.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Continue);
    }

    [Test]
    public async Task IterateShouldSucceedOnceTheGameExits()
    {
        using RunningLoop loop = TestEngine.Start(_game);

        _game.Object.Exit();
        SDL_AppResult result = loop.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Success);
    }

    [Test]
    public void IterateShouldNotDrawOnceTheGameExits()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        _game.Object.Exit();

        _ = loop.Iterate();

        _game.Draw(Any(), Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldNotRunAFixedStepBeforeAStepOfTime()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);

        clock.Advance(SteppedClock.TicksPerStepAt60Hz - 1);
        _ = loop.Iterate();

        _game.FixedUpdate(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldRunOneFixedStepPerStepOfTime()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);

        clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.FixedUpdate(Any()).WasCalled(Times.Exactly(2));
    }

    [Test]
    public void IterateShouldUpdateOncePerFrame()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);

        clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public async Task IterateShouldRunTheFixedStepsThenUpdateThenDraw()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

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
        using RunningLoop loop = TestEngine.Start(_game, clock);

        clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.FixedUpdate(static time => time.Tick == 2).WasCalled(Times.Once);
    }

    [Test]
    public async Task IterateShouldGiveTheFrameTimeToUpdate()
    {
        SteppedClock clock = new();
        Arg<GameTime> time = Any<GameTime>();
        _game.Update(time);
        using RunningLoop loop = TestEngine.Start(_game, clock);

        clock.Advance(SteppedClock.TicksPerFrameAt144Hz);
        _ = loop.Iterate();

        await time.Latest.Delta.Should().BeEqualTo(1f / 144);
    }

    [Test]
    public async Task IterateShouldGiveTheAlphaToDraw()
    {
        SteppedClock clock = new();
        Arg<Frame> frame = Any<Frame>();
        _game.Draw(Any(), frame);
        using RunningLoop loop = TestEngine.Start(_game, clock);

        clock.Advance(SteppedClock.TicksPerStepAt60Hz + (SteppedClock.TicksPerStepAt60Hz / 2));
        _ = loop.Iterate();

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
        using RunningLoop loop = TestEngine.Start(_game, clock);

        clock.Advance(SteppedClock.TicksPerFrameAt144Hz);
        _ = loop.Iterate();

        await frame.Latest.Time.Should().BeEqualTo(time.Latest);
    }

    [Test]
    public void IterateShouldNotRunAStepWhileTheClockIsFrozen()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        _game.Object.Clock.Freeze(TimeSpan.FromSeconds(1));

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.FixedUpdate(Any()).WasNeverCalled();
    }

    [Test]
    public async Task IterateShouldGiveTheRealTimeToUpdateWhileTheClockIsFrozen()
    {
        SteppedClock clock = new();
        Arg<GameTime> time = Any<GameTime>();
        _game.Update(time);
        using RunningLoop loop = TestEngine.Start(_game, clock);
        _game.Object.Clock.Freeze(TimeSpan.FromSeconds(1));

        clock.Advance(SteppedClock.TicksPerFrameAt144Hz);
        _ = loop.Iterate();

        await (time.Latest.Delta, time.Latest.Real.Delta).Should().BeEqualTo((0f, 1f / 144));
    }

    [Test]
    public void IterateShouldFollowTheFixedRate()
    {
        SteppedClock clock = new();
        LoopOptions options = new() { FixedRate = 30 };
        using RunningLoop loop = TestEngine.Start(_game, options, clock);

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.FixedUpdate(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldNotUpdateOnceTheGameExits()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        _game.Object.Exit();

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void StartShouldStartTheClockAfterInitialize()
    {
        SteppedClock clock = new();
        _game.Initialize().Callback(() => clock.Advance(SteppedClock.Frequency));
        using RunningLoop loop = TestEngine.Start(_game, clock);

        _ = loop.Iterate();

        _game.FixedUpdate(Any()).WasNeverCalled();
    }

    [Test]
    public void DispatchShouldPassTheEventToOnEvent()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Event e = new(new KeyPressed(Scancode.Space));

        loop.Dispatch(in e);

        _game.OnEvent(received => received is KeyPressed { Code: Scancode.Space }).WasCalled(Times.Once);
    }

    [Test]
    public async Task DispatchShouldExitTheGameOnQuitRequested()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Event e = new(new QuitRequested());

        loop.Dispatch(in e);

        await _game.Object.ExitRequested.Should().BeTrue();
    }

    [Test]
    public async Task DispatchShouldCallOnEventBeforeExitingOnQuitRequested()
    {
        bool exitRequestedInOnEvent = true;
        _game.OnEvent(Any()).Callback(() => exitRequestedInOnEvent = _game.Object.ExitRequested);

        using RunningLoop loop = TestEngine.Start(_game);
        Event e = new(new QuitRequested());

        loop.Dispatch(in e);

        await exitRequestedInOnEvent.Should().BeFalse();
    }

    [Test]
    public async Task DispatchShouldNotExitTheGameOnAnotherEvent()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Event e = new(new KeyPressed(Scancode.Escape));

        loop.Dispatch(in e);

        await _game.Object.ExitRequested.Should().BeFalse();
    }

    [Test]
    public void DispatchShouldAskTheGameOnQuitRequested()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Event e = new(new QuitRequested());

        loop.Dispatch(in e);

        _game.OnQuitRequested().WasCalled(Times.Once);
    }

    [Test]
    public async Task DispatchShouldKeepTheGameRunningWhenItRefusesToQuit()
    {
        _game.OnQuitRequested().Callback(static () => { });

        using RunningLoop loop = TestEngine.Start(_game);
        Event e = new(new QuitRequested());

        loop.Dispatch(in e);

        await _game.Object.ExitRequested.Should().BeFalse();
    }

    [Test]
    public async Task DispatchShouldCallOnEventBeforeOnQuitRequested()
    {
        bool onEventCalled = false;
        bool onEventCalledFirst = false;
        _game.OnEvent(Any()).Callback(() => onEventCalled = true);
        _game.OnQuitRequested().Callback(() => onEventCalledFirst = onEventCalled);

        using RunningLoop loop = TestEngine.Start(_game);
        Event e = new(new QuitRequested());

        loop.Dispatch(in e);

        await onEventCalledFirst.Should().BeTrue();
    }

    [Test]
    public void IterateShouldNotUpdateWhileTheWindowIsMinimized()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        Event minimized = new(new WindowMinimized());

        loop.Dispatch(in minimized);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldNotDrawWhileTheWindowIsMinimized()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Event minimized = new(new WindowMinimized());

        loop.Dispatch(in minimized);
        _ = loop.Iterate();

        _game.Draw(Any(), Any()).WasNeverCalled();
    }

    [Test]
    public async Task IterateShouldContinueWhileTheWindowIsMinimized()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Event minimized = new(new WindowMinimized());

        loop.Dispatch(in minimized);
        SDL_AppResult result = loop.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Continue);
    }

    [Test]
    public async Task IterateShouldSucceedWhenTheGameExitsWhileMinimized()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Event minimized = new(new WindowMinimized());

        loop.Dispatch(in minimized);
        _game.Object.Exit();
        SDL_AppResult result = loop.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Success);
    }

    [Test]
    public void IterateShouldUpdateOnceTheWindowIsRestored()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());

        loop.Dispatch(in minimized);
        loop.Dispatch(in restored);
        _ = loop.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public async Task IterateShouldForgetAPressMadeBeforeTheWindowWasMinimized()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());

        bool pressed = true;
        _game.Update(Any()).Callback(() => pressed = _game.Object.Keyboard.WasPressed(Scancode.Space));

        loop.Receive(in _spaceDown);
        loop.Dispatch(in minimized);
        loop.Dispatch(in restored);

        _ = loop.Iterate();

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task IterateShouldKeepAReleaseMadeBeforeTheWindowWasMinimized()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());

        bool released = false;
        _game.Update(Any()).Callback(() => released = _game.Object.Keyboard.WasReleased(Scancode.Space));

        loop.Receive(in _spaceDown);
        loop.Receive(in _spaceUp);
        loop.Dispatch(in minimized);
        loop.Dispatch(in restored);

        _ = loop.Iterate();

        await released.Should().BeTrue();
    }

    [Test]
    public void IterateShouldNotCatchUpTheTimeSpentMinimized()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());

        loop.Dispatch(in minimized);
        clock.Advance(10 * SteppedClock.Frequency);
        loop.Dispatch(in restored);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.FixedUpdate(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void IterateShouldUpdateWhileMinimizedWhenThePauseIsOff()
    {
        SteppedClock clock = new();
        LoopOptions options = new() { PauseWhenMinimized = false };
        using RunningLoop loop = TestEngine.Start(_game, options, clock);
        Event minimized = new(new WindowMinimized());

        loop.Dispatch(in minimized);
        _ = loop.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void DispatchShouldPassWindowMinimizedToOnEvent()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Event minimized = new(new WindowMinimized());

        loop.Dispatch(in minimized);

        _game.OnEvent(static received => received is WindowMinimized).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldDispatchAnEventThatHasACase()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        SDL_Event native = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Escape, 0));

        loop.Receive(in native);

        _game.OnEvent(received => received is KeyPressed { Code: Scancode.Escape }).WasCalled(Times.Once);
    }

    [Test]
    public async Task ReceiveShouldFollowThePixelDensityWhenTheWindowIsResized()
    {
        using RunningLoop loop = TestEngine.Start(_game, _unscaled);
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(new SDL_WindowEvent(SDL_EventType.WindowResized, 1280, 720));

        loop.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(_game.Object.Window.PixelDensity));
    }

    [Test]
    public async Task ReceiveShouldFollowThePixelDensityWhenThePixelSizeChanges()
    {
        using RunningLoop loop = TestEngine.Start(_game, _unscaled);
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(SDL_EventType.WindowPixelSizeChanged);

        loop.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(_game.Object.Window.PixelDensity));
    }

    [Test]
    public async Task ReceiveShouldFollowThePixelDensityWhenTheDisplayScaleChanges()
    {
        using RunningLoop loop = TestEngine.Start(_game, _unscaled);
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(SDL_EventType.WindowDisplayScaleChanged);

        loop.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(_game.Object.Window.PixelDensity));
    }

    [Test]
    public async Task ReceiveShouldKeepTheScaleForAnEventThatDoesNotChangeIt()
    {
        using RunningLoop loop = TestEngine.Start(_game, _unscaled);
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Escape, 0));

        loop.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(3f));
    }

    [Test]
    public async Task ReceiveShouldLeaveThePixelDensityToTheScalingWhenTheWindowIsResized()
    {
        using RunningLoop loop = TestEngine.Start(_game);

        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(new SDL_WindowEvent(SDL_EventType.WindowResized, 1280, 720));

        loop.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(Vector2.One);
    }

    [Test]
    [OffscreenOnly]
    public async Task IterateShouldFillTheGameWithTheBackgroundBeforeItDraws()
    {
        PaintingGame game = new();
        GraphicsOptions graphics = new() { VSync = VSync.Disabled };

        using RunningLoop loop = TestEngine.Start(game, graphics: graphics);

        loop.Iterate();

        await game.Corner.Should().BeEqualTo(Color.Teal);
    }

    [Test]
    [OffscreenOnly]
    public async Task IterateShouldPaintTheBarsWithTheLetterboxColor()
    {
        PaintingGame game = new();
        WindowOptions window = new() { Width = 640, Height = 480 };
        GraphicsOptions graphics = new() { VSync = VSync.Disabled, LetterboxColor = Color.MidnightBlue };

        using RunningLoop loop = TestEngine.Start(game, window, graphics);

        loop.Iterate();

        await game.Corner.Should().BeEqualTo(Color.MidnightBlue);
    }

    [Test]
    public void ReceiveShouldGiveAMouseMotionToTheGame()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_game.Object.Window), 320f, 180f));

        loop.Receive(in native);

        _game.OnEvent(static received => received is MouseMoved).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldGiveThePixelDensityOfTheWindow()
    {
        using RunningLoop loop = TestEngine.Start(_game);

        SDL_Event native = new(SDL_EventType.WindowDisplayScaleChanged);
        WindowPixelDensityChanged expected = new(_game.Object.Window.PixelDensity);

        loop.Receive(in native);

        _game.OnEvent(received => received is WindowPixelDensityChanged changed && changed == expected).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldGiveARemovedScreenToTheGame()
    {
        using RunningLoop loop = TestEngine.Start(_game);

        Display screen = Display.Primary;
        SDL_Event native = new(new SDL_DisplayEvent(SDL_EventType.DisplayRemoved, screen.Id));

        loop.Receive(in native);

        _game.OnEvent(received => received is DisplayRemoved { Display: var removed } && removed == screen).WasCalled(Times.Once);
    }

    [Test]
    public async Task ReceiveShouldApplyTheLimitsOfTheWindowAgainWhenTheScaleChanges()
    {
        using RunningLoop loop = TestEngine.Start(_game);

        _game.Object.Window.MaximumSize = new SizeI(1920, 1080);
        SizeI limit = SDLVideo.MaximumSizeOf(_game.Object.Window);
        SDL_Event native = new(SDL_EventType.WindowDisplayScaleChanged);

        SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowMaximumSize(_game.Object.Window.Handle, 0, 0)));
        loop.Receive(in native);

        await SDLVideo.MaximumSizeOf(_game.Object.Window).Should().BeEqualTo(limit);
    }

    [Test]
    public async Task ReceiveShouldForgetTheNameOfARemovedScreen()
    {
        using RunningLoop loop = TestEngine.Start(_game);

        Display screen = Display.Primary;
        _ = screen.Name;

        SDL_Event native = new(new SDL_DisplayEvent(SDL_EventType.DisplayRemoved, screen.Id));
        loop.Receive(in native);

        await Display.Forget(screen).Should().BeFalse();
    }

    [Test]
    public async Task ReceiveShouldLoadTheTexturesAgainWhenTheGraphicsCardIsReset()
    {
        Texture? texture = null;
        _game.Initialize().Callback(() => texture = _game.Object.Assets.Load(Asset.Image(TestAssets.Quadrants)));

        using RunningLoop loop = TestEngine.Start(_game);

        nint before = unsafe ((nint)texture!.Handle);
        SDL_Event native = new(SDL_EventType.RenderDeviceReset);

        loop.Receive(in native);

        await unsafe ((nint)texture!.Handle).Should().NotBeEqualTo(before);
    }

    [Test]
    public async Task ReceiveShouldWarnWhenTheGraphicsCardIsReset()
    {
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Warning);

        using RunningLoop loop = TestEngine.Start(_game, loggers);

        SDL_Event native = new(SDL_EventType.RenderDeviceReset);
        loop.Receive(in native);

        await logs.Entries.Count(static log => log.Category == Category && log.Level == LogLevel.Warning).Should().BeEqualTo(1);
    }

    [Test]
    public async Task ReceiveShouldThrowWhenTheGraphicsCardIsLost()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        SDL_Event native = new(SDL_EventType.RenderDeviceLost);

        await Assert.That(() => loop.Receive(in native))
                    .ThrowsExactly<PlatformException>();
    }

    [Test]
    public async Task DispatchShouldUpdateTheKeyboardBeforeOnEvent()
    {
        bool downInOnEvent = false;
        _game.OnEvent(Any()).Callback(() => downInOnEvent = _game.Object.Keyboard.IsDown(Scancode.Space));
        using RunningLoop loop = TestEngine.Start(_game);
        Event e = new(new KeyPressed(Scancode.Space));

        loop.Dispatch(in e);

        await downInOnEvent.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldLetUpdateSeeAPressShorterThanAFrame()
    {
        bool pressed = false;
        _game.Update(Any()).Callback(() => pressed = _game.Object.Keyboard.WasPressed(Scancode.Space));
        using RunningLoop loop = TestEngine.Start(_game);

        loop.Receive(in _spaceDown);
        loop.Receive(in _spaceUp);

        _ = loop.Iterate();

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldLetAFixedStepSeeAPressShorterThanAFrame()
    {
        bool pressed = false;
        _game.FixedUpdate(Any()).Callback(() => pressed = _game.Object.Keyboard.WasPressed(Scancode.Space));

        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);

        loop.Receive(in _spaceDown);
        loop.Receive(in _spaceUp);

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);

        _ = loop.Iterate();

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task IterateShouldForgetAPressOnceItsFrameEnds()
    {
        bool pressed = true;
        _game.Update(Any()).Callback(() => pressed = _game.Object.Keyboard.WasPressed(Scancode.Space));

        using RunningLoop loop = TestEngine.Start(_game);

        Event e = new(new KeyPressed(Scancode.Space));
        loop.Dispatch(in e);

        _ = loop.Iterate();
        _ = loop.Iterate();

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task IterateShouldLetOnlyOneFixedStepSeeAPress()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);

        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        Event e = new(new KeyPressed(Scancode.Space));

        loop.Dispatch(in e);
        clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);

        _ = loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldKeepAPressForTheNextFixedStepThroughAFrameWithoutOne()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);

        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        Event e = new(new KeyPressed(Scancode.Space));

        loop.Dispatch(in e);
        _ = loop.Iterate();

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldForgetAPressMadeWhileTheClockIsStopped()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);

        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        Event e = new(new KeyPressed(Scancode.Space));

        _game.Object.Clock.Speed = 0f;
        loop.Dispatch(in e);

        _ = loop.Iterate();

        _game.Object.Clock.Speed = 1f;
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);

        _ = loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(0);
    }

    [Test]
    public async Task IterateShouldForgetThePressThatLetsTheClockGo()
    {
        int stepsWithPress = 0;

        _game.Update(Any()).Callback(() => _game.Object.Clock.Speed = 1f);
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);

        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        Event e = new(new KeyPressed(Scancode.Space));

        _game.Object.Clock.Speed = 0f;
        loop.Dispatch(in e);

        _ = loop.Iterate();

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(0);
    }

    [Test]
    public async Task IterateShouldLetAFixedStepSeeAPressMadeAfterTheClockWasStopped()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);

        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        Event e = new(new KeyPressed(Scancode.Space));

        _game.Object.Clock.Speed = 0f;
        _ = loop.Iterate();

        _game.Object.Clock.Speed = 1f;
        loop.Dispatch(in e);

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldKeepAPressMadeDuringAFreezeForTheNextFixedStep()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);

        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        Event e = new(new KeyPressed(Scancode.Space));

        _game.Object.Clock.Freeze(TimeSpan.FromMilliseconds(5));

        loop.Dispatch(in e);
        _ = loop.Iterate();

        clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldForgetAClickOnceItsFrameEnds()
    {
        bool pressed = true;
        _game.Update(Any()).Callback(() => pressed = _game.Object.Mouse.WasPressed(MouseButton.Left));

        using RunningLoop loop = TestEngine.Start(_game);
        Event e = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));

        loop.Dispatch(in e);

        _ = loop.Iterate();
        _ = loop.Iterate();

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task IterateShouldLetOnlyOneFixedStepSeeAClick()
    {
        int stepsWithClick = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithClick += _game.Object.Mouse.WasPressed(MouseButton.Left) ? 1 : 0);

        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        Event e = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));

        loop.Dispatch(in e);
        clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);

        _ = loop.Iterate();

        await stepsWithClick.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldForgetAClickMadeWhileTheClockIsStopped()
    {
        int stepsWithClick = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithClick += _game.Object.Mouse.WasPressed(MouseButton.Left) ? 1 : 0);

        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        Event e = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));

        _game.Object.Clock.Speed = 0f;

        loop.Dispatch(in e);
        _ = loop.Iterate();

        _game.Object.Clock.Speed = 1f;

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        await stepsWithClick.Should().BeZero();
    }

    [Test]
    public async Task DispatchShouldReleaseTheButtonsOfTheMouseWhenTheWindowLosesFocus()
    {
        using RunningLoop loop = TestEngine.Start(_game);

        Event pressed = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));
        Event focusLost = new(new WindowFocusLost());

        loop.Dispatch(in pressed);
        loop.Dispatch(in focusLost);

        await _game.Object.Mouse.IsDown(MouseButton.Left).Should().BeFalse();
    }

    [Test]
    public void DispatchShouldSendAReleaseForEachButtonHeldWhenTheWindowLosesFocus()
    {
        using RunningLoop loop = TestEngine.Start(_game);

        Event left = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));
        Event right = new(new MouseButtonPressed(MouseButton.Right, Point.Zero, 1));
        Event focusLost = new(new WindowFocusLost());

        loop.Dispatch(in left);
        loop.Dispatch(in right);
        loop.Dispatch(in focusLost);

        _game.OnEvent(static received => received is MouseButtonReleased).WasCalled(Times.Exactly(2));
    }

    [Test]
    public async Task DispatchShouldSendTheReleaseBeforeTheLossOfFocus()
    {
        using RunningLoop loop = TestEngine.Start(_game);

        Event pressed = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));
        Event focusLost = new(new WindowFocusLost());

        loop.Dispatch(in pressed);
        loop.Dispatch(in focusLost);

        await Assert.That(() => Mock.VerifyInOrder(() =>
        {
            _game.OnEvent(static received => received is MouseButtonReleased).WasCalled();
            _game.OnEvent(static received => received is WindowFocusLost).WasCalled();
        })).ThrowsNothing();
    }

    [Test]
    public void DispatchShouldDropAReleaseOfAButtonThatIsNotHeld()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Event released = new(new MouseButtonReleased(MouseButton.Left, Point.Zero));

        loop.Dispatch(in released);

        _game.OnEvent(Any()).WasNeverCalled();
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveAMouseMotionInTheSizeOfTheGame()
    {
        using RunningLoop loop = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_dig.Object.Window), 320f, 180f, 20f, 10f));

        loop.Receive(in native);

        _dig.OnEvent(static received => received is MouseMoved { Position: var position } && position == new Point(160f, 90f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveTheDeltaOfAMouseMotionInUnitsOfTheGame()
    {
        using RunningLoop loop = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_dig.Object.Window), 320f, 180f, 20f, 10f));

        loop.Receive(in native);

        _dig.OnEvent(static received => received is MouseMoved { Delta: var delta } && delta == new Vector2(10f, 5f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveTheDeltaOfALockedMouseInItsOwnUnits()
    {
        using RunningLoop loop = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_dig.Object.Window), 320f, 180f, 20f, 10f, 3));

        loop.Receive(in native);

        _dig.OnEvent(static received => received is MouseMoved { Delta: var delta } && delta == new Vector2(20f, 10f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveThePositionOfALockedMouseInTheSizeOfTheGame()
    {
        using RunningLoop loop = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_dig.Object.Window), 320f, 180f, 20f, 10f, 3));

        loop.Receive(in native);

        _dig.OnEvent(static received => received is MouseMoved { Position: var position } && position == new Point(160f, 90f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    [Arguments(SDL3.TouchMouseID)]
    [Arguments(SDL3.PenMouseID)]
    public void ReceiveShouldGiveTheDeltaOfAFingerOrAPenInUnitsOfTheGame(uint which)
    {
        using RunningLoop loop = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_dig.Object.Window), 320f, 180f, 20f, 10f, which));

        loop.Receive(in native);

        _dig.OnEvent(static received => received is MouseMoved { Delta: var delta } && delta == new Vector2(10f, 5f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveAMouseButtonInTheSizeOfTheGame()
    {
        using RunningLoop loop = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseButtonEvent(SDL_EventType.MouseButtonDown, SDLVideo.IdOf(_dig.Object.Window), LeftButton, 1, 320f, 180f));

        loop.Receive(in native);

        _dig.OnEvent(static received => received is MouseButtonPressed { Position: var position } && position == new Point(160f, 90f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveTheMouseOfAWheelInTheSizeOfTheGame()
    {
        using RunningLoop loop = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseWheelEvent(SDLVideo.IdOf(_dig.Object.Window), 0f, 1f, 320f, 180f));

        loop.Receive(in native);

        _dig.OnEvent(static received => received is MouseWheelScrolled { Position: var position } && position == new Point(160f, 90f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldLeaveTheDeltaOfAWheelAsItIs()
    {
        using RunningLoop loop = TestEngine.Start(_dig, _largeWindow);
        SDL_Event native = new(new SDL_MouseWheelEvent(SDLVideo.IdOf(_dig.Object.Window), 0f, 1f, 320f, 180f));

        loop.Receive(in native);

        _dig.OnEvent(static received => received is MouseWheelScrolled { Delta: var delta } && delta == new Vector2(0f, 1f)).WasCalled(Times.Once);
    }

    [Test]
    public void IterateShouldNotUpdateWhileTheWindowIsHidden()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        Event hidden = new(new WindowHidden());

        loop.Dispatch(in hidden);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldUpdateOnceTheWindowIsShown()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);

        Event hidden = new(new WindowHidden());
        Event shown = new(new WindowShown());
        loop.Dispatch(in hidden);

        loop.Dispatch(in shown);

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void IterateShouldUpdateWhileTheGameHidesItsWindow()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);
        _game.Object.Window.Hide();

        SDLEvents.Dispatch(loop);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void IterateShouldPauseWhenTheSystemHidesAWindowTheGameShowedAgain()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);

        Event hidden = new(new WindowHidden());
        _game.Object.Window.Hide();
        _game.Object.Window.Show();

        loop.Dispatch(in hidden);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);

        _ = loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldStayPausedWhenTheWindowIsRestoredWhileHidden()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);

        Event minimized = new(new WindowMinimized());
        Event hidden = new(new WindowHidden());
        Event restored = new(new WindowRestored());

        loop.Dispatch(in minimized);
        loop.Dispatch(in hidden);

        loop.Dispatch(in restored);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void DispatchShouldPassWindowHiddenToOnEvent()
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Event hidden = new(new WindowHidden());

        loop.Dispatch(in hidden);

        _game.OnEvent(static received => received is WindowHidden).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldPauseTheGameWhenTheWindowIsOccluded()
    {
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, clock);

        loop.Receive(in _windowOccluded);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void ReceiveShouldResumeTheGameWhenTheWindowIsExposed()
    {
        SteppedClock clock = new();

        using RunningLoop loop = TestEngine.Start(_game, clock);
        loop.Receive(in _windowOccluded);

        loop.Receive(in _windowExposed);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldStayPausedWhenAMinimizedWindowIsExposed()
    {
        SteppedClock clock = new();

        using RunningLoop loop = TestEngine.Start(_game, clock);
        Event minimized = new(new WindowMinimized());
        loop.Dispatch(in minimized);

        loop.Receive(in _windowExposed);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void ReceiveShouldKeepTheGameRunningWhenTheWindowIsOccludedAndThePauseIsOff()
    {
        SteppedClock clock = new();
        LoopOptions options = new() { PauseWhenMinimized = false };

        using RunningLoop loop = TestEngine.Start(_game, options, clock);

        loop.Receive(in _windowOccluded);
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }
}
