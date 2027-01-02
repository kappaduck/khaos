// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Gamepad"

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

    // <gamepad>
    protected override void FixedUpdate(GameTime time)
    {
        Gamepad pad = Gamepads.FirstConnected;
        Point place = _kosmos.Position + (pad.LeftStick * 400f * time.Delta);

        _kosmos.Position = place.Clamp(Bounds.Grow(-48f));
        _ripple = MathF.Min(_ripple + time.Delta, 1f);

        if (pad.WasPressed(GamepadButton.South))
        {
            _ripple = 0f;
            _ripplePlace = _kosmos.Position;

            pad.Rumble(0.6f, 0.3f, TimeSpan.FromSeconds(0.2));
        }
    }
    // </gamepad>

    protected override void Update(GameTime time)
    {
        Gamepad pad = Gamepads.FirstConnected;
        float size = 1f + pad.RightTrigger;

        _kosmos.Scale = new Vector2(pad.LeftStick.X < 0f ? -size : size, size);
        _kosmos.Color = Color.White.WithOpacity(pad.Connected ? 1f : 0.3f);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        canvas.Draw(new Circle(_ripplePlace, 50f + (_ripple * 250f)), Color.LightCyan.WithOpacity(1f - _ripple), 6f);
        canvas.Draw(_kosmos);
    }
}
// </game>

[AssetFolder("assets")]
internal static partial class Assets;
