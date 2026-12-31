// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Benchmarks.Engine;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Benchmarks.Frames.Shapes;

internal sealed class KeptShapeScene
{
    private const string Image = "assets/tile.png";
    private const int Seed = 42;
    private const int Sides = 6;

    private readonly PolygonShape[] _hexagons;
    private readonly Rect[] _outlines;
    private readonly RectangleShape[] _rectangles;
    private readonly RectangleShape[] _textured;

    internal KeptShapeScene(int shapes)
    {
        Random random = new(Seed);

        _hexagons = new PolygonShape[shapes];
        _outlines = new Rect[shapes];
        _rectangles = new RectangleShape[shapes];
        _textured = new RectangleShape[shapes];

        for (int i = 0; i < shapes; i++)
        {
            Point position = new(random.Next(DrawingGame.Width), random.Next(DrawingGame.Height));
            Size size = new(random.Next(8, 48), random.Next(8, 48));

            _hexagons[i] = new PolygonShape(position, size.Width * 0.5f, Sides);
            _outlines[i] = new Rect(position, size);
            _rectangles[i] = new RectangleShape(position, size);
            _textured[i] = new RectangleShape(position, size);
        }
    }

    internal void DrawHexagons(Canvas canvas)
    {
        foreach (PolygonShape hexagon in _hexagons)
            canvas.Draw(hexagon);
    }

    internal void DrawRectangleOutlines(Canvas canvas)
    {
        foreach (Rect outline in _outlines)
            canvas.Draw(outline, Color.Gold, 2f);
    }

    internal void DrawRectangles(Canvas canvas)
    {
        foreach (RectangleShape rectangle in _rectangles)
            canvas.Draw(rectangle);
    }

    internal void DrawTexturedRectangles(Canvas canvas)
    {
        foreach (RectangleShape rectangle in _textured)
            canvas.Draw(rectangle);
    }

    internal void Load(AssetLibrary assets)
    {
        Texture texture = assets.Load(Asset.Image(Image));

        foreach (RectangleShape rectangle in _textured)
            rectangle.Texture = texture;
    }
}
