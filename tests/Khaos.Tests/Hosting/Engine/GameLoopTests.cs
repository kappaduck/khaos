// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameLoopTests : IDisposable
{
    private static readonly SDL_Event _spaceDown = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Space, 0));
    private static readonly SDL_Event _spaceUp = new(new SDL_KeyboardEvent(SDL_EventType.KeyUp, (int)Scancode.Space, 0));
    private static readonly SDL_Event _windowExposed = new(SDL_EventType.WindowExposed);
    private static readonly SDL_Event _windowOccluded = new(SDL_EventType.WindowOccluded);

    private readonly SteppedClock _clock = new();
    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);

    private readonly RunningLoop _loop;

    public GameLoopTests()
    {
        _loop = TestEngine.Start(_game, _clock);
    }

    public void Dispose()
    {
        _loop.Dispose();
        GameMetadata.Clear();
    }

    [Test]
    public void IterateShouldDrawOneFrame()
    {
        _ = _loop.Iterate();

        _game.Draw(Any(), Any()).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public async Task IterateShouldShowTheFrame()
    {
        using ShownFrames frames = new();

        _ = _loop.Iterate();

        await frames.Count.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldContinueWhileTheGameRuns()
    {
        SDL_AppResult result = _loop.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Continue);
    }

    [Test]
    public async Task IterateShouldSucceedOnceTheGameExits()
    {
        _game.Object.Exit();
        SDL_AppResult result = _loop.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Success);
    }

    [Test]
    public void IterateShouldNotDrawOnceTheGameExits()
    {
        _game.Object.Exit();

        _ = _loop.Iterate();

        _game.Draw(Any(), Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldNotRunAFixedStepBeforeAStepOfTime()
    {
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz - 1);
        _ = _loop.Iterate();

        _game.FixedUpdate(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldRunOneFixedStepPerStepOfTime()
    {
        _clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.FixedUpdate(Any()).WasCalled(Times.Exactly(2));
    }

    [Test]
    public void IterateShouldUpdateOncePerFrame()
    {
        _clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public async Task IterateShouldRunTheFixedStepsThenUpdateThenDraw()
    {
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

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
        _clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.FixedUpdate(static time => time.Tick == 2).WasCalled(Times.Once);
    }

    [Test]
    public async Task IterateShouldGiveTheFrameTimeToUpdate()
    {
        Arg<GameTime> time = Any<GameTime>();
        _game.Update(time);

        _clock.Advance(SteppedClock.TicksPerFrameAt144Hz);
        _ = _loop.Iterate();

        await time.Latest.Delta.Should().BeEqualTo(1f / 144);
    }

    [Test]
    public async Task IterateShouldGiveTheAlphaToDraw()
    {
        Arg<Frame> frame = Any<Frame>();
        _game.Draw(Any(), frame);

        _clock.Advance(SteppedClock.TicksPerStepAt60Hz + (SteppedClock.TicksPerStepAt60Hz / 2));
        _ = _loop.Iterate();

        await frame.Latest.Alpha.Should().BeEqualTo(0.5f);
    }

    [Test]
    public async Task IterateShouldGiveTheTimeOfUpdateToDraw()
    {
        Arg<GameTime> time = Any<GameTime>();
        Arg<Frame> frame = Any<Frame>();
        _game.Update(time);
        _game.Draw(Any(), frame);

        _clock.Advance(SteppedClock.TicksPerFrameAt144Hz);
        _ = _loop.Iterate();

        await frame.Latest.Time.Should().BeEqualTo(time.Latest);
    }

    [Test]
    public void IterateShouldNotRunAStepWhileTheClockIsFrozen()
    {
        _game.Object.Clock.Freeze(TimeSpan.FromSeconds(1));

        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.FixedUpdate(Any()).WasNeverCalled();
    }

    [Test]
    public async Task IterateShouldGiveTheRealTimeToUpdateWhileTheClockIsFrozen()
    {
        Arg<GameTime> time = Any<GameTime>();
        _game.Update(time);
        _game.Object.Clock.Freeze(TimeSpan.FromSeconds(1));

        _clock.Advance(SteppedClock.TicksPerFrameAt144Hz);
        _ = _loop.Iterate();

        await (time.Latest.Delta, time.Latest.Real.Delta).Should().BeEqualTo((0f, 1f / 144));
    }

    [Test]
    public void IterateShouldNotUpdateOnceTheGameExits()
    {
        _game.Object.Exit();

        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void DispatchShouldPassTheEventToOnEvent()
    {
        Event e = new(new KeyPressed(Scancode.Space));

        _loop.Dispatch(in e);

        _game.OnEvent(received => received is KeyPressed { Code: Scancode.Space }).WasCalled(Times.Once);
    }

    [Test]
    public async Task DispatchShouldExitTheGameOnQuitRequested()
    {
        Event e = new(new QuitRequested());

        _loop.Dispatch(in e);

        await _game.Object.ExitRequested.Should().BeTrue();
    }

    [Test]
    public async Task DispatchShouldCallOnEventBeforeExitingOnQuitRequested()
    {
        bool exitRequestedInOnEvent = true;
        _game.OnEvent(Any()).Callback(() => exitRequestedInOnEvent = _game.Object.ExitRequested);

        Event e = new(new QuitRequested());

        _loop.Dispatch(in e);

        await exitRequestedInOnEvent.Should().BeFalse();
    }

    [Test]
    public async Task DispatchShouldNotExitTheGameOnAnotherEvent()
    {
        Event e = new(new KeyPressed(Scancode.Escape));

        _loop.Dispatch(in e);

        await _game.Object.ExitRequested.Should().BeFalse();
    }

    [Test]
    public void DispatchShouldAskTheGameOnQuitRequested()
    {
        Event e = new(new QuitRequested());

        _loop.Dispatch(in e);

        _game.OnQuitRequested().WasCalled(Times.Once);
    }

    [Test]
    public async Task DispatchShouldKeepTheGameRunningWhenItRefusesToQuit()
    {
        _game.OnQuitRequested().Callback(static () => { });

        Event e = new(new QuitRequested());

        _loop.Dispatch(in e);

        await _game.Object.ExitRequested.Should().BeFalse();
    }

    [Test]
    public async Task DispatchShouldCallOnEventBeforeOnQuitRequested()
    {
        bool onEventCalled = false;
        bool onEventCalledFirst = false;
        _game.OnEvent(Any()).Callback(() => onEventCalled = true);
        _game.OnQuitRequested().Callback(() => onEventCalledFirst = onEventCalled);

        Event e = new(new QuitRequested());

        _loop.Dispatch(in e);

        await onEventCalledFirst.Should().BeTrue();
    }

    [Test]
    public void IterateShouldNotUpdateWhileTheWindowIsMinimized()
    {
        Event minimized = new(new WindowMinimized());

        _loop.Dispatch(in minimized);
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldNotDrawWhileTheWindowIsMinimized()
    {
        Event minimized = new(new WindowMinimized());

        _loop.Dispatch(in minimized);
        _ = _loop.Iterate();

        _game.Draw(Any(), Any()).WasNeverCalled();
    }

    [Test]
    public async Task IterateShouldContinueWhileTheWindowIsMinimized()
    {
        Event minimized = new(new WindowMinimized());

        _loop.Dispatch(in minimized);
        SDL_AppResult result = _loop.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Continue);
    }

    [Test]
    public async Task IterateShouldSucceedWhenTheGameExitsWhileMinimized()
    {
        Event minimized = new(new WindowMinimized());

        _loop.Dispatch(in minimized);
        _game.Object.Exit();
        SDL_AppResult result = _loop.Iterate();

        await result.Should().BeEqualTo(SDL_AppResult.Success);
    }

    [Test]
    public void IterateShouldUpdateOnceTheWindowIsRestored()
    {
        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());

        _loop.Dispatch(in minimized);
        _loop.Dispatch(in restored);
        _ = _loop.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public async Task IterateShouldForgetAPressMadeBeforeTheWindowWasMinimized()
    {
        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());
        bool pressed = true;
        _game.Update(Any()).Callback(() => pressed = _game.Object.Keyboard.WasPressed(Scancode.Space));

        _loop.Receive(in _spaceDown);
        _loop.Dispatch(in minimized);
        _loop.Dispatch(in restored);
        _ = _loop.Iterate();

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task IterateShouldKeepAReleaseMadeBeforeTheWindowWasMinimized()
    {
        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());
        bool released = false;
        _game.Update(Any()).Callback(() => released = _game.Object.Keyboard.WasReleased(Scancode.Space));

        _loop.Receive(in _spaceDown);
        _loop.Receive(in _spaceUp);
        _loop.Dispatch(in minimized);
        _loop.Dispatch(in restored);
        _ = _loop.Iterate();

        await released.Should().BeTrue();
    }

    [Test]
    public void IterateShouldNotCatchUpTheTimeSpentMinimized()
    {
        Event minimized = new(new WindowMinimized());
        Event restored = new(new WindowRestored());

        _loop.Dispatch(in minimized);
        _clock.Advance(10 * SteppedClock.Frequency);
        _loop.Dispatch(in restored);
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.FixedUpdate(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void DispatchShouldPassWindowMinimizedToOnEvent()
    {
        Event minimized = new(new WindowMinimized());

        _loop.Dispatch(in minimized);

        _game.OnEvent(static received => received is WindowMinimized).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldDispatchAnEventThatHasACase()
    {
        SDL_Event native = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Escape, 0));

        _loop.Receive(in native);

        _game.OnEvent(received => received is KeyPressed { Code: Scancode.Escape }).WasCalled(Times.Once);
    }

    [Test]
    public async Task ReceiveShouldLeaveThePixelDensityToTheScalingWhenTheWindowIsResized()
    {
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(new SDL_WindowEvent(SDL_EventType.WindowResized, 1280, 720));

        _loop.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(Vector2.One);
    }

    [Test]
    public void ReceiveShouldGiveAMouseMotionToTheGame()
    {
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_game.Object.Window), 320f, 180f));

        _loop.Receive(in native);

        _game.OnEvent(static received => received is MouseMoved).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldGiveThePixelDensityOfTheWindow()
    {
        SDL_Event native = new(SDL_EventType.WindowDisplayScaleChanged);
        WindowPixelDensityChanged expected = new(_game.Object.Window.PixelDensity);

        _loop.Receive(in native);

        _game.OnEvent(received => received is WindowPixelDensityChanged changed && changed == expected).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldGiveARemovedScreenToTheGame()
    {
        Display screen = Display.Primary;
        SDL_Event native = new(new SDL_DisplayEvent(SDL_EventType.DisplayRemoved, screen.Id));

        _loop.Receive(in native);

        _game.OnEvent(received => received is DisplayRemoved { Display: var removed } && removed == screen).WasCalled(Times.Once);
    }

    [Test]
    public async Task ReceiveShouldApplyTheLimitsOfTheWindowAgainWhenTheScaleChanges()
    {
        _game.Object.Window.MaximumSize = new SizeI(1920, 1080);
        SizeI limit = SDLVideo.MaximumSizeOf(_game.Object.Window);
        SDL_Event native = new(SDL_EventType.WindowDisplayScaleChanged);

        SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowMaximumSize(_game.Object.Window.Handle, 0, 0)));
        _loop.Receive(in native);

        await SDLVideo.MaximumSizeOf(_game.Object.Window).Should().BeEqualTo(limit);
    }

    [Test]
    public async Task ReceiveShouldForgetTheNameOfARemovedScreen()
    {
        Display screen = Display.Primary;
        _ = screen.Name;
        SDL_Event native = new(new SDL_DisplayEvent(SDL_EventType.DisplayRemoved, screen.Id));

        _loop.Receive(in native);

        await Display.Forget(screen).Should().BeFalse();
    }

    [Test]
    public async Task ReceiveShouldThrowWhenTheGraphicsCardIsLost()
    {
        SDL_Event native = new(SDL_EventType.RenderDeviceLost);

        await Assert.That(() => _loop.Receive(in native))
                    .ThrowsExactly<PlatformException>();
    }

    [Test]
    public async Task DispatchShouldUpdateTheKeyboardBeforeOnEvent()
    {
        bool downInOnEvent = false;
        _game.OnEvent(Any()).Callback(() => downInOnEvent = _game.Object.Keyboard.IsDown(Scancode.Space));
        Event e = new(new KeyPressed(Scancode.Space));

        _loop.Dispatch(in e);

        await downInOnEvent.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldLetUpdateSeeAPressShorterThanAFrame()
    {
        bool pressed = false;
        _game.Update(Any()).Callback(() => pressed = _game.Object.Keyboard.WasPressed(Scancode.Space));

        _loop.Receive(in _spaceDown);
        _loop.Receive(in _spaceUp);
        _ = _loop.Iterate();

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldLetAFixedStepSeeAPressShorterThanAFrame()
    {
        bool pressed = false;
        _game.FixedUpdate(Any()).Callback(() => pressed = _game.Object.Keyboard.WasPressed(Scancode.Space));

        _loop.Receive(in _spaceDown);
        _loop.Receive(in _spaceUp);
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task IterateShouldForgetAPressOnceItsFrameEnds()
    {
        bool pressed = true;
        _game.Update(Any()).Callback(() => pressed = _game.Object.Keyboard.WasPressed(Scancode.Space));
        Event e = new(new KeyPressed(Scancode.Space));

        _loop.Dispatch(in e);
        _ = _loop.Iterate();
        _ = _loop.Iterate();

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task IterateShouldLetOnlyOneFixedStepSeeAPress()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);
        Event e = new(new KeyPressed(Scancode.Space));

        _loop.Dispatch(in e);
        _clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldKeepAPressForTheNextFixedStepThroughAFrameWithoutOne()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);
        Event e = new(new KeyPressed(Scancode.Space));

        _loop.Dispatch(in e);
        _ = _loop.Iterate();
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldForgetAPressMadeWhileTheClockIsStopped()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);
        Event e = new(new KeyPressed(Scancode.Space));

        _game.Object.Clock.Speed = 0f;
        _loop.Dispatch(in e);
        _ = _loop.Iterate();
        _game.Object.Clock.Speed = 1f;
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(0);
    }

    [Test]
    public async Task IterateShouldForgetThePressThatLetsTheClockGo()
    {
        int stepsWithPress = 0;
        _game.Update(Any()).Callback(() => _game.Object.Clock.Speed = 1f);
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);
        Event e = new(new KeyPressed(Scancode.Space));

        _game.Object.Clock.Speed = 0f;
        _loop.Dispatch(in e);
        _ = _loop.Iterate();
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(0);
    }

    [Test]
    public async Task IterateShouldLetAFixedStepSeeAPressMadeAfterTheClockWasStopped()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);
        Event e = new(new KeyPressed(Scancode.Space));

        _game.Object.Clock.Speed = 0f;
        _ = _loop.Iterate();
        _game.Object.Clock.Speed = 1f;
        _loop.Dispatch(in e);
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldKeepAPressMadeDuringAFreezeForTheNextFixedStep()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _game.Object.Keyboard.WasPressed(Scancode.Space) ? 1 : 0);
        Event e = new(new KeyPressed(Scancode.Space));

        _game.Object.Clock.Freeze(TimeSpan.FromMilliseconds(5));
        _loop.Dispatch(in e);
        _ = _loop.Iterate();
        _clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldForgetAClickOnceItsFrameEnds()
    {
        bool pressed = true;
        _game.Update(Any()).Callback(() => pressed = _game.Object.Mouse.WasPressed(MouseButton.Left));
        Event e = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));

        _loop.Dispatch(in e);
        _ = _loop.Iterate();
        _ = _loop.Iterate();

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task IterateShouldLetOnlyOneFixedStepSeeAClick()
    {
        int stepsWithClick = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithClick += _game.Object.Mouse.WasPressed(MouseButton.Left) ? 1 : 0);
        Event e = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));

        _loop.Dispatch(in e);
        _clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        await stepsWithClick.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldForgetAClickMadeWhileTheClockIsStopped()
    {
        int stepsWithClick = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithClick += _game.Object.Mouse.WasPressed(MouseButton.Left) ? 1 : 0);
        Event e = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));

        _game.Object.Clock.Speed = 0f;
        _loop.Dispatch(in e);
        _ = _loop.Iterate();
        _game.Object.Clock.Speed = 1f;
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        await stepsWithClick.Should().BeZero();
    }

    [Test]
    public async Task DispatchShouldReleaseTheButtonsOfTheMouseWhenTheWindowLosesFocus()
    {
        Event pressed = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));
        Event focusLost = new(new WindowFocusLost());

        _loop.Dispatch(in pressed);
        _loop.Dispatch(in focusLost);

        await _game.Object.Mouse.IsDown(MouseButton.Left).Should().BeFalse();
    }

    [Test]
    public void DispatchShouldSendAReleaseForEachButtonHeldWhenTheWindowLosesFocus()
    {
        Event left = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));
        Event right = new(new MouseButtonPressed(MouseButton.Right, Point.Zero, 1));
        Event focusLost = new(new WindowFocusLost());

        _loop.Dispatch(in left);
        _loop.Dispatch(in right);
        _loop.Dispatch(in focusLost);

        _game.OnEvent(static received => received is MouseButtonReleased).WasCalled(Times.Exactly(2));
    }

    [Test]
    public async Task DispatchShouldSendTheReleaseBeforeTheLossOfFocus()
    {
        Event pressed = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));
        Event focusLost = new(new WindowFocusLost());

        _loop.Dispatch(in pressed);
        _loop.Dispatch(in focusLost);

        await Assert.That(() => Mock.VerifyInOrder(() =>
        {
            _game.OnEvent(static received => received is MouseButtonReleased).WasCalled();
            _game.OnEvent(static received => received is WindowFocusLost).WasCalled();
        })).ThrowsNothing();
    }

    [Test]
    public void DispatchShouldDropAReleaseOfAButtonThatIsNotHeld()
    {
        Event released = new(new MouseButtonReleased(MouseButton.Left, Point.Zero));

        _loop.Dispatch(in released);

        _game.OnEvent(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldNotUpdateWhileTheWindowIsHidden()
    {
        Event hidden = new(new WindowHidden());

        _loop.Dispatch(in hidden);
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldUpdateOnceTheWindowIsShown()
    {
        Event hidden = new(new WindowHidden());
        Event shown = new(new WindowShown());
        _loop.Dispatch(in hidden);

        _loop.Dispatch(in shown);
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void IterateShouldUpdateWhileTheGameHidesItsWindow()
    {
        _game.Object.Window.Hide();

        SDLEvents.Dispatch(_loop);
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void IterateShouldPauseWhenTheSystemHidesAWindowTheGameShowedAgain()
    {
        Event hidden = new(new WindowHidden());
        _game.Object.Window.Hide();
        _game.Object.Window.Show();

        _loop.Dispatch(in hidden);
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void IterateShouldStayPausedWhenTheWindowIsRestoredWhileHidden()
    {
        Event minimized = new(new WindowMinimized());
        Event hidden = new(new WindowHidden());
        Event restored = new(new WindowRestored());
        _loop.Dispatch(in minimized);
        _loop.Dispatch(in hidden);

        _loop.Dispatch(in restored);
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void DispatchShouldPassWindowHiddenToOnEvent()
    {
        Event hidden = new(new WindowHidden());

        _loop.Dispatch(in hidden);

        _game.OnEvent(static received => received is WindowHidden).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldPauseTheGameWhenTheWindowIsOccluded()
    {
        _loop.Receive(in _windowOccluded);
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }

    [Test]
    public void ReceiveShouldResumeTheGameWhenTheWindowIsExposed()
    {
        _loop.Receive(in _windowOccluded);

        _loop.Receive(in _windowExposed);
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.Update(Any()).WasCalled(Times.Once);
    }

    [Test]
    public void ReceiveShouldStayPausedWhenAMinimizedWindowIsExposed()
    {
        Event minimized = new(new WindowMinimized());
        _loop.Dispatch(in minimized);

        _loop.Receive(in _windowExposed);
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        _game.Update(Any()).WasNeverCalled();
    }
}
