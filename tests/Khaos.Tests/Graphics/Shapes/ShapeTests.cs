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
internal sealed class ShapeTests : IDisposable
{
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };
    private readonly CountingShape _shape = new();

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Canvas _canvas;
    private readonly Renderer _renderer;

    public ShapeTests()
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
    public async Task FillColorShouldBeWhiteByDefault()
    {
        Color color = _shape.FillColor;

        await color.Should().BeEqualTo(Color.White);
    }

    [Test]
    public async Task OutlineColorShouldBeBlackByDefault()
    {
        Color color = _shape.OutlineColor;

        await color.Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task OutlineThicknessShouldBeZeroByDefault()
    {
        float thickness = _shape.OutlineThickness;

        await thickness.Should().BeZero();
    }

    [Test]
    public async Task PositionShouldBeTheOriginByDefault()
    {
        Point position = _shape.Position;

        await position.Should().BeEqualTo(Point.Zero);
    }

    [Test]
    public async Task ScaleShouldBeOneByDefault()
    {
        Vector2 scale = _shape.Scale;

        await scale.Should().BeEqualTo(Vector2.One);
    }

    [Test]
    public async Task TransformShouldBeTheIdentityByDefault()
    {
        Transform transform = _shape.Transform;

        await transform.Should().BeEqualTo(Transform.Identity);
    }

    [Test]
    public async Task TransformShouldPlaceTheOriginOnThePosition()
    {
        _shape.Origin = new Point(8f, 8f);
        _shape.Position = new Point(100f, 50f);
        _shape.Rotation = Angle.FromDegrees(30f);
        _shape.Scale = new Vector2(2f, 2f);

        Point placed = _shape.Transform.TransformPoint(new Point(8f, 8f));

        await placed.IsApproximately(new Point(100f, 50f), 1e-4f).Should().BeTrue();
    }

    [Test]
    public async Task TransformShouldFollowTheRotation()
    {
        _shape.Rotation = Angle.FromDegrees(90f);

        Point turned = _shape.Transform.TransformPoint(new Point(1f, 0f));

        await turned.Should().BeEqualTo(new Point(0f, 1f));
    }

    [Test]
    public async Task DrawShouldBuildTheTrianglesTheFirstTime()
    {
        _shape.Draw(_canvas);

        await _shape.Builds.Should().BeEqualTo(1);
    }

    [Test]
    public async Task DrawShouldReuseTheTrianglesOfAShapeThatDidNotChange()
    {
        _shape.Draw(_canvas);

        _shape.Draw(_canvas);

        await _shape.Builds.Should().BeEqualTo(1);
    }

    [Test]
    public async Task DrawShouldReuseTheTrianglesWhenAPropertyIsSetToTheValueItHas()
    {
        _shape.Position = new Point(40f, 30f);
        _shape.Draw(_canvas);

        _shape.Position = new Point(40f, 30f);
        _shape.Draw(_canvas);

        await _shape.Builds.Should().BeEqualTo(1);
    }

    [Test]
    public async Task DrawShouldReuseTheTrianglesWhenTheImageAndItsRegionStayTheSame()
    {
        _shape.Region = new RectI(0, 0, 2, 2);
        _shape.Draw(_canvas);

        _shape.Region = new RectI(0, 0, 2, 2);
        _shape.Texture = null;
        _shape.Draw(_canvas);

        await _shape.Builds.Should().BeEqualTo(1);
    }

    [Test]
    public async Task DrawShouldBuildAgainAfterTheRegionChanges()
    {
        _shape.Draw(_canvas);

        _shape.Region = new RectI(0, 0, 2, 2);
        _shape.Draw(_canvas);

        await _shape.Builds.Should().BeEqualTo(2);
    }

    [Test]
    public async Task DrawShouldReuseTheTrianglesAfterThePositionChanges()
    {
        _shape.Draw(_canvas);

        _shape.Position = new Point(40f, 30f);
        _shape.Draw(_canvas);

        await _shape.Builds.Should().BeEqualTo(1);
    }

    [Test]
    public async Task DrawShouldReuseTheTrianglesAfterTheOriginChanges()
    {
        _shape.Draw(_canvas);

        _shape.Origin = new Point(5f, 5f);
        _shape.Draw(_canvas);

        await _shape.Builds.Should().BeEqualTo(1);
    }

    [Test]
    public async Task DrawShouldReuseTheTrianglesAfterTheRotationChanges()
    {
        _shape.Draw(_canvas);

        _shape.Rotation = Angle.FromDegrees(45f);
        _shape.Draw(_canvas);

        await _shape.Builds.Should().BeEqualTo(1);
    }

    [Test]
    public async Task DrawShouldBuildAgainAfterTheScaleChanges()
    {
        _shape.Draw(_canvas);

        _shape.Scale = new Vector2(2f, 2f);
        _shape.Draw(_canvas);

        await _shape.Builds.Should().BeEqualTo(2);
    }

    [Test]
    public async Task DrawShouldBuildAgainAfterTheFillColorChanges()
    {
        _shape.Draw(_canvas);

        _shape.FillColor = Color.Teal;
        _shape.Draw(_canvas);

        await _shape.Builds.Should().BeEqualTo(2);
    }

    [Test]
    public async Task DrawShouldBuildAgainAfterTheOutlineColorChanges()
    {
        _shape.Draw(_canvas);

        _shape.OutlineColor = Color.Teal;
        _shape.Draw(_canvas);

        await _shape.Builds.Should().BeEqualTo(2);
    }

    [Test]
    public async Task DrawShouldBuildAgainAfterTheOutlineThicknessChanges()
    {
        _shape.Draw(_canvas);

        _shape.OutlineThickness = 2f;
        _shape.Draw(_canvas);

        await _shape.Builds.Should().BeEqualTo(2);
    }

    [Test]
    public async Task DrawShouldBuildAgainWhenTheRendererDrawsWithMorePixels()
    {
        _shape.Draw(_canvas);

        _renderer.UpdateScale(2f);
        _shape.Draw(_canvas);

        await _shape.Builds.Should().BeEqualTo(2);
    }

    [Test]
    public async Task DrawShouldGiveThePixelsPerUnitOfTheRenderer()
    {
        _renderer.UpdateScale(1.5f);

        _shape.Draw(_canvas);

        await _shape.PixelsPerUnit.Should().BeEqualTo(1.5f);
    }

    [Test]
    public async Task DrawShouldIncludeTheScaleOfTheShapeInThePixelsPerUnit()
    {
        _renderer.UpdateScale(1.5f);
        _shape.Scale = new Vector2(1f, -2f);

        _shape.Draw(_canvas);

        await _shape.PixelsPerUnit.Should().BeEqualTo(3f);
    }

    [Test]
    public async Task DrawShouldRejectAMissingCanvas()
    {
        await Assert.That(() => _shape.Draw(null!))
                    .ThrowsExactly<ArgumentNullException>();
    }

    private sealed class CountingShape : Shape
    {
        internal int Builds { get; private set; }

        internal float PixelsPerUnit { get; private set; }

        private protected override Rect Bounds => new(0f, 0f, 1f, 1f);

        private protected override void BuildFill(TriangleBuffer triangles, float pixelsPerUnit)
        {
            Builds++;
            PixelsPerUnit = pixelsPerUnit;
        }

        private protected override void BuildOutline(TriangleBuffer triangles, float pixelsPerUnit)
        {
        }
    }
}
