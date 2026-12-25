// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Allocations.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class KhaosEngineAllocationTests : IDisposable
{
    private const byte LeftButton = 1;

    private static readonly SDL_Event _displayRemoved = new(new SDL_DisplayEvent(SDL_EventType.DisplayRemoved, 7));
    private static readonly SDL_Event _keyDown = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Space, 0));
    private static readonly SDL_Event _resized = new(new SDL_WindowEvent(SDL_EventType.WindowResized, 640, 360));
    private static readonly SDL_Event _scaleChanged = new(SDL_EventType.WindowDisplayScaleChanged);
    private static readonly SDL_Event _windowHidden = new(SDL_EventType.WindowHidden);
    private static readonly SDL_Event _windowOccluded = new(SDL_EventType.WindowOccluded);

    private readonly SteppedClock _clock = new();

    private readonly KhaosEngine _engine;
    private readonly SpyGame _game = new();

    public KhaosEngineAllocationTests()
    {
        _engine = TestEngine.Start(_game, _clock);
    }

    public void Dispose() => _engine.Dispose();

    [Test]
    public async Task DispatchShouldNotAllocate()
    {
        Event e = new(new KeyPressed(Scancode.Space));

        long allocated = Allocated.By((_engine, e), static state => state._engine.Dispatch(in state.e));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task IterateShouldNotAllocate()
    {
        long allocated = Allocated.By(_engine, static engine => engine.Iterate());

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task IterateShouldNotAllocateWithFixedSteps()
    {
        long allocated = Allocated.By((_engine, _clock), static state =>
        {
            state._clock.Advance(4 * SteppedClock.TicksPerStepAt60Hz);
            state._engine.Iterate();
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task IterateShouldNotAllocateWhenTheGameUsesItsClock()
    {
        long allocated = Allocated.By((_engine, _clock, _game), static state =>
        {
            state._game.Clock.Speed = 0.3f;
            state._game.Clock.Freeze(TimeSpan.FromSeconds(0.01));
            state._clock.Advance(4 * SteppedClock.TicksPerStepAt60Hz);
            state._engine.Iterate();
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ReceiveShouldNotAllocateForAKey()
    {
        long allocated = Allocated.By(_engine, static engine => engine.Receive(in _keyDown));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ReceiveShouldNotAllocateForAResize()
    {
        long allocated = Allocated.By(_engine, static engine => engine.Receive(in _resized));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ReceiveShouldNotAllocateForAPixelDensityChange()
    {
        long allocated = Allocated.By(_engine, static engine => engine.Receive(in _scaleChanged));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ReceiveShouldNotAllocateForARemovedScreen()
    {
        long allocated = Allocated.By(_engine, static engine => engine.Receive(in _displayRemoved));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ReceiveShouldNotAllocateForAMouseMotion()
    {
        SDL_Event moved = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_engine.Window), 320f, 180f));

        long allocated = Allocated.By((_engine, moved), static state => state._engine.Receive(in state.moved));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ReceiveShouldNotAllocateForAMouseButton()
    {
        SDL_Event pressed = new(new SDL_MouseButtonEvent(SDL_EventType.MouseButtonDown, SDLVideo.IdOf(_engine.Window), LeftButton, 1, 320f, 180f));

        long allocated = Allocated.By((_engine, pressed), static state => state._engine.Receive(in state.pressed));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ReceiveShouldNotAllocateForAMouseWheel()
    {
        SDL_Event scrolled = new(new SDL_MouseWheelEvent(SDLVideo.IdOf(_engine.Window), 0f, 1f, 320f, 180f));

        long allocated = Allocated.By((_engine, scrolled), static state => state._engine.Receive(in state.scrolled));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DispatchShouldNotAllocateWhenTheWindowLosesFocusWithAButtonHeld()
    {
        Event pressed = new(new MouseButtonPressed(MouseButton.Left, Point.Zero, 1));
        Event focusLost = new(new WindowFocusLost());

        long allocated = Allocated.By((_engine, pressed, focusLost), static state =>
        {
            state._engine.Dispatch(in state.pressed);
            state._engine.Dispatch(in state.focusLost);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ReceiveShouldNotAllocateForAHiddenWindow()
    {
        long allocated = Allocated.By(_engine, static engine => engine.Receive(in _windowHidden));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ReceiveShouldNotAllocateForAnOccludedWindow()
    {
        long allocated = Allocated.By(_engine, static engine => engine.Receive(in _windowOccluded));

        await allocated.Should().BeZero();
    }
}
