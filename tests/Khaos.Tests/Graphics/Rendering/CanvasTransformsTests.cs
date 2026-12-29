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
internal sealed class CanvasTransformsTests : IDisposable
{
    private static readonly Transform _moveRight = Transform.CreateTranslation(new Vector2(100f, 0f));
    private static readonly Transform _turn = Transform.CreateRotation(Angle.FromDegrees(90f));

    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Canvas _canvas;
    private readonly Renderer _renderer;

    public CanvasTransformsTests()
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
    public async Task TransformShouldBeTheIdentityAtFirst()
    {
        Transform transform = _canvas.Transform;

        await transform.Should().BeEqualTo(Transform.Identity);
    }

    [Test]
    public async Task PushShouldMakeTheTransformCurrent()
    {
        Transform transform;

        using (_canvas.Push(_moveRight))
        {
            transform = _canvas.Transform;
        }

        await transform.Should().BeEqualTo(_moveRight);
    }

    [Test]
    public async Task PushInsideAPushShouldApplyTheInnerTransformFirst()
    {
        Transform transform;

        using (_canvas.Push(_moveRight))
        using (_canvas.Push(_turn))
        {
            transform = _canvas.Transform;
        }

        await transform.Should().BeEqualTo(_moveRight * _turn);
    }

    [Test]
    public async Task DisposeShouldGiveThePreviousTransformBack()
    {
        Transform transform;

        using (_canvas.Push(_moveRight))
        {
            using (_canvas.Push(_turn))
            {
            }

            transform = _canvas.Transform;
        }

        await transform.Should().BeEqualTo(_moveRight);
    }

    [Test]
    public async Task DisposeShouldThrowTheSecondTime()
    {
        await Assert.That(() =>
        {
            RenderScope scope = _canvas.Push(_moveRight);

            scope.Dispose();
            scope.Dispose();
        }).ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task DisposeShouldThrowBeforeTheScopePushedInsideIt()
    {
        await Assert.That(() =>
        {
            RenderScope outer = _canvas.Push(_moveRight);
            _ = _canvas.Push(_turn);

            outer.Dispose();
        }).ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task EndFrameShouldThrowForAPushNeverDisposed()
    {
        _ = _canvas.Push(_moveRight);

        await Assert.That(_canvas.EndFrame)
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task EndFrameShouldForgetAPushNeverDisposed()
    {
        _ = _canvas.Push(_moveRight);

        try
        {
            _canvas.EndFrame();
        }
        catch (InvalidOperationException)
        {
        }

        await _canvas.Transform.Should().BeEqualTo(Transform.Identity);
    }

    [Test]
    public async Task EndFrameShouldGiveTheWholeGameBackAfterACameraNeverDisposed()
    {
        _ = _canvas.Push(new Camera2D(new SizeI(100, 100)) { Viewport = new RectI(0, 0, 100, 100) });

        try
        {
            _canvas.EndFrame();
        }
        catch (InvalidOperationException)
        {
        }

        _canvas.Fill(new Rect(200f, 200f, 10f, 10f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 205, 205).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task PushShouldKeepEveryTransformHoweverDeep()
    {
        Point deepest = OriginInside(20);

        await deepest.Should().BeEqualTo(new Point(20f, 0f));
        await _canvas.Transform.Should().BeEqualTo(Transform.Identity);
    }

    [Test]
    public async Task FillRectShouldMoveWithAPush()
    {
        using (_canvas.Push(_moveRight))
        {
            _canvas.Fill(new Rect(10f, 10f, 20f, 10f), Color.Teal);
        }

        await SDLRender.ReadPixel(_renderer, 110, 10).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task FillRectShouldTurnWithAPush()
    {
        using (_canvas.Push(_moveRight * _turn))
        {
            _canvas.Fill(new Rect(10f, 0f, 20f, 1f), Color.Teal);
        }

        await SDLRender.ReadPixel(_renderer, 99, 20).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 120, 0).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task FillRectShouldDrawAsBeforeOnceThePushIsDisposed()
    {
        using (_canvas.Push(_moveRight))
        {
        }

        _canvas.Fill(new Rect(10f, 10f, 20f, 10f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    public async Task PushShouldDrawTheLevelThroughACamera()
    {
        Camera2D camera = new(new SizeI(640, 360)) { Center = new Point(420f, 180f) };

        using (_canvas.Push(camera))
        {
            _canvas.Fill(new Rect(110f, 10f, 20f, 10f), Color.Teal);
        }

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 110, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task PushShouldPutTheLevelInTheViewportOfACamera()
    {
        Camera2D camera = new(new RectI(320, 0, 320, 360));

        using (_canvas.Push(camera))
        {
            _canvas.Fill(new Rect(0f, 0f, 10f, 10f), Color.Teal);
        }

        await SDLRender.ReadPixel(_renderer, 325, 5).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 5, 5).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task PushShouldDrawOnlyInTheViewportOfACamera()
    {
        Camera2D camera = new(new RectI(0, 0, 320, 360));

        using (_canvas.Push(camera))
        {
            _canvas.Fill(new Rect(0f, 0f, 640f, 360f), Color.Teal);
        }

        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 330, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task DisposeShouldGiveTheWholeGameBackAfterACamera()
    {
        Camera2D camera = new(new RectI(0, 0, 320, 360));

        using (_canvas.Push(camera))
        {
        }

        _canvas.Fill(new Rect(0f, 0f, 640f, 360f), Color.Teal);

        await SDLRender.ReadPixel(_renderer, 330, 10).Should().BeEqualTo(Color.Teal);
    }

    [Test]
    [OffscreenOnly]
    public async Task PushShouldCountTheViewportOfACameraInUnitsOfTheGame()
    {
        _renderer.UseGameSize(new SizeI(320, 180), Scaling.Letterbox, Color.Black);
        _canvas.Clear(Color.Black);
        Camera2D camera = new(new RectI(160, 0, 160, 180));

        using (_canvas.Push(camera))
        {
            _canvas.Fill(new Rect(0f, 0f, 160f, 180f), Color.Teal);
        }

        await SDLRender.ReadPixel(_renderer, 330, 10).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 310, 10).Should().BeEqualTo(Color.Black);
    }

    [Test]
    [OffscreenOnly]
    public async Task ClearShouldFillTheWholeGameInsideACamera()
    {
        _renderer.UseGameSize(new SizeI(320, 240), Scaling.Letterbox, Color.MidnightBlue);
        Camera2D camera = new(new RectI(160, 0, 160, 240));

        using (_canvas.Push(camera))
        {
            _canvas.Clear(Color.Teal);
        }

        await SDLRender.ReadPixel(_renderer, 100, 10).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 400, 10).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 10, 10).Should().BeEqualTo(Color.MidnightBlue);
    }

    [Test]
    [OffscreenOnly]
    public async Task ClearShouldKeepTheViewportOfTheCamera()
    {
        _renderer.UseGameSize(new SizeI(320, 240), Scaling.Letterbox, Color.MidnightBlue);
        Camera2D camera = new(new RectI(160, 0, 160, 240));

        using (_canvas.Push(camera))
        {
            _canvas.Clear(Color.Teal);
            _canvas.Fill(new Rect(0f, 0f, 160f, 240f), Color.White);
        }

        await SDLRender.ReadPixel(_renderer, 100, 10).Should().BeEqualTo(Color.Teal);
        await SDLRender.ReadPixel(_renderer, 400, 10).Should().BeEqualTo(Color.White);
    }

    [Test]
    public async Task PushShouldThrowForACameraInsideAnotherPush()
    {
        Camera2D camera = new(new SizeI(640, 360));

        await Assert.That(() =>
        {
            using (_canvas.Push(_moveRight))
            using (_canvas.Push(camera))
            {
            }
        }).ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task PushShouldRejectAMissingCamera()
    {
        await Assert.That(() =>
        {
            using (_canvas.Push((Camera2D)null!))
            {
            }
        }).ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    public async Task PixelsPerUnitShouldIncludeTheScaleOfAPush()
    {
        float pixelsPerUnit;

        using (_canvas.Push(Transform.CreateScale(3f)))
        {
            pixelsPerUnit = _canvas.PixelsPerUnit;
        }

        await pixelsPerUnit.Should().BeEqualTo(3f);
    }

    [Test]
    [Arguments(3f, 1f)]
    [Arguments(1f, 3f)]
    public async Task PixelsPerUnitShouldFollowTheSideThatIsStretchedTheMost(float width, float height)
    {
        float pixelsPerUnit;

        using (_canvas.Push(Transform.CreateScale(new Vector2(width, height))))
        {
            pixelsPerUnit = _canvas.PixelsPerUnit;
        }

        await pixelsPerUnit.Should().BeEqualTo(3f);
    }

    private Point OriginInside(int pushes)
    {
        if (pushes == 0)
            return _canvas.Transform.TransformPoint(Point.Zero);

        using (_canvas.Push(Transform.CreateTranslation(Vector2.UnitX)))
            return OriginInside(pushes - 1);
    }
}
