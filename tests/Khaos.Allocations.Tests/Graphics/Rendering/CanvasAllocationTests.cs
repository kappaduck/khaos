// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;
using System.Numerics;

namespace KappaDuck.Khaos.Allocations.Tests.Graphics.Rendering;

[NotInParallel(Sequential.Engine)]
internal sealed class CanvasAllocationTests : IDisposable
{
    private readonly Camera2D _camera = new(new RectI(0, 0, 320, 360)) { Zoom = 2f };
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();
    private readonly Canvas _canvas;
    private readonly Renderer _renderer;

    public CanvasAllocationTests()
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
    public async Task PushShouldNotAllocate()
    {
        long allocated = Allocated.By(_canvas, static canvas =>
        {
            using (canvas.Push(Transform.CreateTranslation(new Vector2(100f, 0f))))
            {
                _ = canvas.Transform;
            }
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task PushingACameraShouldNotAllocate()
    {
        long allocated = Allocated.By((canvas: _canvas, camera: _camera), static state =>
        {
            using (state.canvas.Push(state.camera))
            {
                state.canvas.Fill(new Rect(10f, 10f, 20f, 10f), Color.Teal);
            }
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawTrianglesShouldNotAllocate()
    {
        long allocated = Allocated.By(_canvas, static canvas
            => canvas.DrawTriangles(new Vertex(new Point(100f, 10f), Color.Red), new Vertex(new Point(190f, 190f), Color.Lime), new Vertex(new Point(10f, 190f), Color.Blue)));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawingInsideAPushShouldNotAllocate()
    {
        long allocated = Allocated.By(_canvas, static canvas =>
        {
            using (canvas.Push(Transform.CreateRotation(Angle.FromDegrees(30f))))
            {
                canvas.Fill(new Rect(10f, 10f, 20f, 10f), Color.Teal);
                canvas.Fill(new Circle(new Point(50f, 50f), 20f), Color.Teal);
            }
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ClearAndPresentShouldNotAllocate()
    {
        long allocated = Allocated.By((canvas: _canvas, renderer: _renderer), static state =>
        {
            state.canvas.Clear(Color.Teal);
            state.renderer.Present();
            state.canvas.EndFrame();
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task FillRectShouldNotAllocate()
    {
        long allocated = Allocated.By(_canvas, static canvas => canvas.Fill(new Rect(10f, 10f, 200f, 100f), Color.Teal));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawRectShouldNotAllocate()
    {
        long allocated = Allocated.By(_canvas, static canvas => canvas.Draw(new Rect(10f, 10f, 200f, 100f), Color.Teal, 3f));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task FillCircleShouldNotAllocate()
    {
        long allocated = Allocated.By(_canvas, static canvas => canvas.Fill(new Circle(new Point(320f, 180f), 40f), Color.Teal));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task FillCircleShouldNotAllocateForTheLargestCircle()
    {
        long allocated = Allocated.By(_canvas, static canvas => canvas.Fill(new Circle(new Point(320f, 180f), 5_000f), Color.Teal));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawCircleShouldNotAllocate()
    {
        long allocated = Allocated.By(_canvas, static canvas => canvas.Draw(new Circle(new Point(320f, 180f), 40f), Color.Teal, 3f));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawCircleShouldNotAllocateForTheLargestCircle()
    {
        long allocated = Allocated.By(_canvas, static canvas => canvas.Draw(new Circle(new Point(320f, 180f), 5_000f), Color.Teal, 3f));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawLineShouldNotAllocate()
    {
        long allocated = Allocated.By(_canvas, static canvas => canvas.DrawLine(new Point(10f, 10f), new Point(600f, 300f), Color.Teal, 3f));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task AFrameOfShapesShouldNotAllocate()
    {
        long allocated = Allocated.By((canvas: _canvas, renderer: _renderer), static state =>
        {
            state.canvas.Clear(Color.Black);
            state.canvas.Fill(new Rect(10f, 10f, 200f, 100f), Color.Teal);
            state.canvas.Draw(new Rect(10f, 10f, 200f, 100f), Color.White, 3f);
            state.canvas.Fill(new Circle(new Point(320f, 180f), 40f), Color.Crimson);
            state.canvas.Draw(new Circle(new Point(320f, 180f), 40f), Color.White, 3f);
            state.canvas.DrawLine(new Point(10f, 10f), new Point(600f, 300f), Color.White, 3f);
            state.renderer.Present();
            state.canvas.EndFrame();
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ClearShouldNotAllocateWhenItPaintsTheBars()
    {
        _renderer.UseGameSize(new SizeI(320, 240), Scaling.Letterbox, Color.Black);

        long allocated = Allocated.By(_canvas, static canvas => canvas.Clear(Color.Teal));

        await allocated.Should().BeZero();
    }
}
