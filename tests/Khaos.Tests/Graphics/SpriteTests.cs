// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Graphics;

[NotInParallel(Sequential.Engine)]
internal sealed class SpriteTests : IDisposable
{
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Texture _large;
    private readonly Canvas _canvas;
    private readonly Renderer _renderer;
    private readonly Sprite _sprite;
    private readonly Texture _texture;
    private readonly Texture _white;

    public SpriteTests()
    {
        _window.Open(null, _options);

        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);
        _canvas = new Canvas(_renderer);
        _canvas.Clear(Color.Black);

        _texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);
        _large = Texture.Load(_renderer, TestAssets.Root, TestAssets.LargeQuadrants);
        _white = Texture.Load(_renderer, TestAssets.Root, TestAssets.Opaque);
        _sprite = new Sprite(_texture) { Position = new Point(10f, 10f) };
    }

    public void Dispose()
    {
        _white.Unload();
        _large.Unload();
        _texture.Unload();
        _renderer.Dispose();
        _window.Close();

        _session.Dispose();
    }

    [Test]
    public async Task TextureShouldBeTheOneGivenToTheConstructor()
    {
        Texture texture = _sprite.Texture;

        await texture.Should().BeSameReferenceAs(_texture);
    }

    [Test]
    public async Task ConstructorShouldThrowWithoutATexture()
    {
        await Assert.That(static () => new Sprite(null!))
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    public async Task RegionShouldBeNullByDefault()
    {
        RectI? region = _sprite.Region;

        await region.Should().BeNull();
    }

    [Test]
    public async Task RegionShouldBeTheOneGivenToTheConstructor()
    {
        Sprite sprite = new(_texture, new RectI(2, 0, 2, 2));

        await sprite.Region.Should().BeEqualTo(new RectI(2, 0, 2, 2));
    }

    [Test]
    public async Task ConstructorShouldTakeThePosition()
    {
        Sprite sprite = new(_texture, new Point(30f, 40f));

        await sprite.Position.Should().BeEqualTo(new Point(30f, 40f));
        await sprite.Region.Should().BeNull();
    }

    [Test]
    public async Task ConstructorShouldTakeThePositionAndTheRegion()
    {
        Sprite sprite = new(_texture, new Point(30f, 40f), new RectI(2, 0, 2, 2));

        await sprite.Position.Should().BeEqualTo(new Point(30f, 40f));
        await sprite.Region.Should().BeEqualTo(new RectI(2, 0, 2, 2));
    }

    [Test]
    public async Task ColorShouldBeWhiteByDefault()
    {
        Color color = _sprite.Color;

        await color.Should().BeEqualTo(Color.White);
    }

    [Test]
    public async Task TransformShouldPlaceTheOriginOnThePosition()
    {
        _sprite.Origin = new Point(16f, 16f);

        Point placed = _sprite.Transform.TransformPoint(new Point(16f, 16f));

        await placed.Should().BeEqualTo(new Point(10f, 10f));
    }

    [Test]
    public async Task TextureShouldThrowWhenSetToNothing()
    {
        await Assert.That(() => _sprite.Texture = null!)
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    public async Task TextureShouldKeepTheRegionWhenItChanges()
    {
        _sprite.Region = new RectI(2, 0, 2, 2);

        _sprite.Texture = _white;

        await _sprite.Region.Should().BeEqualTo(new RectI(2, 0, 2, 2));
    }

    [Test]
    public async Task DrawShouldPutTheTopLeftCornerOfTheImageOnThePosition()
    {
        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 9, 9).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldDrawTheImageAtItsRealSize()
    {
        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 13, 10).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 14, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldLetTheBackgroundShowThroughTransparentPixels()
    {
        _canvas.Clear(Color.Teal);

        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 13, 13).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldPutTheOriginOnThePosition()
    {
        _sprite.Origin = new Point(2f, 2f);

        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 8, 8).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 12, 8).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldStretchTheImageByItsScale()
    {
        _sprite.Scale = new Vector2(10f, 10f);

        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 15, 15).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 45, 15).Should().BeEqualTo(Color.Lime);
    }

    [Test]
    public async Task DrawShouldTurnTheImageClockwiseAroundItsOrigin()
    {
        _sprite.Position = new Point(100f, 100f);
        _sprite.Origin = new Point(2f, 2f);
        _sprite.Scale = new Vector2(10f, 10f);
        _sprite.Rotation = Angle.FromDegrees(90f);

        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 110, 90).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 90, 90).Should().BeEqualTo(Color.Blue);
    }

    [Test]
    public async Task DrawShouldMirrorTheImageForANegativeScale()
    {
        _sprite.Position = new Point(100f, 100f);
        _sprite.Origin = new Point(2f, 2f);
        _sprite.Scale = new Vector2(-10f, 10f);

        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 90, 90).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 110, 90).Should().BeEqualTo(Color.Red);
    }

    [Test]
    public async Task DrawShouldDrawOnlyTheRegion()
    {
        _texture.PixelArt = true;
        _sprite.Region = new RectI(2, 0, 2, 2);
        _sprite.Scale = new Vector2(10f, 10f);

        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 11, 11).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 28, 28).Should().BeEqualTo(Color.Lime);
    }

    [Test]
    public async Task DrawShouldHaveTheSizeOfTheRegion()
    {
        _sprite.Region = new RectI(2, 0, 2, 2);

        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 11, 10).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 12, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldDrawNothingForAnEmptyRegion()
    {
        _sprite.Region = new RectI(0, 0, 0, 0);

        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldTintTheImageWithTheColor()
    {
        Sprite sprite = new(_white) { Position = new Point(10f, 10f), Color = Color.Teal };

        sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 11, 11).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldFadeTheImageWithTheAlphaOfTheColor()
    {
        Sprite sprite = new(_white) { Position = new Point(10f, 10f), Color = new Color(255, 255, 255, 128) };

        sprite.Draw(_canvas);

        await ((int)SDLRender.ReadPixel(_renderer, 11, 11).R).Should().BeCloseTo(128, 1);
    }

    [Test]
    public async Task DrawShouldDrawTheNewTextureAfterItChanges()
    {
        _sprite.Draw(_canvas);

        _sprite.Texture = _white;
        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.White);
    }

    [Test]
    public async Task DrawShouldMoveWithAPush()
    {
        using (_canvas.Push(Transform.CreateTranslation(new Vector2(100f, 0f))))
        {
            _sprite.Draw(_canvas);
        }

        await SDLRender.ReadPixel(_renderer, 110, 10).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldFollowThePositionOnceDrawn()
    {
        _sprite.Draw(_canvas);

        _sprite.Position = new Point(40f, 30f);
        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 40, 30).Should().BeEqualTo(Color.Red);
    }

    [Test]
    public async Task DrawShouldFollowTheRegionOnceDrawn()
    {
        _sprite.Draw(_canvas);

        _sprite.Region = new RectI(2, 0, 2, 2);
        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Lime);
    }

    [Test]
    public async Task DrawShouldFollowTheColorOnceDrawn()
    {
        _sprite.Texture = _white;
        _sprite.Draw(_canvas);

        _sprite.Color = Color.Teal;
        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldFollowTheTextureOnceDrawn()
    {
        _sprite.Region = new RectI(2, 0, 2, 2);
        _sprite.Draw(_canvas);

        _sprite.Texture = _large;
        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Red);
    }

    [Test]
    public async Task DrawShouldShowTheWholeNewTextureWithoutARegion()
    {
        _sprite.Draw(_canvas);

        _sprite.Texture = _large;
        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 17, 10).Should().BeEqualTo(Color.Lime);
        await SDLRender.ReadPixel(_renderer, 10, 17).Should().BeEqualTo(Color.Blue);
    }

    [Test]
    public async Task DrawShouldShowTheWholeImageOnceTheRegionIsNullAgain()
    {
        _sprite.Region = new RectI(2, 0, 2, 2);
        _sprite.Draw(_canvas);

        _sprite.Region = null;
        _sprite.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Red);
        await SDLRender.ReadPixel(_renderer, 13, 10).Should().BeEqualTo(Color.Lime);
    }

    [Test]
    public async Task DrawShouldRejectAMissingCanvas()
    {
        await Assert.That(() => _sprite.Draw(null!))
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    public async Task DrawShouldThrowOnceTheTextureIsReleased()
    {
        _texture.Unload();

        await Assert.That(() => _sprite.Draw(_canvas))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The texture is gone: the game has exited.");
    }
}
