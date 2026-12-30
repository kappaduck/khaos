// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameLoopPixelDensityTests : IDisposable
{
    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly RunningLoop _loop;

    public GameLoopPixelDensityTests()
    {
        _loop = TestEngine.Start(_game, new GraphicsOptions { VSync = VSync.Disabled, Scaling = Scaling.Disabled });
    }

    public void Dispose()
    {
        _loop.Dispose();
        GameMetadata.Clear();
    }

    [Test]
    public async Task ReceiveShouldFollowThePixelDensityWhenTheWindowIsResized()
    {
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(new SDL_WindowEvent(SDL_EventType.WindowResized, 1280, 720));

        _loop.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(_game.Object.Window.PixelDensity));
    }

    [Test]
    public async Task ReceiveShouldFollowThePixelDensityWhenThePixelSizeChanges()
    {
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(SDL_EventType.WindowPixelSizeChanged);

        _loop.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(_game.Object.Window.PixelDensity));
    }

    [Test]
    public async Task ReceiveShouldFollowThePixelDensityWhenTheDisplayScaleChanges()
    {
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(SDL_EventType.WindowDisplayScaleChanged);

        _loop.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(_game.Object.Window.PixelDensity));
    }

    [Test]
    public async Task ReceiveShouldKeepTheScaleForAnEventThatDoesNotChangeIt()
    {
        SDLRender.WriteScale(_game.Object.Window, 3f);
        SDL_Event native = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Escape, 0));

        _loop.Receive(in native);

        await SDLRender.ReadScale(_game.Object.Window).Should().BeEqualTo(new Vector2(3f));
    }
}
