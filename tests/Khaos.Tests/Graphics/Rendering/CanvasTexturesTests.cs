// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Graphics.Rendering;

[NotInParallel(Sequential.Engine)]
internal sealed class CanvasTexturesTests : IDisposable
{
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Canvas _canvas;
    private readonly Renderer _renderer;
    private readonly Texture _texture;

    public CanvasTexturesTests()
    {
        _window.Open(null, _options);

        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);
        _canvas = new Canvas(_renderer);
        _canvas.Clear(Color.Black);

        _texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);
    }

    public void Dispose()
    {
        _texture.Unload();
        _renderer.Dispose();
        _window.Close();

        _session.Dispose();
    }

    [Test]
    public async Task DrawTextureShouldPutTheTopLeftCornerOfTheImageOnThePosition()
    {
        _canvas.Draw(_texture, new Point(10f, 10f));

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 9, 9).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawTextureShouldPutTheImageInTheTopLeftCornerByDefault()
    {
        _canvas.Draw(_texture);

        await SDLRender.ReadPixel(_renderer, 0, 0).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 4, 0).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawTextureShouldDrawTheImageAtItsRealSize()
    {
        _canvas.Draw(_texture, new Point(10f, 10f));

        await SDLRender.ReadPixel(_renderer, 13, 10).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 14, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawTextureShouldDrawEveryPartOfTheImage()
    {
        _canvas.Draw(_texture, new Point(10f, 10f));

        await SDLRender.ReadPixel(_renderer, 10, 13).Should().BeEqualTo(Color.Blue);
    }

    [Test]
    public async Task DrawTextureShouldLetTheBackgroundShowThroughTransparentPixels()
    {
        _canvas.Clear(Color.Teal);

        _canvas.Draw(_texture, new Point(10f, 10f));

        await SDLRender.ReadPixel(_renderer, 13, 13).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawTextureShouldStretchTheImageOverTheDestination()
    {
        _canvas.Draw(_texture, new Rect(10f, 10f, 40f, 40f));

        await SDLRender.ReadPixel(_renderer, 15, 15).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 45, 15).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 15, 45).Should().BeEqualTo(Color.Blue);
    }

    [Test]
    public async Task DrawTextureShouldDrawNothingOutsideTheDestination()
    {
        _canvas.Draw(_texture, new Rect(10f, 10f, 40f, 40f));

        await SDLRender.ReadPixel(_renderer, 50, 15).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawTextureShouldDrawOnlyTheRegion()
    {
        _texture.PixelArt = true;
        RectI topRightQuadrant = new(2, 0, 2, 2);

        _canvas.Draw(_texture, topRightQuadrant, new Rect(10f, 10f, 20f, 20f));

        await SDLRender.ReadPixel(_renderer, 11, 11).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 28, 28).Should().BeEqualTo(Color.Lime);
    }

    [Test]
    public async Task DrawTextureShouldDrawNothingForAnEmptyRegion()
    {
        _canvas.Draw(_texture, new RectI(0, 0, 0, 2), new Rect(10f, 10f, 20f, 20f));

        await SDLRender.ReadPixel(_renderer, 15, 15).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawTextureShouldDrawNothingForADestinationWithoutASize()
    {
        _canvas.Draw(_texture, new Rect(10f, 10f, 0f, 20f));

        await SDLRender.ReadPixel(_renderer, 10, 15).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawTextureShouldCoverTwiceAsManyPixelsAtAScaleOfTwo()
    {
        _renderer.UpdateScale(2f);

        _canvas.Draw(_texture, new Point(10f, 10f));

        await SDLRender.ReadPixel(_renderer, 20, 20).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 27, 20).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 28, 20).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawTextureShouldBlendNeighborPixelsOfAnEnlargedSmoothImage()
    {
        _canvas.Draw(_texture, new Rect(10f, 10f, 16f, 16f));

        await SDLRender.ReadPixel(_renderer, 17, 11).Should().NotBeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 17, 11).Should().NotBeEqualTo(Color.Lime);
    }

    [Test]
    public async Task DrawTextureShouldKeepThePixelsOfAnEnlargedPixelArtImageSharp()
    {
        _texture.PixelArt = true;

        _canvas.Draw(_texture, new Rect(10f, 10f, 16f, 16f));

        await SDLRender.ReadPixel(_renderer, 17, 11).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 18, 11).Should().BeEqualTo(Color.Lime);
    }

    [Test]
    public async Task DrawTrianglesShouldTakeThePlaceOfEachCornerInTheImage()
    {
        _texture.PixelArt = true;

        _canvas.DrawTriangles(_texture, Square(200f, Color.White, _texture.Size.Width));

        await SDLRender.ReadPixel(_renderer, 20, 20).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 180, 20).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 20, 180).Should().BeEqualTo(Color.Blue);
    }

    [Test]
    public async Task DrawTrianglesShouldRepeatTheImagePastItsSize()
    {
        _texture.PixelArt = true;

        _canvas.DrawTriangles(_texture, Square(200f, Color.White, _texture.Size.Width * 2f));

        await SDLRender.ReadPixel(_renderer, 20, 20).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 70, 20).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 120, 20).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 170, 120).Should().BeEqualTo(Color.Lime);
    }

    [Test]
    public async Task DrawTrianglesShouldMultiplyTheImageByTheColor()
    {
        _texture.PixelArt = true;

        _canvas.DrawTriangles(_texture, Square(200f, new Color(128, 255, 255), _texture.Size.Width));

        await ((int)SDLRender.ReadPixel(_renderer, 20, 20).R).Should().BeCloseTo(128, 1);
    }

    [Test]
    public async Task DrawTrianglesShouldMoveTheImageWithAPush()
    {
        _texture.PixelArt = true;

        using (_canvas.Push(Transform.CreateTranslation(new Vector2(300f, 0f))))
            _canvas.DrawTriangles(_texture, Square(200f, Color.White, _texture.Size.Width));

        await SDLRender.ReadPixel(_renderer, 480, 20).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 20, 20).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawTrianglesShouldThrowWithoutATexture()
    {
        Vertex vertex = new(Point.Zero, Color.White);

        await Assert.That(() => _canvas.DrawTriangles(null!, vertex, vertex, vertex))
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    public async Task DrawTrianglesShouldRejectAnUnfinishedTriangleOfAnImage()
    {
        Vertex vertex = new(Point.Zero, Color.White);

        await Assert.That(() => _canvas.DrawTriangles(_texture, vertex, vertex))
                    .ThrowsExactly<ArgumentException>()
                    .WithParameterName("vertices");
    }

    [Test]
    public async Task DrawTrianglesShouldThrowOnceTheTextureIsReleased()
    {
        Vertex vertex = new(Point.Zero, Color.White);
        _texture.Unload();

        await Assert.That(() => _canvas.DrawTriangles(_texture, vertex, vertex, vertex))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The texture is gone: the game has exited.");
    }

    [Test]
    public async Task DrawTextureShouldThrowWithoutATexture()
    {
        await Assert.That(() => _canvas.Draw(null!, new Point(10f, 10f)))
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    public async Task DrawTextureShouldThrowOnceTheTextureIsReleased()
    {
        _texture.Unload();

        await Assert.That(() => _canvas.Draw(_texture, new Point(10f, 10f)))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The texture is gone: the game has exited.");
    }

    private static Vertex[] Square(float side, Color color, float imageSide)
    {
        Vertex topLeft = new(Point.Zero, color);
        Vertex topRight = new(new Point(side, 0f), color, new Point(imageSide, 0f));
        Vertex bottomRight = new(new Point(side, side), color, new Point(imageSide, imageSide));
        Vertex bottomLeft = new(new Point(0f, side), color, new Point(0f, imageSide));

        return [topLeft, topRight, bottomRight, topLeft, bottomRight, bottomLeft];
    }
}
