// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameLoopStartTests : IDisposable
{
    private const string Category = "KappaDuck.Khaos.Hosting";

    private static readonly SDL_Event _windowOccluded = new(SDL_EventType.WindowOccluded);

    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);

    public void Dispose() => GameMetadata.Clear();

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
    public void StartShouldStartTheClockAfterInitialize()
    {
        SteppedClock clock = new();
        _game.Initialize().Callback(() => clock.Advance(SteppedClock.Frequency));

        using RunningLoop loop = TestEngine.Start(_game, clock);

        _ = loop.Iterate();

        _game.FixedUpdate(Any()).WasNeverCalled();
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
