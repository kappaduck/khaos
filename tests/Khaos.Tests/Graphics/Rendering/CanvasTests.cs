// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Tests.Graphics.Rendering;

[NotInParallel(Sequential.Engine)]
internal sealed class CanvasTests : IDisposable
{
    private readonly SizeI _gameSize = new(320, 180);
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Canvas _canvas;
    private readonly Renderer _renderer;

    public CanvasTests()
    {
        _window.Open(null, _options);

        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);
        _canvas = new Canvas(_renderer);
    }

    public void Dispose()
    {
        _renderer.Dispose();
        _window.Close();

        _session.Dispose();
    }

    [Test]
    public async Task ClearShouldFillTheWindowWithTheColor()
    {
        _canvas.Clear(Color.Teal);

        await SDLRender.ReadPixel(_renderer, 0, 0).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 639, 359).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task ClearShouldReplaceThePreviousColor()
    {
        _canvas.Clear(Color.Crimson);
        _canvas.Clear(Color.DarkSlateGray);

        await SDLRender.ReadPixel(_renderer, 320, 180).Should().BeEqualTo(Color.DarkSlateGray);
    }

    [Test]
    public async Task ClearShouldThrowOnceTheRendererIsDisposed()
    {
        _renderer.Dispose();

        await Assert.That(() => _canvas.Clear(Color.Black))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game has exited, so it cannot draw anymore.");
    }

    [Test]
    public async Task DrawShouldHandItselfToTheDrawable()
    {
        Flag flag = new();

        _canvas.Draw(flag);

        await flag.DrawnOn.Should().BeSameReferenceAs(_canvas);
    }

    [Test]
    public async Task DrawShouldLetTheDrawableDrawSeveralThings()
    {
        _canvas.Clear(Color.Black);

        _canvas.Draw(new Flag());

        await SDLRender.ReadPixel(_renderer, 12, 12).Should().BeEqualTo(Color.Crimson);
        await SDLRender.ReadPixel(_renderer, 12, 40).Should().BeEqualTo(Color.White);
    }

    [Test]
    public async Task DrawShouldRejectAMissingDrawable()
    {
        await Assert.That(() => _canvas.Draw(null!))
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    [OffscreenOnly]
    public async Task ClearShouldPaintTheBarsBlack()
    {
        _window.Size = new SizeI(640, 480);
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);

        _canvas.Clear(Color.Teal);

        await SDLRender.ReadPixel(_renderer, 0, 0).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 639, 479).Should().BeEqualTo(Color.Black);
    }

    [Test]
    [OffscreenOnly]
    public async Task ClearShouldFillTheGameBetweenTheBars()
    {
        _window.Size = new SizeI(640, 480);
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);

        _canvas.Clear(Color.Teal);

        await SDLRender.ReadPixel(_renderer, 0, 60).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 639, 419).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    [OffscreenOnly]
    public async Task ClearShouldPaintTheBarsWithTheLetterboxColor()
    {
        _window.Size = new SizeI(640, 480);

        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.MidnightBlue);

        _canvas.Clear(Color.Teal);

        await SDLRender.ReadPixel(_renderer, 0, 0).Should().BeEqualTo(Color.MidnightBlue);
    }

    [Test]
    [OffscreenOnly]
    public async Task ClearShouldPaintTheBarsOnceTheWindowLosesTheProportionsOfTheGame()
    {
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);
        _window.Size = new SizeI(640, 480);

        _renderer.UpdateScale(1f);

        _canvas.Clear(Color.Teal);

        await SDLRender.ReadPixel(_renderer, 0, 0).Should().BeEqualTo(Color.Black);
    }

    [Test]
    [OffscreenOnly]
    public async Task ClearShouldReplaceWhatIsBehindWithATranslucentColor()
    {
        _window.Size = new SizeI(640, 480);
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);

        _canvas.Clear(Color.Crimson);

        _canvas.Clear(new Color(0, 128, 128, 128));

        await SDLRender.ReadPixel(_renderer, 320, 240).R.Should().BeEqualTo((byte)0);
    }

    [Test]
    [OffscreenOnly]
    public async Task ClearShouldKeepMixingTranslucentColorsAfterTheBars()
    {
        _window.Size = new SizeI(640, 480);
        _renderer.UseGameSize(_gameSize, Scaling.Letterbox, Color.Black);

        _canvas.Clear(Color.Teal);

        await SDLRender.ReadDrawBlendMode(_renderer).Should().BeEqualTo(SDL_BlendMode.Blend);
    }

    [Test]
    public async Task ClearShouldThrowFromAnotherThread()
    {
        await Assert.That(() => OtherThread.Call(() => _canvas.Clear(Color.Black)))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }

    private sealed class Flag : IDrawable
    {
        internal Canvas? DrawnOn { get; private set; }

        public void Draw(Canvas canvas)
        {
            DrawnOn = canvas;

            canvas.Fill(new Rect(10f, 10f, 30f, 20f), Color.Crimson);
            canvas.Fill(new Rect(10f, 30f, 30f, 20f), Color.White);
        }
    }
}
