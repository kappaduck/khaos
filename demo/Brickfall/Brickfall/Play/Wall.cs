// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics.CodeAnalysis;

namespace Brickfall.Play;

internal sealed class Wall(int width) : Transformable, IDrawable
{
    public const int MaxRows = 8;
    public const int MostBricks = Columns * MaxRows;
    public const float RowStep = RowHeight + Gap;

    private const int Columns = 8;
    private const float DropSpeed = 260f;
    private const float Gap = 4f;
    private const float RowHeight = 24f;
    private const float Top = 44f;

    private readonly Brick[] _bricks = CreateBricks(width);

    private float _drop;
    private float _previousDrop;
    private float _targetDrop;

    public float LowestEdge
    {
        get
        {
            Brick? lowest = Array.FindLast(_bricks, static brick => brick.Standing);
            return lowest is null ? 0f : BoundsOf(lowest).Bottom;
        }
    }

    public int Standing { get; private set; }

    public Rect BoundsOf(Brick brick) => brick.Place.Offset(new Vector2(0f, _drop));

    public void Build(int rows)
    {
        Standing = Math.Min(rows, MaxRows) * Columns;

        for (int i = 0; i < _bricks.Length; i++)
            _bricks[i].Standing = i < Standing;

        _targetDrop = 0f;
        _drop = -(Top + (rows * RowStep));
        _previousDrop = _drop;
    }

    public void Collapse()
    {
        foreach (Brick brick in _bricks)
        {
            if (!brick.Standing)
                continue;

            TakeDown(brick);
            _ = EventQueue.TryPush(new BrickCollapsed(BoundsOf(brick), brick.Color));
        }
    }

    public void Draw(Canvas canvas)
    {
        using (canvas.Push(Transform))
        {
            foreach (Brick brick in _bricks)
            {
                if (brick.Standing)
                    canvas.Draw(brick);
            }
        }
    }

    public void Fall() => _targetDrop += RowStep;

    public void Glide(float alpha) => Position = new Point(0f, float.Lerp(_previousDrop, _drop, alpha));

    public void Step(float seconds)
    {
        _previousDrop = _drop;
        _drop = MathF.Min(_drop + (DropSpeed * seconds), _targetDrop);
    }

    public bool TryBreak(Circle ball, [NotNullWhen(true)] out Brick? broken)
    {
        foreach (Brick brick in _bricks)
        {
            if (!brick.Standing || !BoundsOf(brick).Intersects(ball))
                continue;

            TakeDown(brick);
            broken = brick;
            return true;
        }

        broken = null;
        return false;
    }

    private static Brick[] CreateBricks(int width)
    {
        float brickWidth = (width - (Gap * (Columns + 1))) / Columns;

        Brick[] bricks = new Brick[MostBricks];

        for (int i = 0; i < bricks.Length; i++)
        {
            int row = i / Columns;
            int column = i % Columns;

            Rect place = new(Gap + (column * (brickWidth + Gap)), Top + (row * RowStep), brickWidth, RowHeight);
            bricks[i] = new Brick(place, Palette.Rows[row]);
        }

        return bricks;
    }

    private void TakeDown(Brick brick)
    {
        brick.Standing = false;
        Standing--;
    }
}
