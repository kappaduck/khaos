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
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Graphics.Shapes;

[NotInParallel(Sequential.Engine)]
internal sealed class PolygonShapeTests : IDisposable
{
    private static readonly Point[] _arrow = [new(0f, -24f), new(16f, 20f), new(0f, 4f), new(-16f, 20f)];

    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };
    private readonly PolygonShape _shape = new(_arrow) { Position = new Point(100f, 100f), FillColor = Color.Teal };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Canvas _canvas;
    private readonly Renderer _renderer;

    public PolygonShapeTests()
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
    public async Task PointsShouldBeEmptyWithoutPoints()
    {
        PolygonShape shape = new();

        await shape.Points.Length.Should().BeZero();
    }

    [Test]
    public async Task PointsShouldBeTheOnesGivenToTheConstructor()
    {
        Point[] points = _shape.Points.ToArray();

        await points.Should().BeEquivalentTo(_arrow, EqualityComparer<Point>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task PointsShouldBeACopy()
    {
        Point[] points = [new(0f, 0f), new(10f, 0f), new(0f, 10f)];
        PolygonShape shape = new(points);

        points[0] = new Point(99f, 99f);

        await shape.Points[0].Should().BeEqualTo(Point.Zero);
    }

    [Test]
    public async Task ConstructorShouldPutACornerOfItsEqualSidesAtTheTop()
    {
        PolygonShape shape = new(radius: 20f, sides: 4);
        Point[] points = shape.Points.ToArray();

        await points.Length.Should().BeEqualTo(4);
        await Point.Distance(points[0], new Point(0f, -20f)).Should().BeLessThan(1e-3f);
        await Point.Distance(points[1], new Point(20f, 0f)).Should().BeLessThan(1e-3f);
    }

    [Test]
    public async Task ConstructorShouldKeepItsEqualSidesAroundThePosition()
    {
        PolygonShape shape = new(new Point(30f, 40f), radius: 20f, sides: 4);

        await shape.Position.Should().BeEqualTo(new Point(30f, 40f));
        await Point.Distance(shape.Points[0], new Point(0f, -20f)).Should().BeLessThan(1e-3f);
    }

    [Test]
    public async Task ConstructorShouldRejectFewerThanThreeSides()
        => await Assert.That(static () => new PolygonShape(20f, 2)).ThrowsExactly<ArgumentOutOfRangeException>().WithParameterName("sides");

    [Test]
    public async Task DrawShouldFillThePolygon()
    {
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 100, 95).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 111, 113).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 89, 113).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldLeaveTheHollowEmpty()
    {
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 100, 112).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldFillThePolygonWhenThePointsTurnTheOtherWay()
    {
        _shape.Points = [.. _arrow.Reverse()];

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 100, 95).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 100, 112).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldDrawTheOutlineInsideThePolygon()
    {
        _shape.Points = [new(0f, 0f), new(40f, 0f), new(40f, 40f), new(0f, 40f)];
        _shape.OutlineColor = Color.Crimson;
        _shape.OutlineThickness = 4f;

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 99, 120).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 102, 120).Should().BeEqualTo(Color.Crimson);
        await SDLRender.ReadPixel(_renderer, 105, 120).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldNotDrawTheFillColorUnderATranslucentOutline()
    {
        _shape.Points = [new(0f, 0f), new(40f, 0f), new(40f, 40f), new(0f, 40f)];
        _shape.OutlineColor = Color.Transparent;
        _shape.OutlineThickness = 4f;

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 102, 120).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldFollowNewPoints()
    {
        _shape.Draw(_canvas);
        _canvas.Clear(Color.Black);

        _shape.Points = [new(50f, 0f), new(70f, 0f), new(70f, 20f), new(50f, 20f)];
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 160, 110).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 100, 95).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldFollowANewFillColor()
    {
        _shape.Draw(_canvas);

        _shape.FillColor = Color.Gold;
        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 100, 95).Should().BeEqualTo(Color.Gold);
    }

    [Test]
    public async Task DrawShouldStretchThePolygonByItsScale()
    {
        _shape.Scale = new Vector2(2f, 2f);

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 100, 60).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawShouldDrawNothingForTwoPoints()
    {
        _shape.Points = [new(0f, 0f), new(40f, 40f)];

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 120, 120).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawShouldDrawNothingForAPointThatIsNotANumber()
    {
        _shape.Points = [new(0f, 0f), new(float.NaN, 0f), new(40f, 40f), new(0f, 40f)];

        _shape.Draw(_canvas);

        await SDLRender.ReadPixel(_renderer, 110, 130).Should().BeEqualTo(Color.Black);
    }
}
