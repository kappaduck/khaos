// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Tests.Graphics;

internal sealed class Camera2DTests
{
    private const float Tolerance = 1e-3f;

    private readonly Camera2D _camera = new(new SizeI(640, 360));

    [Test]
    public async Task TransformShouldShowTheLevelAsItIsByDefault()
    {
        Transform transform = _camera.Transform;

        await transform.Should().BeEqualTo(Transform.Identity);
    }

    [Test]
    public async Task CenterShouldBeTheMiddleOfTheViewportByDefault()
    {
        Point center = _camera.Center;

        await center.Should().BeEqualTo(new Point(320f, 180f));
    }

    [Test]
    public async Task ZoomShouldBeOneByDefault()
    {
        float zoom = _camera.Zoom;

        await zoom.Should().BeEqualTo(1f);
    }

    [Test]
    public async Task ConstructorShouldAimAtTheMiddleOfItsViewport()
    {
        Camera2D camera = new(new RectI(320, 0, 320, 360));

        await camera.Center.Should().BeEqualTo(new Point(160f, 180f));
    }

    [Test]
    public async Task ToScreenShouldPutTheCenterInTheMiddleOfTheGame()
    {
        _camera.Center = new Point(1000f, 500f);

        Point point = _camera.ToScreen(new Point(1000f, 500f));

        await point.Should().BeEqualTo(new Point(320f, 180f));
    }

    [Test]
    public async Task ToScreenShouldShowTheLevelLargerWithAZoom()
    {
        _camera.Zoom = 2f;

        Point point = _camera.ToScreen(new Point(330f, 180f));

        await point.Should().BeEqualTo(new Point(340f, 180f));
    }

    [Test]
    public async Task ToScreenShouldTurnTheLevelTheOtherWayThanTheCamera()
    {
        _camera.Rotation = Angle.FromDegrees(90f);

        Point point = _camera.ToScreen(new Point(330f, 180f));

        await point.IsApproximately(new Point(320f, 170f), Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task ToScreenShouldPutTheCenterInTheMiddleOfTheViewport()
    {
        _camera.Viewport = new RectI(320, 0, 320, 360);

        Point point = _camera.ToScreen(_camera.Center);

        await point.Should().BeEqualTo(new Point(480f, 180f));
    }

    [Test]
    public async Task ToWorldShouldUndoToScreen()
    {
        _camera.Center = new Point(1000f, 500f);
        _camera.Rotation = Angle.FromDegrees(30f);
        _camera.Zoom = 2f;

        Point point = _camera.ToWorld(_camera.ToScreen(new Point(1050f, 480f)));

        await point.IsApproximately(new Point(1050f, 480f), Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task ToWorldShouldTakeTheViewportAway()
    {
        _camera.Viewport = new RectI(320, 0, 320, 360);

        Point point = _camera.ToWorld(new Point(480f, 180f));

        await point.IsApproximately(_camera.Center, Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task VisibleAreaShouldBeTheViewportDividedByTheZoom()
    {
        _camera.Zoom = 2f;

        Rect area = _camera.VisibleArea;

        await area.IsApproximately(new Rect(160f, 90f, 320f, 180f), Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task BoundsShouldNotStopACameraInsideThem()
    {
        _camera.Bounds = new Rect(0f, 0f, 3200f, 1800f);
        _camera.Center = new Point(1600f, 900f);

        Rect area = _camera.VisibleArea;

        await area.IsApproximately(new Rect(1280f, 720f, 640f, 360f), Tolerance).Should().BeTrue();
    }

    [Test]
    [Arguments(100f, 100f, 0f, 0f)]
    [Arguments(3100f, 100f, 2560f, 0f)]
    [Arguments(100f, 1700f, 0f, 1440f)]
    [Arguments(3100f, 1700f, 2560f, 1440f)]
    public async Task BoundsShouldStopTheCameraAtTheEdgesOfTheLevel(float x, float y, float left, float top)
    {
        _camera.Bounds = new Rect(0f, 0f, 3200f, 1800f);
        _camera.Center = new Point(x, y);

        Rect area = _camera.VisibleArea;

        await area.IsApproximately(new Rect(left, top, 640f, 360f), Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task BoundsShouldLetACameraWithAZoomGoCloserToTheEdge()
    {
        _camera.Bounds = new Rect(0f, 0f, 3200f, 1800f);
        _camera.Center = new Point(100f, 50f);
        _camera.Zoom = 2f;

        Rect area = _camera.VisibleArea;

        await area.IsApproximately(new Rect(0f, 0f, 320f, 180f), Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task BoundsShouldKeepTheCenterTheGameAsked()
    {
        _camera.Bounds = new Rect(0f, 0f, 3200f, 1800f);
        _camera.Center = new Point(100f, 100f);

        Point center = _camera.Center;

        await center.Should().BeEqualTo(new Point(100f, 100f));
    }

    [Test]
    public async Task BoundsSmallerThanTheViewShouldCenterTheCameraOnThem()
    {
        _camera.Bounds = new Rect(0f, 0f, 200f, 100f);

        Rect area = _camera.VisibleArea;

        await area.Center.IsApproximately(new Point(100f, 50f), Tolerance).Should().BeTrue();
    }

    [Test]
    [Arguments(30f)]
    [Arguments(-30f)]
    [Arguments(150f)]
    [Arguments(-150f)]
    public async Task BoundsShouldKeepATurnedViewInsideThem(float degrees)
    {
        _camera.Bounds = new Rect(0f, 0f, 3200f, 1800f);
        _camera.Center = Point.Zero;
        _camera.Rotation = Angle.FromDegrees(degrees);

        Rect area = _camera.VisibleArea;

        await new Rect(0f, 0f, 3200f, 1800f).Grow(Tolerance).Contains(area).Should().BeTrue();
    }

    [Test]
    public async Task BoundsShouldRejectANegativeSize()
    {
        await Assert.That(() => _camera.Bounds = new Rect(0f, 0f, -1f, 100f))
                    .ThrowsExactly<ArgumentException>();
    }

    [Test]
    [Arguments(0f)]
    [Arguments(-1f)]
    [Arguments(float.NaN)]
    [Arguments(float.PositiveInfinity)]
    public async Task ZoomShouldRejectANumberThatIsNotPositiveAndFinite(float zoom)
    {
        await Assert.That(() => _camera.Zoom = zoom)
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task ToScreenShouldUseTheExactViewport()
    {
        _camera.Viewport = new Rect(320.5f, 0f, 320f, 360f);

        Point point = _camera.ToScreen(_camera.Center);

        await point.Should().BeEqualTo(new Point(480.5f, 180f));
    }

    [Test]
    public async Task WholeViewportShouldRoundTheEdgesToWholeUnits()
    {
        _camera.Viewport = new Rect(100.4f, 0.6f, 200.2f, 99.8f);

        RectI whole = _camera.WholeViewport;

        await whole.Should().BeEqualTo(new RectI(100, 1, 201, 99));
    }

    [Test]
    public async Task ViewTransformShouldKeepWhatItShowsAtTheExactViewport()
    {
        _camera.Viewport = new Rect(100.4f, 50.6f, 200f, 100f);
        RectI whole = _camera.WholeViewport;

        Point inside = _camera.ViewTransform.TransformPoint(_camera.Center);
        Point shown = new(inside.X + whole.X, inside.Y + whole.Y);

        await shown.IsApproximately(_camera.ToScreen(_camera.Center), Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task ViewportShouldAcceptAWidthOfZero()
    {
        _camera.Viewport = new Rect(320f, 0f, 0f, 360f);

        await _camera.Viewport.Width.Should().BeZero();
    }

    [Test]
    [Arguments(-1f, 360f)]
    [Arguments(640f, -1f)]
    public async Task ViewportShouldRejectANegativeSize(float width, float height)
    {
        await Assert.That(() => _camera.Viewport = new Rect(0f, 0f, width, height))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    [Arguments(float.NaN, 0f, 640f, 360f)]
    [Arguments(0f, float.NaN, 640f, 360f)]
    [Arguments(0f, 0f, float.NaN, 360f)]
    [Arguments(0f, 0f, 640f, float.NaN)]
    [Arguments(float.PositiveInfinity, 0f, 640f, 360f)]
    [Arguments(0f, float.PositiveInfinity, 640f, 360f)]
    [Arguments(0f, 0f, float.PositiveInfinity, 360f)]
    [Arguments(0f, 0f, 640f, float.PositiveInfinity)]
    public async Task ViewportShouldRejectANumberThatIsNotFinite(float x, float y, float width, float height)
    {
        await Assert.That(() => _camera.Viewport = new Rect(x, y, width, height))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    [Arguments(0, 360)]
    [Arguments(640, 0)]
    public async Task ConstructorShouldRejectAGameWithoutASize(int width, int height)
    {
        await Assert.That(() => new Camera2D(new SizeI(width, height)))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task ConstructorShouldNameTheViewportItRejects()
    {
        await Assert.That(() => new Camera2D(new Rect(0f, 0f, -1f, 360f)))
                    .ThrowsExactly<ArgumentOutOfRangeException>()
                    .WithParameterName("viewport");
    }
}
