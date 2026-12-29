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
internal sealed class CanvasShapesTests : IDisposable
{
    private static readonly Rect _box = new(10f, 10f, 20f, 10f);
    private static readonly Point _center = new(50f, 50f);

    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Canvas _canvas;
    private readonly Renderer _renderer;

    public CanvasShapesTests()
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
    public async Task FillRectShouldFillFromTheTopLeftCornerToTheBottomRightOne()
    {
        _canvas.Fill(_box, Color.Teal);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 29, 19).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task FillRectShouldLeaveWhatIsAroundUntouched()
    {
        _canvas.Fill(_box, Color.Teal);

        await SDLRender.ReadPixel(_renderer, 9, 9).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 30, 20).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task FillRectShouldLetTheBackgroundShowThroughATransparentColor()
    {
        _canvas.Fill(_box, new Color(255, 255, 255, 0));

        await SDLRender.ReadPixel(_renderer, 20, 15).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task FillRectShouldMixATranslucentColorWithTheBackground()
    {
        _canvas.Fill(_box, new Color(255, 255, 255, 128));

        await ((int)SDLRender.ReadPixel(_renderer, 20, 15).R).Should().BeCloseTo(128, 1);
    }

    [Test]
    public async Task FillRectShouldCoverTwiceAsManyPixelsAtAScaleOfTwo()
    {
        _renderer.UpdateScale(2f);

        _canvas.Fill(new Rect(10f, 10f, 10f, 10f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 20, 20).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 39, 39).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task FillRectShouldStopAtItsEdgeAtAScaleOfTwo()
    {
        _renderer.UpdateScale(2f);

        _canvas.Fill(new Rect(10f, 10f, 10f, 10f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 19, 19).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 40, 40).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task FillRectShouldDrawNothingForANegativeSize()
    {
        _canvas.Fill(new Rect(10f, 10f, -20f, 10f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 5, 15).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task FillRectShouldThrowOnceTheRendererIsDisposed()
    {
        _renderer.Dispose();

        await Assert.That(() => _canvas.Fill(_box, Color.Teal))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game has exited, so it cannot draw anymore.");
    }

    [Test]
    public async Task DrawRectShouldDrawTheFourCorners()
    {
        _canvas.Draw(_box, Color.Teal);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 29, 10).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 29, 19).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 10, 19).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawRectShouldDrawTheFourSides()
    {
        _canvas.Draw(_box, Color.Teal);

        await SDLRender.ReadPixel(_renderer, 20, 10).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 29, 15).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 20, 19).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 10, 15).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawRectShouldLeaveTheInsideUntouched()
    {
        _canvas.Draw(_box, Color.Teal);

        await SDLRender.ReadPixel(_renderer, 11, 11).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 28, 18).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawRectShouldStayInsideTheRectangle()
    {
        _canvas.Draw(_box, Color.Teal, 3f);

        await SDLRender.ReadPixel(_renderer, 9, 9).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 30, 20).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawRectShouldDrawSidesAsThickAsAsked()
    {
        _canvas.Draw(_box, Color.Teal, 3f);

        await SDLRender.ReadPixel(_renderer, 12, 12).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 13, 13).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawRectShouldFillTheRectangleWhenTheThicknessIsTooLarge()
    {
        _canvas.Draw(_box, Color.Teal, 100f);

        await SDLRender.ReadPixel(_renderer, 20, 15).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawRectShouldDrawNothingForAThicknessOfZero()
    {
        _canvas.Draw(_box, Color.Teal, 0f);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawRectShouldDrawNothingForANegativeSize()
    {
        _canvas.Draw(new Rect(10f, 10f, -20f, 10f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task FillCircleShouldFillTheCenter()
    {
        _canvas.Fill(new Circle(_center, 20f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 50, 50).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task FillCircleShouldReachItsRadiusInTheFourDirections()
    {
        _canvas.Fill(new Circle(_center, 20f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 69, 50).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 50, 69).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 30, 50).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 50, 30).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task FillCircleShouldStayInsideItsRadius()
    {
        _canvas.Fill(new Circle(_center, 20f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 70, 50).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 50, 70).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 29, 50).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 50, 29).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task FillCircleShouldLeaveTheCornersOfItsBoundingBoxUntouched()
    {
        _canvas.Fill(new Circle(_center, 20f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 31, 31).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 68, 68).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task FillCircleShouldCoverTwiceAsManyPixelsAtAScaleOfTwo()
    {
        _renderer.UpdateScale(2f);

        _canvas.Fill(new Circle(_center, 10f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 119, 100).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 120, 100).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task FillCircleShouldDrawNothingForARadiusOfZero()
    {
        _canvas.Fill(new Circle(_center, 0f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 50, 50).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task FillCircleShouldDrawNothingForANegativeRadius()
    {
        _canvas.Fill(new Circle(_center, -20f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 50, 50).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawCircleShouldDrawARingAsThickAsAsked()
    {
        _canvas.Draw(new Circle(_center, 20f), Color.Teal, 3f);

        await SDLRender.ReadPixel(_renderer, 69, 50).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 67, 50).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 66, 50).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawCircleShouldLeaveTheCenterUntouched()
    {
        _canvas.Draw(new Circle(_center, 20f), Color.Teal, 3f);

        await SDLRender.ReadPixel(_renderer, 50, 50).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawCircleShouldStayInsideItsRadius()
    {
        _canvas.Draw(new Circle(_center, 20f), Color.Teal, 3f);

        await SDLRender.ReadPixel(_renderer, 70, 50).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 50, 29).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawCircleShouldFillTheDiscWhenTheThicknessIsTooLarge()
    {
        _canvas.Draw(new Circle(_center, 20f), Color.Teal, 100f);

        await SDLRender.ReadPixel(_renderer, 50, 50).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawCircleShouldDrawNothingForAThicknessOfZero()
    {
        _canvas.Draw(new Circle(_center, 20f), Color.Teal, 0f);

        await SDLRender.ReadPixel(_renderer, 69, 50).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawCircleShouldDrawNothingForARadiusOfZero()
    {
        _canvas.Draw(new Circle(_center, 0f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 50, 50).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawTrianglesShouldGiveEachCornerItsColor()
    {
        _canvas.DrawTriangles(new Vertex(new Point(100f, 10f), Color.Red), new Vertex(new Point(190f, 190f), Color.Lime), new Vertex(new Point(10f, 190f), Color.Blue));

        Color top = SDLRender.ReadPixel(_renderer, 100, 14);
        Color right = SDLRender.ReadPixel(_renderer, 186, 188);
        Color left = SDLRender.ReadPixel(_renderer, 14, 188);

        await (top.R > 230, right.G > 230, left.B > 230).Should().BeEqualTo((true, true, true));
    }

    [Test]
    public async Task DrawTrianglesShouldBlendTheColorsInTheMiddle()
    {
        _canvas.DrawTriangles(new Vertex(new Point(100f, 10f), Color.Red), new Vertex(new Point(190f, 190f), Color.Lime), new Vertex(new Point(10f, 190f), Color.Blue));

        Color middle = SDLRender.ReadPixel(_renderer, 100, 130);

        await ((int)middle.R).Should().BeCloseTo(85, 3);
        await ((int)middle.G).Should().BeCloseTo(85, 3);
        await ((int)middle.B).Should().BeCloseTo(85, 3);
    }

    [Test]
    public async Task DrawTrianglesShouldDrawEveryTriangle()
    {
        _canvas.DrawTriangles(
        [
            new Vertex(new Point(0f, 0f), Color.Teal), new Vertex(new Point(20f, 0f), Color.Teal), new Vertex(new Point(0f, 20f), Color.Teal),
            new Vertex(new Point(100f, 0f), Color.Gold), new Vertex(new Point(120f, 0f), Color.Gold), new Vertex(new Point(100f, 20f), Color.Gold)
        ]);

        await SDLRender.ReadPixel(_renderer, 5, 5).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 105, 5).Should().BeEqualTo(Color.Gold);
        await SDLRender.ReadPixel(_renderer, 60, 5).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawTrianglesShouldDrawATriangleThatTurnsTheOtherWay()
    {
        _canvas.DrawTriangles(new Vertex(new Point(0f, 0f), Color.Teal), new Vertex(new Point(0f, 20f), Color.Teal), new Vertex(new Point(20f, 0f), Color.Teal));

        await SDLRender.ReadPixel(_renderer, 5, 5).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawTrianglesShouldMoveWithAPush()
    {
        using (_canvas.Push(Transform.CreateTranslation(new Vector2(100f, 0f))))
            _canvas.DrawTriangles(new Vertex(new Point(0f, 0f), Color.Teal), new Vertex(new Point(20f, 0f), Color.Teal), new Vertex(new Point(0f, 20f), Color.Teal));

        await SDLRender.ReadPixel(_renderer, 105, 5).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 5, 5).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawTrianglesShouldDrawNothingWithoutVertices()
    {
        _canvas.DrawTriangles();

        await SDLRender.ReadPixel(_renderer, 0, 0).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawTrianglesShouldRejectAnUnfinishedTriangle()
    {
        Vertex vertex = new(Point.Zero, Color.Teal);

        await Assert.That(() => _canvas.DrawTriangles(vertex, vertex, vertex, vertex)).ThrowsExactly<ArgumentException>().WithParameterName("vertices");
    }

    [Test]
    public async Task DrawTrianglesShouldThrowOnceTheRendererIsDisposed()
    {
        Vertex vertex = new(Point.Zero, Color.Teal);
        _renderer.Dispose();

        await Assert.That(() => _canvas.DrawTriangles(vertex, vertex, vertex)).ThrowsExactly<InvalidOperationException>().WithMessage("The game has exited, so it cannot draw anymore.");
    }

    [Test]
    public async Task DrawLineShouldDrawFromOneEndToTheOther()
    {
        _canvas.DrawLine(new Point(10f, 50f), new Point(40f, 50f), Color.Teal, 4f);

        await SDLRender.ReadPixel(_renderer, 10, 50).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 39, 50).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawLineShouldEndFlatAtBothEnds()
    {
        _canvas.DrawLine(new Point(10f, 50f), new Point(40f, 50f), Color.Teal, 4f);

        await SDLRender.ReadPixel(_renderer, 9, 50).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 40, 50).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawLineShouldPutHalfItsThicknessOnEachSide()
    {
        _canvas.DrawLine(new Point(10f, 50f), new Point(40f, 50f), Color.Teal, 4f);

        await SDLRender.ReadPixel(_renderer, 20, 48).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 20, 51).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawLineShouldBeNoThickerThanAsked()
    {
        _canvas.DrawLine(new Point(10f, 50f), new Point(40f, 50f), Color.Teal, 4f);

        await SDLRender.ReadPixel(_renderer, 20, 47).Should().BeEqualTo(Color.Black);
        await SDLRender.ReadPixel(_renderer, 20, 52).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawLineShouldDrawALineThatGoesDown()
    {
        _canvas.DrawLine(new Point(60f, 10f), new Point(60f, 40f), Color.Teal, 4f);

        await SDLRender.ReadPixel(_renderer, 58, 20).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 61, 20).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task DrawLineShouldDrawADiagonal()
    {
        _canvas.DrawLine(new Point(100f, 100f), new Point(130f, 130f), Color.Teal, 4f);

        await SDLRender.ReadPixel(_renderer, 115, 115).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 110, 120).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawLineShouldDrawNothingWhenBothEndsAreTheSamePoint()
    {
        _canvas.DrawLine(new Point(10f, 50f), new Point(10f, 50f), Color.Teal, 4f);

        await SDLRender.ReadPixel(_renderer, 10, 50).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DrawLineShouldDrawNothingForAThicknessOfZero()
    {
        _canvas.DrawLine(new Point(10f, 50f), new Point(40f, 50f), Color.Teal, 0f);

        await SDLRender.ReadPixel(_renderer, 20, 50).Should().BeEqualTo(Color.Black);
    }
}
