// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameLoopGameSizeTests : IDisposable
{
    private const byte LeftButton = 1;

    private readonly Mock<Game2D> _game = Game2D.Mock("Dig", 320, 180);
    private readonly RunningLoop _loop;

    public GameLoopGameSizeTests()
    {
        _loop = TestEngine.Start(_game, new WindowOptions { Width = 640, Height = 360 });
    }

    public void Dispose()
    {
        _loop.Dispose();
        GameMetadata.Clear();
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveAMouseMotionInTheSizeOfTheGame()
    {
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_game.Object.Window), 320f, 180f, 20f, 10f));

        _loop.Receive(in native);

        _game.OnEvent(static received => received is MouseMoved { Position: var position } && position == new Point(160f, 90f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveTheDeltaOfAMouseMotionInUnitsOfTheGame()
    {
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_game.Object.Window), 320f, 180f, 20f, 10f));

        _loop.Receive(in native);

        _game.OnEvent(static received => received is MouseMoved { Delta: var delta } && delta == new Vector2(10f, 5f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveTheDeltaOfALockedMouseInItsOwnUnits()
    {
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_game.Object.Window), 320f, 180f, 20f, 10f, 3));

        _loop.Receive(in native);

        _game.OnEvent(static received => received is MouseMoved { Delta: var delta } && delta == new Vector2(20f, 10f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveThePositionOfALockedMouseInTheSizeOfTheGame()
    {
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_game.Object.Window), 320f, 180f, 20f, 10f, 3));

        _loop.Receive(in native);

        _game.OnEvent(static received => received is MouseMoved { Position: var position } && position == new Point(160f, 90f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    [Arguments(SDL3.TouchMouseID)]
    [Arguments(SDL3.PenMouseID)]
    public void ReceiveShouldGiveTheDeltaOfAFingerOrAPenInUnitsOfTheGame(uint which)
    {
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_game.Object.Window), 320f, 180f, 20f, 10f, which));

        _loop.Receive(in native);

        _game.OnEvent(static received => received is MouseMoved { Delta: var delta } && delta == new Vector2(10f, 5f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveAMouseButtonInTheSizeOfTheGame()
    {
        SDL_Event native = new(new SDL_MouseButtonEvent(SDL_EventType.MouseButtonDown, SDLVideo.IdOf(_game.Object.Window), LeftButton, 1, 320f, 180f));

        _loop.Receive(in native);

        _game.OnEvent(static received => received is MouseButtonPressed { Position: var position } && position == new Point(160f, 90f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldGiveTheMouseOfAWheelInTheSizeOfTheGame()
    {
        SDL_Event native = new(new SDL_MouseWheelEvent(SDLVideo.IdOf(_game.Object.Window), 0f, 1f, 320f, 180f));

        _loop.Receive(in native);

        _game.OnEvent(static received => received is MouseWheelScrolled { Position: var position } && position == new Point(160f, 90f)).WasCalled(Times.Once);
    }

    [Test]
    [OffscreenOnly]
    public void ReceiveShouldLeaveTheDeltaOfAWheelAsItIs()
    {
        SDL_Event native = new(new SDL_MouseWheelEvent(SDLVideo.IdOf(_game.Object.Window), 0f, 1f, 320f, 180f));

        _loop.Receive(in native);

        _game.OnEvent(static received => received is MouseWheelScrolled { Delta: var delta } && delta == new Vector2(0f, 1f)).WasCalled(Times.Once);
    }
}
