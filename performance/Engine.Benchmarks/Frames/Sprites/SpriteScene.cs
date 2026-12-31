// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Benchmarks.Engine;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Benchmarks.Frames.Sprites;

internal sealed class SpriteScene
{
    private const string Image = "assets/tile.png";
    private const int Seed = 42;

    private readonly Camera2D _camera = new(new SizeI(DrawingGame.Width, DrawingGame.Height));
    private readonly Point[] _positions;
    private readonly Vertex[] _quads;
    private readonly Sprite[] _sprites;

    private bool _moved;
    private Texture _texture = null!;

    internal SpriteScene(int sprites)
    {
        Random random = new(Seed);

        _positions = new Point[sprites];
        _quads = new Vertex[sprites * Quad.Vertices];
        _sprites = new Sprite[sprites];

        for (int i = 0; i < sprites; i++)
            _positions[i] = new Point(random.Next(DrawingGame.Width), random.Next(DrawingGame.Height));
    }

    internal void DrawInCamera(Canvas canvas)
    {
        using (canvas.Push(_camera))
            DrawSprites(canvas);
    }

    internal void DrawInOneCall(Canvas canvas)
    {
        Rect wholeImage = new(Point.Zero, _texture.Size);

        for (int i = 0; i < _positions.Length; i++)
            Quad.Write(new Rect(_positions[i], _texture.Size), Color.White, wholeImage, _quads.AsSpan(i * Quad.Vertices));

        canvas.DrawTriangles(_texture, _quads);
    }

    internal void DrawMovingSprites(Canvas canvas)
    {
        _moved = !_moved;
        Vector2 step = _moved ? Vector2.UnitX : -Vector2.UnitX;

        foreach (Sprite sprite in _sprites)
            sprite.Position += step;

        DrawSprites(canvas);
    }

    internal void DrawSprites(Canvas canvas)
    {
        foreach (Sprite sprite in _sprites)
            canvas.Draw(sprite);
    }

    internal void DrawTurningSprites(Canvas canvas)
    {
        Angle step = Angle.FromDegrees(1f);

        foreach (Sprite sprite in _sprites)
            sprite.Rotation += step;

        DrawSprites(canvas);
    }

    internal void DrawWithMethods(Canvas canvas)
    {
        foreach (Point position in _positions)
            canvas.Draw(_texture, position);
    }

    internal void Load(AssetLibrary assets)
    {
        _texture = assets.Load(Asset.Image(Image));

        for (int i = 0; i < _sprites.Length; i++)
            _sprites[i] = new Sprite(_texture) { Position = _positions[i], Origin = new Point(16f, 16f) };
    }
}
