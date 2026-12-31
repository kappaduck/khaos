// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace Brickfall.Play;

internal sealed class Ball(int width) : Transformable, IDrawable
{
    private const float FastestSpeed = 720f;
    private const float Radius = 8f;
    private const float SlowestSpeed = 480f;
    private const float SpeedPerBrick = 8f;
    private const float SteepestTurn = 55f;

    private static readonly Color _cold = Color.FromHex("#9CE5FF");
    private static readonly Color _hot = Color.FromHex("#FFB347");

    private readonly CircleShape _core = new(Radius);
    private readonly CircleShape _halo = new(Radius * 1.9f);
    private readonly Trail _trail = new(Radius);

    private Point _previous;
    private float _speed;
    private Vector2 _velocity;

    public Point Center { get; private set; }

    public Circle Circle => new(Center, Radius);

    public bool Falling => _velocity.Y > 0f;

    public Color Glow => Color.Lerp(_cold, _hot, (_speed - SlowestSpeed) / (FastestSpeed - SlowestSpeed));

    public void BounceOff(Rect brick)
    {
        bool fromSide = Rect.TryIntersect(Circle.Bounds, brick, out Rect overlap) && overlap.Width < overlap.Height;

        _velocity = fromSide
            ? _velocity with { X = AwayFrom(brick.Center.X, Center.X, _velocity.X) }
            : _velocity with { Y = AwayFrom(brick.Center.Y, Center.Y, _velocity.Y) };

        _speed = MathF.Min(_speed + SpeedPerBrick, FastestSpeed);
        _velocity = _velocity.NormalizeOrZero() * _speed;
    }

    public void BounceOffEdges()
    {
        if (Center.X < Radius)
        {
            _velocity = _velocity with { X = MathF.Abs(_velocity.X) };
        }
        else if (Center.X > width - Radius)
        {
            _velocity = _velocity with { X = -MathF.Abs(_velocity.X) };
        }

        if (Center.Y < Radius)
            _velocity = _velocity with { Y = MathF.Abs(_velocity.Y) };
    }

    public void BounceUp(float top, float side)
    {
        Center = Center with { Y = top - Radius };
        Aim(side);
    }

    public void Draw(Canvas canvas)
    {
        canvas.Draw(_trail);

        using (canvas.Push(Transform))
        {
            canvas.Draw(_halo);
            canvas.Draw(_core);
        }
    }

    public void Glide(float alpha)
    {
        Position = Point.Lerp(_previous, Center, alpha);

        _halo.FillColor = Glow.WithOpacity(0.18f);
        _trail.Color = Glow;
        _trail.Head = Position;
    }

    public void Launch(float side)
    {
        _speed = SlowestSpeed;
        Aim(side);
    }

    public void RestOn(Point place)
    {
        _previous = Center;
        Center = place + (Vector2.Up * Radius);
        _velocity = Vector2.Zero;
        _trail.Clear();
    }

    public void Step(float seconds)
    {
        _trail.Add(Center);

        _previous = Center;
        Center += _velocity * seconds;
    }

    private void Aim(float side) => _velocity = Vector2.FromAngle(Angle.FromDegrees((side * SteepestTurn) - 90f), _speed);

    private static float AwayFrom(float brick, float ball, float speed) => ball < brick ? -MathF.Abs(speed) : MathF.Abs(speed);
}
