// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Benchmarks.Frames.Sprites;

internal sealed class SheetScene
{
    private const int Columns = 38;
    private const int SheetColumns = 20;
    private const int SheetRows = 11;
    private const int TileSide = 32;

    private readonly Rect[] _places;
    private readonly RectI[] _regions;
    private readonly Sprite[] _sprites;

    private int _frame;
    private Texture _sheet = null!;
    private Texture _tile = null!;

    internal SheetScene(int tiles)
    {
        _places = new Rect[tiles];
        _regions = new RectI[tiles];
        _sprites = new Sprite[tiles];

        for (int i = 0; i < tiles; i++)
        {
            _places[i] = new Rect(((i % Columns) + 1) * TileSide, ((i / Columns) + 1) * TileSide, TileSide, TileSide);
            _regions[i] = RegionOf(i);
        }
    }

    internal void DrawAnimatedSprites(Canvas canvas)
    {
        _frame++;

        for (int i = 0; i < _sprites.Length; i++)
        {
            _sprites[i].Region = RegionOf(i + _frame);
            canvas.Draw(_sprites[i]);
        }
    }

    internal void DrawTiles(Canvas canvas)
    {
        for (int i = 0; i < _places.Length; i++)
            canvas.Draw(_sheet, _regions[i], _places[i]);
    }

    internal void DrawTilesOfTwoTextures(Canvas canvas)
    {
        for (int i = 0; i < _places.Length; i++)
        {
            if (i % 2 == 0)
            {
                canvas.Draw(_sheet, _regions[i], _places[i]);
            }
            else
            {
                canvas.Draw(_tile, new RectI(0, 0, TileSide, TileSide), _places[i]);
            }
        }
    }

    internal void Load(AssetLibrary assets)
    {
        _sheet = assets.Load(Asset.Image("assets/pond.png"));
        _tile = assets.Load(Asset.Image("assets/tile.png"));

        for (int i = 0; i < _sprites.Length; i++)
            _sprites[i] = new Sprite(_sheet, _places[i].Position, _regions[i]);
    }

    private static RectI RegionOf(int index)
    {
        int column = index % SheetColumns;
        int row = index / SheetColumns % SheetRows;

        return new RectI(column * TileSide, row * TileSide, TileSide, TileSide);
    }
}
