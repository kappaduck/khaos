namespace MyGame._1;

public sealed class Duck(Texture image, Point place) : IDrawable
{
    private const float Half = 48f;
    private const float Speed = 300f;

    private readonly Sprite _sprite = new(image) { Origin = new Point(Half, Half) };

    private Point _position = place;
    private Point _previous = place;
    private Vector2 _velocity = RandomDirection() * Speed;

    public void Draw(Canvas canvas) => canvas.Draw(_sprite);

    // The screen can show more pictures than the duck makes steps, so it is drawn between its last two.
    public void Glide(float alpha) => _sprite.Position = Point.Lerp(_previous, _position, alpha);

    public void Swim(Rect pond, float seconds)
    {
        _previous = _position;
        _position += _velocity * seconds;

        // At an edge, the duck turns back.
        if (_position.X < pond.Left + Half)
        {
            _velocity.X = MathF.Abs(_velocity.X);
        }
        else if (_position.X > pond.Right - Half)
        {
            _velocity.X = -MathF.Abs(_velocity.X);
        }

        if (_position.Y < pond.Top + Half)
        {
            _velocity.Y = MathF.Abs(_velocity.Y);
        }
        else if (_position.Y > pond.Bottom - Half)
        {
            _velocity.Y = -MathF.Abs(_velocity.Y);
        }

        // It looks where it goes.
        _sprite.Scale = new Vector2(_velocity.X < 0f ? -1f : 1f, 1f);
    }

    private static Vector2 RandomDirection()
    {
        Angle angle = Angle.FromDegrees(Random.Shared.Next(360));
        return new Vector2(angle.Cos, angle.Sin);
    }
}
