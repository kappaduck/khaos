namespace MyGame._1;

#if (empty)
public sealed class Game() : Game2D(1280, 720)
{
    protected override void Initialize() => Background = new Color(0x12, 0x43, 0x3D);

    protected override void OnEvent(in Event e)
    {
        if (e is KeyPressed { Code: Scancode.Escape })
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

    protected override void Initialize()
    {
        Background = Pond;
        Add(Bounds.Center);
    }

    protected override void OnEvent(in Event e)
    {
        switch (e)
        {
            case MouseButtonPressed { Button: MouseButton.Left } click:
                Add(click.Position);
                break;

            case KeyPressed { Code: Scancode.Space }:
                Add(Bounds.Center);
                break;

            case KeyPressed { Code: Scancode.Escape }:
                Exit();
                break;
        }
    }

    protected override void FixedUpdate(in GameTime time)
    {
        foreach (ref Duck duck in _ducks.AsSpan(0, _count))
        {
            duck.Previous = duck.Position;
            duck.Position += duck.Velocity * time.Delta;
            duck.Velocity = new Vector2(
                Bounce(duck.Position.X, duck.Velocity.X, Bounds.Width),
                Bounce(duck.Position.Y, duck.Velocity.Y, Bounds.Height));
        }
    }

    protected override void Draw(Canvas canvas, in Frame frame)
    {
        foreach (Duck duck in _ducks.AsSpan(0, _count))
        {
            // Between its last two steps, so the duck glides whatever the frame rate.
            Point position = Point.Lerp(duck.Previous, duck.Position, frame.Alpha);

            // Mirrored when it swims to the left.
            Vector2 scale = new(duck.Velocity.X < 0f ? -1f : 1f, 1f);

            using (canvas.Push(Transform.Create(position, Angle.Zero, scale)))
                DrawDuck(canvas);
        }
    }

    // Kosmos, around (0, 0), which Push places where the duck is.
    private static void DrawDuck(Canvas canvas)
    {
        canvas.Fill(new Circle(new Point(-8f, 12f), 32f), Color.MediumTurquoise);
        canvas.Fill(new Circle(new Point(-16f, 16f), 16f), Color.LightSeaGreen);
        canvas.Fill(new Rect(30f, -24f, 18f, 8f), Color.Tomato);
        canvas.Fill(new Circle(new Point(16f, -20f), 20f), Color.MediumTurquoise);
        canvas.Fill(new Circle(new Point(22f, -25f), 3f), Color.Black);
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
