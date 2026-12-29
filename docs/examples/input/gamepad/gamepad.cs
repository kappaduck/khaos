// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Gamepad"

return KhaosApplication.CreateBuilder(args)
                       .Build<Comet>()
                       .Run();

internal sealed class Comet() : Game2D(960, 540)
{
    private const float Radius = 20f;
    private const float Speed = 360f;

    private static readonly RumbleEffect _engine = RumbleEffect.Fade(0.8f, 0f, TimeSpan.FromSeconds(2));
    private static readonly RumbleEffect _knocks = RumbleEffect.Pulse(1f, TimeSpan.FromMilliseconds(80), 3);

    private Point _comet;
    private float _flash;

    private Gamepad Pad => Gamepads.FirstConnected;

    protected override void Initialize()
    {
        _comet = Bounds.Center;
        Background = Color.DimGray;
    }

    protected override void OnEvent(in Event e)
    {
        if (e is GamepadConnected or GamepadDisconnected)
            Background = Gamepads.ConnectedCount > 0 ? Color.MidnightBlue : Color.DimGray;
    }

    protected override void FixedUpdate(in GameTime time)
    {
        Point moved = _comet + (Pad.LeftStick * Speed * time.Delta);
        _comet = moved.Clamp(Bounds.Grow(-Radius));

        if (Pad.WasPressed(GamepadButton.South))
        {
            _flash = 1f;
            Pad.Rumble(_knocks);
        }

        if (Pad.WasPressed(GamepadButton.East))
            Pad.Rumble(_engine);

        _flash = MathF.Max(0f, _flash - (3f * time.Delta));
    }

    protected override void Update(in GameTime time)
    {
        if (Keyboard.WasPressed(Scancode.Escape))
            Exit();
    }

    protected override void Draw(Canvas canvas, in Frame frame)
    {
        float radius = Radius * (1f + (2f * Pad.RightTrigger));

        canvas.Fill(new Circle(_comet, radius + (60f * _flash)), Color.SteelBlue);
        canvas.Fill(new Circle(_comet, radius), Pad.IsDown(GamepadButton.West) ? Color.Orange : Color.Gold);
        canvas.Fill(new Circle(_comet + (Pad.RightStick * (radius + 30f)), 6f), Color.White);
    }
}
