// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace Brickfall.Play;

internal sealed class Paddle(int width) : Transformable, IDrawable
{
    public const float Top = 468f;

    private const float HalfWidth = 60f;
    private const float Height = 14f;
    private const float Radius = Height / 2f;
    private const float Speed = 620f;

    private static readonly Color _color = Color.FromHex("#F4F1FF");

    private readonly RectangleShape _body = new(new Point(Radius - HalfWidth, -Height), new Size((HalfWidth - Radius) * 2f, Height)) { FillColor = _color };
    private readonly CircleShape _leftEnd = new(new Point(Radius - HalfWidth, -Radius), Radius) { FillColor = _color };
    private readonly CircleShape _rightEnd = new(new Point(HalfWidth - Radius, -Radius), Radius) { FillColor = _color };

    private float _flattened;
    private float _previousX = width / 2f;
    private float _x = width / 2f;

    public Rect Bounds => new(_x - HalfWidth, Top, HalfWidth * 2f, Height);

    public Point Middle => new(_x, Top);

    public void Draw(Canvas canvas)
    {
        using (canvas.Push(Transform))
        {
            canvas.Draw(_body);
            canvas.Draw(_leftEnd);
            canvas.Draw(_rightEnd);
        }
    }

    public void Flatten() => _flattened = 1f;

    public void Glide(float alpha)
    {
        Position = new Point(float.Lerp(_previousX, _x, alpha), Top + Height);
        Scale = new Vector2(1f + (0.12f * _flattened), 1f - (0.45f * _flattened));
    }

    public float SideOf(Point ball) => Math.Clamp((ball.X - _x) / HalfWidth, -1f, 1f);

    public void Step(float direction, float? pointer, float seconds)
    {
        _previousX = _x;
        _x = pointer ?? (_x + (direction * Speed * seconds));
        _x = Math.Clamp(_x, HalfWidth, width - HalfWidth);
        _flattened = MathF.Max(_flattened - (seconds * 6f), 0f);
    }
}
