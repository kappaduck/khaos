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
internal sealed class CircleShapeTests : IDisposable
{
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };
    private readonly CircleShape _shape = new(20f) { Position = new Point(50f, 50f), FillColor = Color.Teal };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Canvas _canvas;
    private readonly Renderer _renderer;

    public CircleShapeTests()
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
    public async Task RadiusShouldBeZeroWithoutARadius()
    {
        CircleShape shape = new();

        await shape.Radius.Should().BeZero();
    }

    [Test]
    public async Task RadiusShouldBeTheOneGivenToTheConstructor()
    {
        float radius = _shape.Radius;

        await radius.Should().BeEqualTo(20f);
    }

    [Test]
    public async Task ConstructorShouldTakeThePositionAndTheRadius()
    {
        CircleShape shape = new(new Point(30f, 40f), 20f);

        await shape.Position.Should().BeEqualTo(new Point(30f, 40f));
        await shape.Radius.Should().BeEqualTo(20f);
    }

    [Test]
    public async Task DrawShouldPutTheCenterOnThePosition()
    {
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 50, 50).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 31, 31).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldReachTheRadiusInTheFourDirections()
    {
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 69, 50).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 50, 69).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 30, 50).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 50, 30).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldStayInsideTheRadius()
    {
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 70, 50).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 50, 29).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldDrawTheOutlineInsideTheRadius()
    {
        _shape.OutlineColor = Color.Crimson;
        _shape.OutlineThickness = 3f;

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 69, 50).Should().BeEqualTo(Color.Crimson);
        await SDLRender.ReadPixel(_renderer, 67, 50).Should().BeEqualTo(Color.Crimson);
        await SDLRender.ReadPixel(_renderer, 70, 50).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldKeepTheFillColorInsideTheOutline()
    {
        _shape.OutlineColor = Color.Crimson;
        _shape.OutlineThickness = 3f;

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 66, 50).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 50, 50).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldMoveTheCircleByItsOrigin()
    {
        _shape.Origin = new Point(-20f, -20f);

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 70, 70).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 45, 45).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldStretchTheCircleIntoAnEllipse()
    {
        _shape.Position = new Point(100f, 50f);
        _shape.Scale = new Vector2(2f, 1f);

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 138, 50).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 100, 69).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 100, 70).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldCoverTwiceAsManyPixelsAtAScaleOfTwo()
    {
        _renderer.UpdateScale(2f);

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 139, 100).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 140, 100).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldFollowANewRadius()
    {
        _shape.Draw(_canvas);

        _shape.Radius = 40f;
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 89, 50).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldDrawNothingForANegativeRadius()
    {
        _shape.Radius = -20f;

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 50, 50).Should().BeEqualTo(Color.Black);
    }
}
