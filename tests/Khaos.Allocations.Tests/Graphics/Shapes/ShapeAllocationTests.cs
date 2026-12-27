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

namespace KappaDuck.Khaos.Allocations.Tests.Graphics.Shapes;

[NotInParallel(Sequential.Engine)]
internal sealed class ShapeAllocationTests : IDisposable
{
    private readonly CircleShape _circle = new(40f) { Position = new Point(320f, 180f), OutlineThickness = 3f };
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };
    private readonly PolygonShape _polygon = new(new Point(0f, -24f), new Point(16f, 20f), new Point(0f, 12f), new Point(-16f, 20f)) { Position = new Point(320f, 180f), OutlineThickness = 2f };
    private readonly RectangleShape _rectangle = new(new Size(200f, 100f)) { Position = new Point(10f, 10f), OutlineThickness = 3f };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();
    private readonly Canvas _canvas;
    private readonly Renderer _renderer;

    public ShapeAllocationTests()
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
    public async Task TransformShouldNotAllocate()
    {
        long allocated = Allocated.By(_rectangle, static shape => shape.Transform);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForARectangleThatDoesNotChange()
    {
        long allocated = Allocated.By((canvas: _canvas, shape: _rectangle), static state => state.canvas.Draw(state.shape));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForARectangleThatMoves()
    {
        long allocated = Allocated.By((canvas: _canvas, shape: _rectangle), static state =>
        {
            state.shape.Position += new Vector2(1f, 0f);
            state.canvas.Draw(state.shape);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForARectangleThatTurns()
    {
        long allocated = Allocated.By((canvas: _canvas, shape: _rectangle), static state =>
        {
            state.shape.Rotation += Angle.FromDegrees(5f);
            state.canvas.Draw(state.shape);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForACircleThatDoesNotChange()
    {
        long allocated = Allocated.By((canvas: _canvas, shape: _circle), static state => state.canvas.Draw(state.shape));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForACircleThatMoves()
    {
        long allocated = Allocated.By((canvas: _canvas, shape: _circle), static state =>
        {
            state.shape.Position += new Vector2(1f, 0f);
            state.canvas.Draw(state.shape);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForACircleThatChangesColor()
    {
        long allocated = Allocated.By((canvas: _canvas, shape: _circle), static state =>
        {
            state.shape.FillColor = state.shape.FillColor == Color.Teal ? Color.Crimson : Color.Teal;
            state.canvas.Draw(state.shape);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForAPolygonThatChangesColor()
    {
        long allocated = Allocated.By((canvas: _canvas, shape: _polygon), static state =>
        {
            state.shape.FillColor = state.shape.FillColor == Color.Teal ? Color.Crimson : Color.Teal;
            state.canvas.Draw(state.shape);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForAPolygonWhosePointsMove()
    {
        long allocated = Allocated.By((canvas: _canvas, shape: _polygon), static state =>
        {
            float tip = state.shape.Points[0].Y - 1f;

            state.shape.Points = [new Point(0f, tip), new Point(16f, 20f), new Point(0f, 12f), new Point(-16f, 20f)];
            state.canvas.Draw(state.shape);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldLeaveRoomForTheNextStepOfAGrowingCircle()
    {
        CircleShape growing = new(3f) { Position = new Point(320f, 180f) };
        _canvas.Draw(growing);

        long allocated = Allocated.By((canvas: _canvas, shape: growing), static state =>
        {
            state.shape.Radius += 4f;
            state.canvas.Draw(state.shape);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForADrawableOfTheGame()
    {
        long allocated = Allocated.By((canvas: _canvas, drawable: new Flag()), static state => state.canvas.Draw(state.drawable));

        await allocated.Should().BeZero();
    }

    private sealed class Flag : IDrawable
    {
        public void Draw(Canvas canvas)
        {
            canvas.Fill(new Rect(10f, 10f, 30f, 20f), Color.Crimson);
            canvas.Fill(new Rect(10f, 30f, 30f, 20f), Color.White);
        }
    }
}
