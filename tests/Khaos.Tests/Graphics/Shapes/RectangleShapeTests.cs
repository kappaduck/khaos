// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Graphics.Shapes;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Graphics.Shapes;

[NotInParallel(Sequential.Engine)]
internal sealed class RectangleShapeTests : IDisposable
{
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };
    private readonly RectangleShape _shape = new(new Size(20f, 10f)) { Position = new Point(10f, 10f), FillColor = Color.Teal };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Canvas _canvas;
    private readonly Renderer _renderer;

    public RectangleShapeTests()
    {
        _window.Open(null, _options);

        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);
        _canvas = new Canvas(_renderer);
        _canvas.Clear(Color.Black);
    }

    public void Dispose()
    {
        _renderer.Dispose();
        _window.Close();

        _session.Dispose();
    }

    [Test]
    public async Task SizeShouldBeEmptyWithoutASize()
    {
        RectangleShape shape = new();

        await shape.Size.Should().BeEqualTo(Size.Zero);
    }

    [Test]
    public async Task SizeShouldBeTheOneGivenToTheConstructor()
    {
        Size size = _shape.Size;

        await size.Should().BeEqualTo(new Size(20f, 10f));
    }

    [Test]
    public async Task ConstructorShouldTakeThePositionAndTheSize()
    {
        RectangleShape shape = new(new Point(30f, 40f), new Size(20f, 10f));

        await shape.Position.Should().BeEqualTo(new Point(30f, 40f));
        await shape.Size.Should().BeEqualTo(new Size(20f, 10f));
    }

    [Test]
    public async Task ConstructorShouldTakeFourNumbersInTheOrderOfARect()
    {
        RectangleShape shape = new(30f, 40f, 20f, 10f);

        await shape.Position.Should().BeEqualTo(new Point(30f, 40f));
        await shape.Size.Should().BeEqualTo(new Size(20f, 10f));
    }

    [Test]
    public async Task DrawShouldPutTheTopLeftCornerOnThePosition()
    {
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 9, 9).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldFollowThePositionOfAShapeAlreadyDrawn()
    {
        _shape.Draw(_canvas);
        _canvas.Clear(Color.Black);

        _shape.Position = new Point(100f, 50f);
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 100, 50).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldFillTheWholeSize()
    {
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 29, 19).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 30, 20).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldDrawNoOutlineByDefault()
    {
        _shape.OutlineColor = Color.Crimson;

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldDrawTheOutlineInsideTheSize()
    {
        _shape.OutlineColor = Color.Crimson;
        _shape.OutlineThickness = 2f;

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Crimson);
        await SDLRender.ReadPixel(_renderer, 28, 18).Should().BeEqualTo(Color.Crimson);
        await SDLRender.ReadPixel(_renderer, 9, 9).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldKeepTheFillColorInsideTheOutline()
    {
        _shape.OutlineColor = Color.Crimson;
        _shape.OutlineThickness = 2f;

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 12, 12).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 27, 17).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldNotDrawTheFillColorUnderATranslucentOutline()
    {
        _shape.OutlineColor = Color.Transparent;
        _shape.OutlineThickness = 2f;

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldPutTheOriginOnThePosition()
    {
        _shape.Origin = new Point(10f, 5f);
        _shape.Position = new Point(50f, 50f);

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 40, 45).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 59, 54).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 39, 44).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldTurnTheRectangleAroundItsOrigin()
    {
        _shape.Origin = new Point(10f, 5f);
        _shape.Position = new Point(50f, 50f);
        _shape.Rotation = Angle.FromDegrees(90f);

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 50, 42).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 50, 57).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldLeaveThePlaceTheRectangleTurnedAwayFrom()
    {
        _shape.Origin = new Point(10f, 5f);
        _shape.Position = new Point(50f, 50f);
        _shape.Rotation = Angle.FromDegrees(90f);

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 42, 50).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 57, 50).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldStretchTheRectangleByItsScale()
    {
        _shape.Scale = new Vector2(2f, 3f);

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 49, 39).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 50, 40).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldCoverTwiceAsManyPixelsAtAScaleOfTwo()
    {
        _renderer.UpdateScale(2f);

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 20, 20).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 59, 39).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldFollowTheShapeWhenItMoves()
    {
        _shape.Draw(_canvas);
        _canvas.Clear(Color.Black);

        _shape.Position = new Point(100f, 100f);
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 100, 100).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldFollowANewSize()
    {
        _shape.Draw(_canvas);

        _shape.Size = new Size(40f, 40f);
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 49, 49).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldFollowANewFillColor()
    {
        _shape.Draw(_canvas);

        _shape.FillColor = Color.Crimson;
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 20, 15).Should().BeEqualTo(Color.Crimson);
    }

    [Test]
    public async Task DrawShouldDrawNothingForANegativeSize()
    {
        _shape.Size = new Size(-20f, 10f);

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 5, 15).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldThrowOnceTheRendererIsDisposed()
    {
        _renderer.Dispose();

        await Assert.That(() => _shape.Draw(_canvas)).ThrowsExactly<InvalidOperationException>().WithMessage("The game has exited, so it cannot draw anymore.");
    }
}
