namespace MyGame._1;

#if (empty)
public sealed class Game() : Game2D(1280, 720)
{
    protected override void Initialize() => Background = new Color(0x12, 0x43, 0x3D);

    protected override void Update(in GameTime time)
    {
        if (Keyboard.WasPressed(Scancode.Escape))
            Exit();
    }

    protected override void Draw(Canvas canvas, in Frame frame)
    {
    }
}
#else
// Click, or press Space, to add a duck. Make chaos, Khaos keeps the order.
public sealed class Game() : Game2D(1280, 720)
{
    private const float Speed = 300f;
    private const float HalfDuck = 48f;

    // A pond for Kosmos, the duck of Khaos, a little lighter than the ink of the bars around the game.
    private static readonly Color Pond = new(0x12, 0x43, 0x3D);

    // Room for every duck, made once, so adding a duck allocates nothing.
    private readonly Duck[] _ducks = new Duck[1000];
    private int _count;
    private Sprite _kosmos = null!;

    protected override void Initialize()
    {
        Background = Pond;

        Texture texture = Assets.Load(Asset.Image("assets/kosmos.png"));
        texture.PixelArt = true;

        _kosmos = new Sprite(texture) { Origin = new Point(HalfDuck, HalfDuck) };
        Add(Bounds.Center);
    }

    protected override void FixedUpdate(in GameTime time)
    {
        if (Mouse.WasPressed(MouseButton.Left, out Point click))
            Add(click);

        if (Keyboard.WasPressed(Scancode.Space))
            Add(Bounds.Center);

        foreach (ref Duck duck in _ducks.AsSpan(0, _count))
        {
            duck.Previous = duck.Position;
            duck.Position += duck.Velocity * time.Delta;
            duck.Velocity = new Vector2(
                Bounce(duck.Position.X, duck.Velocity.X, Bounds.Width),
                Bounce(duck.Position.Y, duck.Velocity.Y, Bounds.Height));
        }
    }

    protected override void Update(in GameTime time)
    {
        if (Keyboard.WasPressed(Scancode.Escape))
            Exit();
    }

    protected override void Draw(Canvas canvas, in Frame frame)
    {
        foreach (Duck duck in _ducks.AsSpan(0, _count))
        {
            // Between its last two steps, so the duck glides whatever the frame rate.
            _kosmos.Position = Point.Lerp(duck.Previous, duck.Position, frame.Alpha);
            _kosmos.Scale = new Vector2(duck.Velocity.X < 0f ? -1f : 1f, 1f);
            canvas.Draw(_kosmos);
        }
    }

    // Turns a duck back toward the inside when it reaches an edge.
    private static float Bounce(float position, float speed, float size)
        => position < HalfDuck ? MathF.Abs(speed) : position > size - HalfDuck ? -MathF.Abs(speed) : speed;

    private void Add(Point at)
    {
        if (_count == _ducks.Length)
            return;

        // The golden angle sends each new duck in another direction, the same at every run.
        Angle direction = Angle.FromDegrees(137.5f * _count);
        _ducks[_count++] = new Duck(at, new Vector2(direction.Cos, direction.Sin) * Speed);
    }

    private struct Duck(Point position, Vector2 velocity)
    {
        public Point Previous = position;
        public Point Position = position;
        public Vector2 Velocity = velocity;
    }
}
#endif
