// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Keyboard"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
public sealed class Game() : Game2D(960, 540)
{
    private Sprite _kosmos;
    private float _ripple = 1f;
    private Point _ripplePlace;

    protected override void Initialize()
    {
        Background = new Color(24, 62, 104);

        Texture image = Assets.Load(Assets.Kosmos);
        image.PixelArt = true;

        _kosmos = new Sprite(image, Bounds.Center) { Origin = new Point(48f, 48f) };
    }

    protected override void FixedUpdate(GameTime time)
    {
        Swim(time.Delta);

        // Once for each press, even when the player holds the key
        if (Keyboard.WasPressed(Scancode.Space))
        {
            _ripple = 0f;
            _ripplePlace = _kosmos.Position;
        }

        _ripple = MathF.Min(_ripple + time.Delta, 1f);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        canvas.Draw(new Circle(_ripplePlace, 50f + (_ripple * 250f)), Color.LightCyan.WithOpacity(1f - _ripple), 6f);
        canvas.Draw(_kosmos);
    }

    // <swim>
    private void Swim(float seconds)
    {
        Vector2 direction = Vector2.Zero;

        if (Keyboard.IsDown(Scancode.A) || Keyboard.IsDown(Scancode.Left))
            direction += Vector2.Left;

        if (Keyboard.IsDown(Scancode.D) || Keyboard.IsDown(Scancode.Right))
            direction += Vector2.Right;

        if (Keyboard.IsDown(Scancode.W) || Keyboard.IsDown(Scancode.Up))
            direction += Vector2.Up;

        if (Keyboard.IsDown(Scancode.S) || Keyboard.IsDown(Scancode.Down))
            direction += Vector2.Down;

        float speed = Keyboard.IsDown(Scancode.LeftShift) ? 600f : 300f;
        Point place = _kosmos.Position + (direction.NormalizeOrZero() * speed * seconds);

        _kosmos.Position = place.Clamp(Bounds.Grow(-48f));

        if (direction.X != 0f)
            _kosmos.Scale = new Vector2(direction.X, 1f);
    }
    // </swim>
}
// </game>

[AssetFolder("assets")]
internal static partial class Assets;
