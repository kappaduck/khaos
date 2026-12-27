// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Graphics.Shapes;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Benchmarks.Frames;

internal enum ShapeDraw
{
    Rectangles,
    Circles,
    Lines,
    RectanglesInOneCall,
    TrianglesInOneCall,
    OutlinedCircles,
    CircleShapes,
    MovingCircleShapes
}

internal sealed class ShapeGame : Game2D
{
    private const int Height = 720;
    private const int Seed = 42;
    private const int Width = 1280;

    private readonly Point[] _centers;
    private readonly CircleShape[] _circles;
    private readonly Color[] _colors;
    private readonly Vertex[] _corners;
    private readonly Point[] _ends;
    private readonly int[] _indices;
    private readonly float[] _radii;
    private readonly Rect[] _rectangles;
    private readonly SDL_Vertex[] _vertices;

    private bool _moved;

    public ShapeGame(int shapes) : base("Benchmarks", Width, Height)
    {
        Random random = new(Seed);

        _centers = new Point[shapes];
        _circles = new CircleShape[shapes];
        _colors = new Color[shapes];
        _corners = new Vertex[shapes * 3];
        _ends = new Point[shapes];
        _radii = new float[shapes];
        _rectangles = new Rect[shapes];
        _indices = new int[shapes * ShapeGeometry.RectangleIndices];
        _vertices = new SDL_Vertex[shapes * ShapeGeometry.RectangleVertices];

        for (int i = 0; i < shapes; i++)
        {
            _centers[i] = new Point(random.Next(Width), random.Next(Height));
            _colors[i] = new Color((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256));
            _ends[i] = new Point(random.Next(Width), random.Next(Height));
            _radii[i] = random.Next(4, 24);
            _rectangles[i] = new Rect(_centers[i].X, _centers[i].Y, random.Next(8, 48), random.Next(8, 48));
            _corners[i * 3] = new Vertex(_rectangles[i].TopLeft, _colors[i]);
            _corners[(i * 3) + 1] = new Vertex(_rectangles[i].TopRight, Color.White);
            _corners[(i * 3) + 2] = new Vertex(_rectangles[i].BottomLeft, Color.Black);
            _circles[i] = new CircleShape(_radii[i]) { Position = _centers[i], FillColor = _colors[i], OutlineColor = Color.White, OutlineThickness = 2f };
        }
    }

    internal ShapeDraw Draws { get; set; }

    protected internal override void Draw(Canvas canvas, in Frame frame)
    {
        switch (Draws)
        {
            case ShapeDraw.Rectangles:
                DrawRectangles(canvas);
                break;
            case ShapeDraw.Circles:
                DrawCircles(canvas);
                break;
            case ShapeDraw.Lines:
                DrawLines(canvas);
                break;
            case ShapeDraw.RectanglesInOneCall:
                DrawRectanglesInOneCall(canvas);
                break;
            case ShapeDraw.TrianglesInOneCall:
                canvas.DrawTriangles(_corners);
                break;
            case ShapeDraw.OutlinedCircles:
                DrawOutlinedCircles(canvas);
                break;
            case ShapeDraw.CircleShapes:
                DrawCircleShapes(canvas);
                break;
            case ShapeDraw.MovingCircleShapes:
                MoveCircleShapes();
                DrawCircleShapes(canvas);
                break;
            default:
                break;
        }
    }

    private void DrawCircleShapes(Canvas canvas)
    {
        for (int i = 0; i < _circles.Length; i++)
            canvas.Draw(_circles[i]);
    }

    private void DrawCircles(Canvas canvas)
    {
        for (int i = 0; i < _centers.Length; i++)
            canvas.Fill(new Circle(_centers[i], _radii[i]), _colors[i]);
    }

    private void DrawLines(Canvas canvas)
    {
        for (int i = 0; i < _centers.Length; i++)
            canvas.DrawLine(_centers[i], _ends[i], _colors[i], 2f);
    }

    private void DrawOutlinedCircles(Canvas canvas)
    {
        for (int i = 0; i < _centers.Length; i++)
        {
            canvas.Fill(new Circle(_centers[i], _radii[i]), _colors[i]);
            canvas.Draw(new Circle(_centers[i], _radii[i]), Color.White, 2f);
        }
    }

    private void DrawRectangles(Canvas canvas)
    {
        for (int i = 0; i < _rectangles.Length; i++)
            canvas.Fill(_rectangles[i], _colors[i]);
    }

    private void DrawRectanglesInOneCall(Canvas canvas)
    {
        for (int i = 0; i < _rectangles.Length; i++)
        {
            int firstVertex = i * ShapeGeometry.RectangleVertices;
            Span<SDL_Vertex> vertices = _vertices.AsSpan(firstVertex);
            Span<int> indices = _indices.AsSpan(i * ShapeGeometry.RectangleIndices);

            ShapeGeometry.WriteRectangle(_rectangles[i], new SDL_FColor(_colors[i]), vertices, indices, firstVertex);
        }

        canvas.DrawTriangles(_vertices, _indices);
    }

    private void MoveCircleShapes()
    {
        _moved = !_moved;
        Vector2 step = _moved ? Vector2.UnitX : -Vector2.UnitX;

        for (int i = 0; i < _circles.Length; i++)
            _circles[i].Position += step;
    }
}
