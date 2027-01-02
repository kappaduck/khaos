// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Input actions"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
// <actions>
[InputActions]
internal enum Controls
{
    [Stick(Scancode.A, Scancode.D, Scancode.W, Scancode.S)]
    [Stick(Scancode.Left, Scancode.Right, Scancode.Up, Scancode.Down)]
    [Stick(GamepadStick.Left)]
    Swim,

    [Button(Scancode.Space, GamepadButton.South)]
    Ripple
}
// </actions>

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

    // <swim>
    protected override void FixedUpdate(GameTime time)
    {
        Vector2 direction = Actions.Swim.Value;
        Point place = _kosmos.Position + (direction * 400f * time.Delta);

        _kosmos.Position = place.Clamp(Bounds.Grow(-48f));
        _ripple = MathF.Min(_ripple + time.Delta, 1f);

        if (direction.X != 0f)
            _kosmos.Scale = new Vector2(MathF.Sign(direction.X), 1f);

        if (Actions.Ripple.WasPressed)
        {
            _ripple = 0f;
            _ripplePlace = _kosmos.Position;
        }
    }
    // </swim>

    protected override void Draw(Canvas canvas, Frame frame)
    {
        canvas.Draw(new Circle(_ripplePlace, 50f + (_ripple * 250f)), Color.LightCyan.WithOpacity(1f - _ripple), 6f);
        canvas.Draw(_kosmos);
    }
}
// </game>

[AssetFolder("assets")]
internal static partial class Assets;
