// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Tests.Events;

[NotInParallel(Sequential.Engine)]
internal sealed class NativeEventReaderTests : IDisposable
{
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();
    private readonly Renderer _renderer;

    public NativeEventReaderTests()
    {
        _window.Open(null, _options);

        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);
    }

    public void Dispose()
    {
        _renderer.Dispose();
        _window.Close();

        _session.Dispose();
    }

    [Test]
    public async Task TryReadShouldReadAnEventThatHasACase()
    {
        NativeEventReader reader = new(_window, _renderer);
        SDL_Event native = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Escape, 0));

        _ = reader.TryRead(in native, out Event e);

        await (e is KeyPressed { Code: Scancode.Escape }).Should().BeTrue();
    }

    [Test]
    public async Task TryReadShouldIgnoreAKeyRepeat()
    {
        NativeEventReader reader = new(_window, _renderer);
        SDL_Event native = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Escape, 1));

        bool read = reader.TryRead(in native, out _);

        await read.Should().BeFalse();
    }

    [Test]
    public async Task TryReadShouldIgnoreATypeWithoutACase()
    {
        NativeEventReader reader = new(_window, _renderer);
        SDL_Event native = new(SDL_EventType.WindowPixelSizeChanged);

        bool read = reader.TryRead(in native, out _);

        await read.Should().BeFalse();
    }

    [Test]
    public async Task TryReadShouldGiveTheSizeOfAResizeInLogicalUnits()
    {
        NativeEventReader reader = new(_window, _renderer);

        SDL_Event native = new(new SDL_WindowEvent(SDL_EventType.WindowResized, 640, 360));
        SizeI expected = WindowScale.ToLogical(new SizeI(640, 360), _window.ContentScale);

        _ = reader.TryRead(in native, out Event e);

        await (e is WindowResized { Size: var size } && size == expected).Should().BeTrue();
    }

    [Test]
    [OffscreenOnly]
    public async Task TryReadShouldGiveAMousePositionInTheSizeOfTheGame()
    {
        _renderer.UseGameSize(new SizeI(320, 180), Scaling.Letterbox, Color.Black);

        NativeEventReader reader = new(_window, _renderer);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_window), 320f, 180f));

        _ = reader.TryRead(in native, out Event e);

        await (e is MouseMoved { Position: var position } && position == new Point(160f, 90f)).Should().BeTrue();
    }

    [Test]
    [OffscreenOnly]
    public async Task TryReadShouldLeaveTheNativeEventAsItIs()
    {
        _renderer.UseGameSize(new SizeI(320, 180), Scaling.Letterbox, Color.Black);

        NativeEventReader reader = new(_window, _renderer);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_window), 320f, 180f));

        _ = reader.TryRead(in native, out _);

        await new Point(native.Motion.X, native.Motion.Y).Should().BeEqualTo(new Point(320f, 180f));
    }
}
