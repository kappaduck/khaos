namespace MyGame._1;

#if (empty)
public sealed class Game() : Game2D(1280, 720)
{
    protected override void Initialize() => Background = new Color(0x12, 0x43, 0x3D);

    protected override void Update(GameTime time)
    {
        if (Keyboard.WasPressed(Scancode.Escape))
            Exit();
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
    }
}
#else
// Click, or press Space, to add a duck. Make chaos, Khaos keeps the order.
public sealed class Game() : Game2D(1280, 720)
{
    private readonly List<Duck> _ducks = [];
    private Texture _kosmos;

    protected override void Initialize()
    {
        Background = new Color(0x12, 0x43, 0x3D);

        _kosmos = Assets.Load(Assets.Kosmos);
        _kosmos.PixelArt = true;

        AddDuck(Bounds.Center);
    }

    protected override void FixedUpdate(GameTime time)
    {
        if (Mouse.WasPressed(MouseButton.Left, out Point click))
            AddDuck(click);

        if (Keyboard.WasPressed(Scancode.Space))
            AddDuck(Bounds.Center);

        foreach (Duck duck in _ducks)
            duck.Swim(Bounds, time.Delta);
    }

    protected override void Update(GameTime time)
    {
        if (Keyboard.WasPressed(Scancode.Escape))
            Exit();
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Duck duck in _ducks)
        {
            duck.Glide(frame.Alpha);
            canvas.Draw(duck);
        }
    }

    private void AddDuck(Point place) => _ducks.Add(new Duck(_kosmos, place));
}
#endif
