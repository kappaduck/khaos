// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace Brickfall.Play;

internal sealed class Trail(float radius) : IDrawable
{
    private const int Capacity = 18;

    private readonly Point[] _places = new Point[Capacity];

    private int _count;

    public Color Color { get; set; }

    public Point Head { get; set; }

    public void Add(Point place)
    {
        _count = Math.Min(_count + 1, Capacity);

        _places.AsSpan(0, _count - 1).CopyTo(_places.AsSpan(1));
        _places[0] = place;
    }

    public void Clear() => _count = 0;

    public void Draw(Canvas canvas)
    {
        Point from = Head;

        for (int i = 0; i < _count; i++)
        {
            float left = 1f - (i / (float)_count);

            canvas.DrawLine(from, _places[i], Color.WithOpacity(left * 0.5f), radius * 2f * left);
            from = _places[i];
        }
    }
}
