// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Input actions"

return KhaosApplication.CreateBuilder(args)
                       .Build<Pond>()
                       .Run();

[InputActions]
internal enum Controls
{
    [Stick(Scancode.A, Scancode.D, Scancode.W, Scancode.S)]
    [Stick(Scancode.Left, Scancode.Right, Scancode.Up, Scancode.Down)]
    [Stick(GamepadButton.DPadLeft, GamepadButton.DPadRight, GamepadButton.DPadUp, GamepadButton.DPadDown)]
    [Stick(GamepadStick.Left)]
    Sail,

    [Button(Scancode.Space, GamepadButton.South)]
    Horn,

    [Button(Scancode.Tab)]
    ChangeHorn
}

internal sealed class Pond() : Game2D(960, 540)
{
    private const float Radius = 18f;
    private const float RingLife = 1.2f;
    private const float Speed = 260f;

    private static readonly Color[] _colors = [Color.Gold, Color.Coral, Color.Aquamarine, Color.Lavender];

    private readonly Point[] _boats = [new(240f, 160f), new(720f, 160f), new(240f, 380f), new(720f, 380f)];
    private readonly Ring[] _rings = new Ring[32];

    private bool _choosingHorn;
    private int _nextRing;

    protected override void OnEvent(Event e)
    {
        if (_choosingHorn && e is KeyPressed { Code: not (Scancode.Tab or Scancode.Escape) } pressed)
        {
            Actions.Horn.Rebind(pressed.Code, GamepadButton.South);
            _choosingHorn = false;
        }
    }

    protected override void FixedUpdate(GameTime time)
    {
        foreach (PlayerInput player in Players)
        {
            if (!player.Connected)
                continue;

            Point moved = _boats[player.Seat] + (player.Actions.Sail.Value * Speed * time.Delta);
            _boats[player.Seat] = moved.Clamp(Bounds.Grow(-Radius));

            if (player.Actions.Horn.WasPressed)
                SoundHorn(player.Seat);
        }

        for (int i = 0; i < _rings.Length; i++)
            _rings[i].Life -= time.Delta;
    }

    private void SoundHorn(int player)
    {
        _rings[_nextRing] = new Ring { Center = _boats[player], Life = RingLife, Player = player };
        _nextRing = (_nextRing + 1) % _rings.Length;
    }

    protected override void Update(GameTime time)
    {
        if (Keyboard.WasPressed(Scancode.Escape))
            Exit();

        if (Actions.ChangeHorn.WasPressed)
            _choosingHorn = true;

        Background = _choosingHorn ? Color.DarkSlateBlue : Color.SteelBlue;
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Ring ring in _rings)
        {
            if (ring.Life <= 0f)
                continue;

            float age = RingLife - ring.Life;
            canvas.Draw(new Circle(ring.Center, Radius + (age * 160f)), _colors[ring.Player], 4f * ring.Life / RingLife);
        }

        foreach (PlayerInput player in Players)
        {
            if (!player.Connected)
                continue;

            Point boat = _boats[player.Seat];
            canvas.Fill(new Circle(boat, Radius), _colors[player.Seat]);
            canvas.DrawLine(boat, boat + new Vector2(0f, -2.4f * Radius), Color.White, 3f);
        }
    }

    private struct Ring
    {
        public Point Center;
        public float Life;
        public int Player;
    }
}
