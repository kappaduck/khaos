// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Benchmarks.Engine;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Benchmarks.Frames.Shapes;

internal sealed class ShapeScene
{
    private const int Seed = 42;
    private const int TriangleVertices = 3;

    private readonly Circle[] _circles;
    private readonly Color[] _colors;
    private readonly Point[] _ends;
    private readonly Vertex[] _quads;
    private readonly Rect[] _rectangles;
    private readonly Vertex[] _triangles;

    internal ShapeScene(int shapes)
    {
        Random random = new(Seed);

        _circles = new Circle[shapes];
        _colors = new Color[shapes];
        _ends = new Point[shapes];
        _quads = new Vertex[shapes * Quad.Vertices];
        _rectangles = new Rect[shapes];
        _triangles = new Vertex[shapes * TriangleVertices];

        for (int i = 0; i < shapes; i++)
        {
            Point position = new(random.Next(DrawingGame.Width), random.Next(DrawingGame.Height));

            _colors[i] = new Color((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256));
            _ends[i] = new Point(random.Next(DrawingGame.Width), random.Next(DrawingGame.Height));
            _circles[i] = new Circle(position, random.Next(4, 24));
            _rectangles[i] = new Rect(position, new Size(random.Next(8, 48), random.Next(8, 48)));

            _triangles[i * TriangleVertices] = new Vertex(_rectangles[i].TopLeft, _colors[i]);
            _triangles[(i * TriangleVertices) + 1] = new Vertex(_rectangles[i].TopRight, Color.White);
            _triangles[(i * TriangleVertices) + 2] = new Vertex(_rectangles[i].BottomLeft, Color.Black);
        }
    }

    internal void DrawCircles(Canvas canvas)
    {
        for (int i = 0; i < _circles.Length; i++)
            canvas.Fill(_circles[i], _colors[i]);
    }

    internal void DrawLines(Canvas canvas)
    {
        for (int i = 0; i < _circles.Length; i++)
            canvas.DrawLine(_circles[i].Center, _ends[i], _colors[i], 2f);
    }

    internal void DrawRectangles(Canvas canvas)
    {
        for (int i = 0; i < _rectangles.Length; i++)
            canvas.Fill(_rectangles[i], _colors[i]);
    }

    internal void DrawRectanglesInOneCall(Canvas canvas)
    {
        for (int i = 0; i < _rectangles.Length; i++)
            Quad.Write(_rectangles[i], _colors[i], default, _quads.AsSpan(i * Quad.Vertices));

        canvas.DrawTriangles(_quads);
    }

    internal void DrawTrianglesInOneCall(Canvas canvas) => canvas.DrawTriangles(_triangles);
}
