// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Graphics.Shapes;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Tests.Graphics.Shapes;

[NotInParallel(Sequential.Engine)]
internal sealed class ShapeTextureTests : IDisposable
{
    private readonly CircleShape _circle = new(40f) { Position = new Point(200f, 100f) };
    private readonly RectangleShape _rectangle = new(new Size(80f, 80f)) { Position = new Point(10f, 10f) };

    private readonly TestGraphics _graphics = new();

    private readonly Canvas _canvas;
    private readonly Renderer _renderer;
    private readonly Texture _texture;
    private readonly Texture _white;

    public ShapeTextureTests()
    {
        _renderer = _graphics.Renderer;
        _canvas = _graphics.CreateCanvas(Color.Black);

        _texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.LargeQuadrants);
        _texture.PixelArt = true;
        _white = Texture.Load(_renderer, TestAssets.Root, TestAssets.Opaque);
    }

    public void Dispose()
    {
        _white.Unload();
        _texture.Unload();
        _graphics.Dispose();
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

        await _renderer.ReadPixel(15, 15).Should().BeEqualTo(Color.Red);
        await _renderer.ReadPixel(85, 15).Should().BeEqualTo(Color.Lime);
        await _renderer.ReadPixel(15, 85).Should().BeEqualTo(Color.Blue);
    }

    [Test]
    public async Task DrawShouldCutTheImageToACircle()
    {
        _circle.Texture = _texture;

        _circle.Draw(_canvas);

        await _renderer.ReadPixel(175, 75).Should().BeEqualTo(Color.Red);
        await _renderer.ReadPixel(215, 85).Should().BeEqualTo(Color.Lime);
        await _renderer.ReadPixel(185, 115).Should().BeEqualTo(Color.Blue);
        await _renderer.ReadPixel(163, 63).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldCutTheImageToAPolygon()
    {
        PolygonShape triangle = new(new Point(-40f, -40f), new Point(40f, -40f), new Point(-40f, 40f)) { Position = new Point(200f, 100f), Texture = _texture };

        triangle.Draw(_canvas);

        await _renderer.ReadPixel(165, 65).Should().BeEqualTo(Color.Red);
        await _renderer.ReadPixel(228, 65).Should().BeEqualTo(Color.Lime);
        await _renderer.ReadPixel(165, 128).Should().BeEqualTo(Color.Blue);
        await _renderer.ReadPixel(230, 130).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldShowOnlyTheRegion()
    {
        _rectangle.Texture = _texture;
        _rectangle.Region = new RectI(4, 0, 4, 4);

        _rectangle.Draw(_canvas);

        await _renderer.ReadPixel(15, 15).Should().BeEqualTo(Color.Lime);
        await _renderer.ReadPixel(85, 85).Should().BeEqualTo(Color.Lime);
    }

    [Test]
    public async Task DrawShouldShowOnlyTheRegionInACircle()
    {
        _circle.Texture = _texture;
        _circle.Region = new RectI(4, 0, 4, 4);

        _circle.Draw(_canvas);

        await _renderer.ReadPixel(175, 75).Should().BeEqualTo(Color.Lime);
        await _renderer.ReadPixel(225, 125).Should().BeEqualTo(Color.Lime);
    }

    [Test]
    public async Task DrawShouldDrawOnlyTheOutlineForAnEmptyRegion()
    {
        _rectangle.Texture = _texture;
        _rectangle.Region = RectI.Zero;
        _rectangle.OutlineColor = Color.Gold;
        _rectangle.OutlineThickness = 4f;

        _rectangle.Draw(_canvas);

        await _renderer.ReadPixel(12, 12).Should().BeEqualTo(Color.Gold);
        await _renderer.ReadPixel(30, 30).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldMultiplyTheImageByTheFillColor()
    {
        _rectangle.Texture = _white;
        _rectangle.FillColor = Color.Teal;

        _rectangle.Draw(_canvas);

        await _renderer.ReadPixel(50, 50).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldKeepTheColorOfTheOutline()
    {
        _rectangle.Texture = _texture;
        _rectangle.OutlineColor = Color.Gold;
        _rectangle.OutlineThickness = 4f;

        _rectangle.Draw(_canvas);

        await _renderer.ReadPixel(12, 12).Should().BeEqualTo(Color.Gold);
        await _renderer.ReadPixel(16, 16).Should().BeEqualTo(Color.Red);
    }

    [Test]
    public async Task DrawShouldLeaveTheImageInPlaceUnderAThickerOutline()
    {
        _rectangle.Texture = _texture;
        _rectangle.OutlineThickness = 30f;

        _rectangle.Draw(_canvas);

        await _renderer.ReadPixel(48, 48).Should().BeEqualTo(Color.Red);
        await _renderer.ReadPixel(52, 48).Should().BeEqualTo(Color.Lime);
    }

    [Test]
    public async Task DrawShouldFollowANewTexture()
    {
        _rectangle.Texture = _texture;
        _rectangle.Draw(_canvas);

        _rectangle.Texture = _white;
        _rectangle.Draw(_canvas);

        await _renderer.ReadPixel(15, 15).Should().BeEqualTo(Color.White);
    }

    [Test]
    public async Task DrawShouldGoBackToTheFillColorWithoutATexture()
    {
        _rectangle.FillColor = Color.Teal;
        _rectangle.Texture = _texture;
        _rectangle.Draw(_canvas);

        _rectangle.Texture = null;
        _rectangle.Draw(_canvas);

        await _renderer.ReadPixel(15, 15).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldThrowOnceTheTextureIsGone()
    {
        _rectangle.Texture = _texture;
        _texture.Unload();

        await Assert.That(() => _rectangle.Draw(_canvas))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The texture is gone: the game has exited.");
    }
}
