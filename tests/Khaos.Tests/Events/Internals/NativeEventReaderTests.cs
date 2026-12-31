// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Tests.Events.Internals;

[NotInParallel(Sequential.Engine)]
internal sealed class NativeEventReaderTests : IDisposable
{
    private readonly TestGraphics _graphics = new();

    private readonly NativeEventReader _reader;
    private readonly Renderer _renderer;
    private readonly Window _window;

    public NativeEventReaderTests()
    {
        _renderer = _graphics.Renderer;
        _window = _graphics.Window;
        _reader = new NativeEventReader(_window, _renderer, new GamepadSeats());
    }

    public void Dispose() => _graphics.Dispose();

    [Test]
    public async Task TryReadShouldReadAnEventThatHasACase()
    {
        SDL_Event native = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Escape, 0));

        _ = _reader.TryRead(in native, out Event e);

        await (e is KeyPressed { Code: Scancode.Escape }).Should().BeTrue();
    }

    [Test]
    public async Task TryReadShouldIgnoreAKeyRepeat()
    {
        SDL_Event native = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Escape, 1));

        bool read = _reader.TryRead(in native, out _);

        await read.Should().BeFalse();
    }

    [Test]
    public async Task TryReadShouldIgnoreATypeWithoutACase()
    {
        SDL_Event native = new(SDL_EventType.WindowPixelSizeChanged);

        bool read = _reader.TryRead(in native, out _);

        await read.Should().BeFalse();
    }

    [Test]
    public async Task TryReadShouldGiveTheSizeOfAResizeInLogicalUnits()
    {
        SDL_Event native = new(new SDL_WindowEvent(SDL_EventType.WindowResized, 640, 360));
        SizeI expected = WindowScale.ToLogical(new SizeI(640, 360), _window.ContentScale);

        _ = _reader.TryRead(in native, out Event e);

        await (e is WindowResized { Size: var size } && size == expected).Should().BeTrue();
    }

    [Test]
    [OffscreenOnly]
    public async Task TryReadShouldGiveAMousePositionInTheSizeOfTheGame()
    {
        _renderer.UseGameSize(new SizeI(320, 180), Scaling.Letterbox, Color.Black);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_window), 320f, 180f));

        _ = _reader.TryRead(in native, out Event e);

        await (e is MouseMoved { Position: var position } && position == new Point(160f, 90f)).Should().BeTrue();
    }

    [Test]
    [OffscreenOnly]
    public async Task TryReadShouldLeaveTheNativeEventAsItIs()
    {
        _renderer.UseGameSize(new SizeI(320, 180), Scaling.Letterbox, Color.Black);
        SDL_Event native = new(new SDL_MouseMotionEvent(SDLVideo.IdOf(_window), 320f, 180f));

        _ = _reader.TryRead(in native, out _);

        await new Point(native.Motion.X, native.Motion.Y).Should().BeEqualTo(new Point(320f, 180f));
    }
}
