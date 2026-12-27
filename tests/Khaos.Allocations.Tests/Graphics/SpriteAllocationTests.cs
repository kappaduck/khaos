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

namespace KappaDuck.Khaos.Allocations.Tests.Graphics;

[NotInParallel(Sequential.Engine)]
internal sealed class SpriteAllocationTests : IDisposable
{
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();
    private readonly Canvas _canvas;
    private readonly Renderer _renderer;
    private readonly Sprite _sprite;
    private readonly Texture _texture;

    public SpriteAllocationTests()
    {
        _window.Open(null, _options);
        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);
        _canvas = new Canvas(_renderer);

        _texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);
        _sprite = new Sprite(_texture) { Position = new Point(10f, 10f) };
    }

    public void Dispose()
    {
        _texture.Unload();
        _renderer.Dispose();
        _window.Close();
        _session.Dispose();
    }

    [Test]
    public async Task DrawTextureShouldNotAllocateAtAPosition()
    {
        long allocated = Allocated.By((canvas: _canvas, texture: _texture), static state => state.canvas.Draw(state.texture, new Point(10f, 10f)));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawTextureShouldNotAllocateOverADestination()
    {
        long allocated = Allocated.By((canvas: _canvas, texture: _texture), static state => state.canvas.Draw(state.texture, new Rect(10f, 10f, 40f, 40f)));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawTextureShouldNotAllocateForARegion()
    {
        RectI region = new(2, 0, 2, 2);
        Rect destination = new(10f, 10f, 40f, 40f);

        long allocated = Allocated.By((_canvas, _texture, region, destination), static state => state._canvas.Draw(state._texture, state.region, state.destination));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForASpriteThatDoesNotChange()
    {
        long allocated = Allocated.By((canvas: _canvas, sprite: _sprite), static state => state.canvas.Draw(state.sprite));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForASpriteThatMoves()
    {
        long allocated = Allocated.By((canvas: _canvas, sprite: _sprite), static state =>
        {
            state.sprite.Position += new Vector2(1f, 0f);
            state.canvas.Draw(state.sprite);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForASpriteThatTurns()
    {
        long allocated = Allocated.By((canvas: _canvas, sprite: _sprite), static state =>
        {
            state.sprite.Rotation += Angle.FromDegrees(5f);
            state.canvas.Draw(state.sprite);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForASpriteThatChangesFrame()
    {
        long allocated = Allocated.By((canvas: _canvas, sprite: _sprite), static state =>
        {
            state.sprite.Region = state.sprite.Region == new RectI(0, 0, 2, 2) ? new RectI(2, 0, 2, 2) : new RectI(0, 0, 2, 2);
            state.canvas.Draw(state.sprite);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawTrianglesShouldNotAllocateWithAnImage()
    {
        long allocated = Allocated.By((canvas: _canvas, texture: _texture), static state => state.canvas.DrawTriangles(
            state.texture,
            new Vertex(new Point(100f, 10f), Color.White),
            new Vertex(new Point(190f, 190f), Color.White, new Point(4f, 0f)),
            new Vertex(new Point(10f, 190f), Color.White, new Point(0f, 4f))));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForAShapeWhoseImageChangesFrame()
    {
        CircleShape shape = new(40f) { Position = new Point(100f, 100f), Texture = _texture, Region = new RectI(0, 0, 2, 2), OutlineThickness = 2f };

        long allocated = Allocated.By((canvas: _canvas, shape), static state =>
        {
            state.shape.Region = state.shape.Region == new RectI(0, 0, 2, 2) ? new RectI(2, 0, 2, 2) : new RectI(0, 0, 2, 2);
            state.canvas.Draw(state.shape);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task DrawShouldNotAllocateForASpriteThatChangesColor()
    {
        long allocated = Allocated.By((canvas: _canvas, sprite: _sprite), static state =>
        {
            state.sprite.Color = state.sprite.Color == Color.Teal ? Color.Crimson : Color.Teal;
            state.canvas.Draw(state.sprite);
        });

        await allocated.Should().BeZero();
    }
}
