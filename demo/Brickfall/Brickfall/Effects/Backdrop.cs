// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace Brickfall.Effects;

internal sealed class Backdrop(int width, int height) : IDrawable
{
    private static readonly Color _calm = Color.FromHex("#3B2A5E");
    private static readonly Color _danger = Color.FromHex("#B3283F");
    private static readonly Color _top = Color.FromHex("#141225");

    private Color _bottom = _calm;

    public void Draw(Canvas canvas)
    {
        Vertex topLeft = new(new Point(0f, 0f), _top);
        Vertex topRight = new(new Point(width, 0f), _top);
        Vertex bottomLeft = new(new Point(0f, height), _bottom);
        Vertex bottomRight = new(new Point(width, height), _bottom);

        canvas.DrawTriangles(topLeft, topRight, bottomLeft, bottomLeft, topRight, bottomRight);
    }

    public void Update(float danger, double seconds)
    {
        float pulse = 0.7f + (0.3f * (float)Math.Sin(seconds * 6d));
        _bottom = Color.Lerp(_calm, _danger, danger * pulse);
    }
}
