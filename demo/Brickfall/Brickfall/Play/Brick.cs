// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace Brickfall.Play;

internal sealed class Brick(Rect place, Color color) : IDrawable
{
    private readonly RectangleShape _face = new(place.Position, place.Size) { FillColor = color };
    private readonly RectangleShape _light = new(place.Position, new Size(place.Width, 4f)) { FillColor = Color.White.WithOpacity(0.3f) };
    private readonly RectangleShape _shadow = new(place.Position + new Vector2(4f, 5f), place.Size) { FillColor = Color.Black.WithOpacity(0.25f) };

    public Color Color => color;

    public Rect Place => place;

    public bool Standing { get; set; }

    public void Draw(Canvas canvas)
    {
        canvas.Draw(_shadow);
        canvas.Draw(_face);
        canvas.Draw(_light);
    }
}
