// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Keyboard"

return KhaosApplication.CreateBuilder(args)
                       .Build<Lantern>()
                       .Run();

internal sealed class Lantern() : Game2D(960, 540)
{
    private const float Radius = 24f;
    private const float Speed = 320f;

    private float _flash;
    private Point _lantern;

    protected override void Initialize()
    {
        Background = Color.MidnightBlue;
        _lantern = Bounds.Center;
    }

    protected override void FixedUpdate(in GameTime time)
    {
        Vector2 direction = Vector2.Zero;

        if (Keyboard.IsDown(Scancode.A) || Keyboard.IsDown(Scancode.Left))
            direction.X -= 1f;

        if (Keyboard.IsDown(Scancode.D) || Keyboard.IsDown(Scancode.Right))
            direction.X += 1f;

        if (Keyboard.IsDown(Scancode.W) || Keyboard.IsDown(Scancode.Up))
            direction.Y -= 1f;

        if (Keyboard.IsDown(Scancode.S) || Keyboard.IsDown(Scancode.Down))
            direction.Y += 1f;

        Point moved = _lantern + (direction.NormalizeOrZero() * Speed * time.Delta);
        _lantern = moved.Clamp(Bounds.Grow(-Radius));

        if (Keyboard.WasPressed(Scancode.Space))
            _flash = 1f;

        _flash = MathF.Max(0f, _flash - (3f * time.Delta));
    }

    protected override void Update(in GameTime time)
    {
        if (Keyboard.WasPressed(Scancode.Escape))
            Exit();
    }

    protected override void Draw(Canvas canvas, in Frame frame)
    {
        canvas.Fill(new Circle(_lantern, Radius + (72f * _flash)), Color.DarkGoldenrod);
        canvas.Fill(new Circle(_lantern, Radius), Keyboard.IsDown(Scancode.LeftShift) ? Color.Orange : Color.Gold);
    }
}
