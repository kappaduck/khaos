// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameRunnerTests
{
    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);

    public GameRunnerTests()
    {
        _game.Draw(Any(), Any()).Callback(_game.Object.Exit);
    }

    [Test]
    public async Task RunShouldReturnZeroWhenTheGameExits()
    {
        int exitCode = TestEngine.Run(_game);

        await exitCode.Should().BeZero();
    }

    [Test]
    public void RunShouldStopDrawingOnceTheGameExits()
    {
        Mock<Game2D> game = Game2D.Mock(1280, 720);
        int draws = 0;

        game.Draw(Any(), Any()).Callback(() =>
        {
            draws++;

            if (draws == 3)
                game.Object.Exit();
        });

        TestEngine.Run(game);

        game.Draw(Any(), Any()).WasCalled(Times.Exactly(3));
    }

    [Test]
    public async Task RunShouldCallInitializeBeforeTheFirstDraw()
    {
        TestEngine.Run(_game);

        await Assert.That(() => Mock.VerifyInOrder(() =>
        {
            _game.Initialize().WasCalled();
            _game.Draw(Any(), Any()).WasCalled();
        })).ThrowsNothing();
    }

    [Test]
    public async Task RunShouldCallShutdownAfterTheLastDraw()
    {
        TestEngine.Run(_game);

        await Assert.That(() => Mock.VerifyInOrder(() =>
        {
            _game.Draw(Any(), Any()).WasCalled();
            _game.Shutdown().WasCalled();
        })).ThrowsNothing();
    }

    [Test]
    public async Task RunShouldRethrowTheExceptionThrownInShutdown()
    {
        InvalidOperationException thrown = new("The save file is locked.");
        _game.Shutdown().Throws(thrown);

        InvalidOperationException rethrown = Assert.ThrowsExactly<InvalidOperationException>(() => TestEngine.Run(_game));

        await rethrown.Should().BeSameReferenceAs(thrown);
    }

    [Test]
    public async Task RunShouldRethrowTheExceptionThrownInDraw()
    {
        InvalidOperationException thrown = new("The duck fell off the map.");

        _game.Draw(Any(), Any()).Throws(thrown);

        InvalidOperationException rethrown = Assert.ThrowsExactly<InvalidOperationException>(() => TestEngine.Run(_game));

        await rethrown.Should().BeSameReferenceAs(thrown);
    }

    [Test]
    public async Task RunShouldKeepTheStackTraceOfTheExceptionThrownInDraw()
    {
        _game.Draw(Any(), Any()).Callback(FallOffMap);

        InvalidOperationException rethrown = Assert.ThrowsExactly<InvalidOperationException>(() => TestEngine.Run(_game));

        await rethrown.StackTrace.Should().Contain(nameof(FallOffMap));
    }

    [Test]
    public async Task RunShouldRethrowTheExceptionThrownInInitialize()
    {
        InvalidOperationException thrown = new("The level file is missing.");
        _game.Initialize().Throws(thrown);

        InvalidOperationException rethrown = Assert.ThrowsExactly<InvalidOperationException>(() => TestEngine.Run(_game));

        await rethrown.Should().BeSameReferenceAs(thrown);
    }

    [Test]
    public async Task RunShouldQuitTheEngineWhenTheGameExits()
    {
        TestEngine.Run(_game);

        await SDL3.WasInit(SDL_InitFlags.None).Should().BeEqualTo(SDL_InitFlags.None);
    }

    [Test]
    public async Task RunShouldQuitTheEngineWhenDrawThrows()
    {
        _game.Draw(Any(), Any()).Throws(new InvalidOperationException("The duck fell off the map."));

        _ = Assert.ThrowsExactly<InvalidOperationException>(() => TestEngine.Run(_game));

        await SDL3.WasInit(SDL_InitFlags.None).Should().BeEqualTo(SDL_InitFlags.None);
    }

    [Test]
    public async Task RunShouldQuitTheEngineWhenInitializeThrows()
    {
        _game.Initialize().Throws(new InvalidOperationException("The level file is missing."));

        _ = Assert.ThrowsExactly<InvalidOperationException>(() => TestEngine.Run(_game));

        await SDL3.WasInit(SDL_InitFlags.None).Should().BeEqualTo(SDL_InitFlags.None);
    }

    [Test]
    public async Task RunShouldThrowWhenAGameIsAlreadyRunning()
    {
        _game.Draw(Any(), Any()).Callback(static () => TestEngine.Run(Game2D.Mock(1280, 720)));

        await Assert.That(() => TestEngine.Run(_game))
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task RunShouldThrowWhileAnEngineIsStarted()
    {
        using RunningLoop _ = TestEngine.Start(_game);
        Game2D other = Game2D.Mock(1280, 720);

        await Assert.That(() => TestEngine.Run(other))
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task RunShouldLeaveTheStartedEngineRunningWhenItThrows()
    {
        using RunningLoop loop = TestEngine.Start(Game2D.Mock(1280, 720));
        Game2D other = Game2D.Mock(1280, 720);

        _ = Assert.ThrowsExactly<InvalidOperationException>(() => TestEngine.Run(other));

        SDL_InitFlags started = SDL3.WasInit(SDL_InitFlags.Video);

        await started.Should().BeEqualTo(SDL_InitFlags.Video);
    }

    [Test]
    public async Task RunShouldKeepTheThreadOfTheRunningGameWhenItThrows()
    {
        bool elsewhereIsAllowed = true;

        _game.Draw(Any(), Any()).Callback(() =>
        {
            _ = Assert.ThrowsExactly<InvalidOperationException>(static () => TestEngine.Run(Game2D.Mock(1280, 720)));

            Thread elsewhere = new(() => elsewhereIsAllowed = GameThread.IsCurrent);
            elsewhere.Start();
            elsewhere.Join();

            _game.Object.Exit();
        });

        _ = TestEngine.Run(_game);

        await elsewhereIsAllowed.Should().BeFalse();
    }

    [Test]
    public void RunShouldDisposeTheServicesWhenAGameIsAlreadyRunning()
    {
        using RunningLoop loop = TestEngine.Start(Game2D.Mock(1280, 720));
        IDisposableMock services = IDisposable.Mock();

        EngineArguments arguments = TestEngine.ArgumentsOf(_game) with { Services = services.Object };

        _ = Assert.ThrowsExactly<InvalidOperationException>(() => arguments.ToRunner().Run());

        services.Dispose().WasCalled();
    }

    [Test]
    public void RunShouldDisposeTheServicesWhenTheEngineCannotStart()
    {
        IDisposableMock services = IDisposable.Mock();
        GraphicsOptions notAScaling = new() { VSync = VSync.Disabled, Scaling = (Scaling)99 };

        EngineArguments arguments = TestEngine.ArgumentsOf(_game) with { Graphics = notAScaling, Services = services.Object };

        _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => arguments.ToRunner().Run());

        services.Dispose().WasCalled();
    }

    [Test]
    public void RunShouldDisposeTheServicesWhenInitializeThrows()
    {
        IDisposableMock services = IDisposable.Mock();
        _game.Initialize().Throws(new InvalidOperationException("The level file is missing."));

        EngineArguments arguments = TestEngine.ArgumentsOf(_game) with { Services = services.Object };

        _ = Assert.ThrowsExactly<InvalidOperationException>(() => arguments.ToRunner().Run());

        services.Dispose().WasCalled();
    }

    [Test]
    public void RunShouldDisposeTheServicesWhenTheGameExits()
    {
        IDisposableMock services = IDisposable.Mock();

        EngineArguments arguments = TestEngine.ArgumentsOf(_game) with { Services = services.Object };

        _ = arguments.ToRunner().Run();

        services.Dispose().WasCalled();
    }

    [Test]
    public async Task RunShouldGiveTheNativeLogBackBeforeDisposingTheServices()
    {
        nint outputAtDispose = 0;

        IDisposableMock services = IDisposable.Mock();
        services.Dispose().Callback(() => outputAtDispose = SDLLog.OutputFunction());

        EngineArguments arguments = TestEngine.ArgumentsOf(_game) with { Services = services.Object };

        _ = arguments.ToRunner().Run();

        await outputAtDispose.Should().BeEqualTo(SDLLog.DefaultOutputFunction());
    }

    [Test]
    public void RunShouldPassAPushedKeyToOnEventBeforeTheNextFrame()
    {
        _game.Draw(Any(), Any()).Callback(static () => SDLEvents.PushKeyDown(Scancode.Escape));
        _game.OnEvent(static received => received is KeyPressed { Code: Scancode.Escape }).Callback(_game.Object.Exit);

        TestEngine.Run(_game);

        _game.Draw(Any(), Any()).WasCalled(Times.Once);
    }

    [Test]
    public void RunShouldStopAtTheNextFrameWhenAQuitEventArrives()
    {
        _game.Draw(Any(), Any()).Callback(SDLEvents.PushQuit);

        TestEngine.Run(_game);

        _game.Draw(Any(), Any()).WasCalled(Times.Once);
    }

    private static void FallOffMap() => throw new InvalidOperationException("The duck fell off the map.");
}
