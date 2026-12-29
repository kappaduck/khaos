// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Graphics.Shapes;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Tests.Graphics.Shapes;

[NotInParallel(Sequential.Engine)]
internal sealed class ShapeTextureTests : IDisposable
{
    private readonly CircleShape _circle = new(40f) { Position = new Point(200f, 100f) };
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };
    private readonly RectangleShape _rectangle = new(new Size(80f, 80f)) { Position = new Point(10f, 10f) };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Canvas _canvas;
    private readonly Renderer _renderer;
    private readonly Texture _texture;
    private readonly Texture _white;

    public ShapeTextureTests()
    {
        _window.Open(null, _options);

        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);
        _canvas = new Canvas(_renderer);
        _canvas.Clear(Color.Black);

        _texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.LargeQuadrants);
        _texture.PixelArt = true;
        _white = Texture.Load(_renderer, TestAssets.Root, TestAssets.Opaque);
    }

    public void Dispose()
    {
        _white.Unload();
        _texture.Unload();
        _renderer.Dispose();
        _window.Close();

        _session.Dispose();
    }

    [Test]
    public async Task TextureShouldBeNullByDefault()
    {
        Texture? texture = _rectangle.Texture;

        await texture.Should().BeNull();
    }

    [Test]
    public async Task RegionShouldBeNullByDefault()
    {
        RectI? region = _rectangle.Region;

        await region.Should().BeNull();
    }

    [Test]
    public async Task DrawShouldStretchTheImageToARectangle()
    {
        _rectangle.Texture = _texture;

        _rectangle.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 15, 15).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 85, 15).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 15, 85).Should().BeEqualTo(Color.Blue);
    }

    [Test]
    public async Task DrawShouldCutTheImageToACircle()
    {
        _circle.Texture = _texture;

        _circle.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 185, 85).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 215, 85).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 185, 115).Should().BeEqualTo(Color.Blue);
        await SDLRender.ReadPixel(_renderer, 163, 63).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldCutTheImageToAPolygon()
    {
        PolygonShape triangle = new(new Point(-40f, -40f), new Point(40f, -40f), new Point(-40f, 40f)) { Position = new Point(200f, 100f), Texture = _texture };

        triangle.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 165, 65).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 228, 65).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 165, 128).Should().BeEqualTo(Color.Blue);
        await SDLRender.ReadPixel(_renderer, 230, 130).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldShowOnlyTheRegion()
    {
        _rectangle.Texture = _texture;
        _rectangle.Region = new RectI(4, 0, 4, 4);

        _rectangle.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 15, 15).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 85, 85).Should().BeEqualTo(Color.Lime);
    }

    [Test]
    public async Task DrawShouldDrawOnlyTheOutlineForAnEmptyRegion()
    {
        _rectangle.Texture = _texture;
        _rectangle.Region = RectI.Zero;
        _rectangle.OutlineColor = Color.Gold;
        _rectangle.OutlineThickness = 4f;

        _rectangle.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 12, 12).Should().BeEqualTo(Color.Gold);
        await SDLRender.ReadPixel(_renderer, 30, 30).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldMultiplyTheImageByTheFillColor()
    {
        _rectangle.Texture = _white;
        _rectangle.FillColor = Color.Teal;

        _rectangle.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 50, 50).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldKeepTheColorOfTheOutline()
    {
        _rectangle.Texture = _texture;
        _rectangle.OutlineColor = Color.Gold;
        _rectangle.OutlineThickness = 4f;

        _rectangle.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 12, 12).Should().BeEqualTo(Color.Gold);
        await SDLRender.ReadPixel(_renderer, 16, 16).Should().BeEqualTo(Color.Red);
    }

    [Test]
    public async Task DrawShouldLeaveTheImageInPlaceUnderAThickerOutline()
    {
        _rectangle.Texture = _texture;
        _rectangle.OutlineThickness = 30f;

        _rectangle.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 48, 48).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 52, 48).Should().BeEqualTo(Color.Lime);
    }

    [Test]
    public async Task DrawShouldFollowANewTexture()
    {
        _rectangle.Texture = _texture;
        _rectangle.Draw(_canvas);

        _rectangle.Texture = _white;
        _rectangle.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 15, 15).Should().BeEqualTo(Color.White);
    }

    [Test]
    public async Task DrawShouldGoBackToTheFillColorWithoutATexture()
    {
        _rectangle.FillColor = Color.Teal;
        _rectangle.Texture = _texture;
        _rectangle.Draw(_canvas);

        _rectangle.Texture = null;
        _rectangle.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 15, 15).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldThrowOnceTheTextureIsGone()
    {
        _rectangle.Texture = _texture;
        _texture.Unload();

        await Assert.That(() => _rectangle.Draw(_canvas)).ThrowsExactly<InvalidOperationException>().WithMessage("The texture is gone: the game has exited.");
    }
}
