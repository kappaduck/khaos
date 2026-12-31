// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Benchmarks.Engine;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Benchmarks.Frames.Shapes;

internal sealed class CircleScene
{
    private const float Outline = 2f;
    private const int Seed = 42;

    private readonly Circle[] _circles;
    private readonly Color[] _colors;
    private readonly CircleShape[] _shapes;

    private bool _moved;

    internal CircleScene(int circles)
    {
        Random random = new(Seed);

        _circles = new Circle[circles];
        _colors = new Color[circles];
        _shapes = new CircleShape[circles];

        for (int i = 0; i < circles; i++)
        {
            Point center = new(random.Next(DrawingGame.Width), random.Next(DrawingGame.Height));

            _circles[i] = new Circle(center, random.Next(4, 24));
            _colors[i] = new Color((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256));
            _shapes[i] = new CircleShape(_circles[i].Radius) { Position = center, FillColor = _colors[i], OutlineColor = Color.White, OutlineThickness = Outline };
        }
    }

    internal void DrawMovingShapes(Canvas canvas)
    {
        _moved = !_moved;
        Vector2 step = _moved ? Vector2.UnitX : -Vector2.UnitX;

        foreach (CircleShape shape in _shapes)
            shape.Position += step;

        DrawShapes(canvas);
    }

    internal void DrawShapes(Canvas canvas)
    {
        foreach (CircleShape shape in _shapes)
            canvas.Draw(shape);
    }

    internal void DrawWithMethods(Canvas canvas)
    {
        for (int i = 0; i < _circles.Length; i++)
        {
            canvas.Fill(_circles[i], _colors[i]);
            canvas.Draw(_circles[i], Color.White, Outline);
        }
    }
}
