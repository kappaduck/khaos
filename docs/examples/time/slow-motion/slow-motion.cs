// Copyright (c) KappaDuck.
// Licensed under the MIT license.

#:property Product="Slow motion"

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

// <game>
public sealed class Game() : Game2D(960, 540)
{
    private readonly Ball[] _balls = new Ball[14];

    private bool _paused;

    protected override void Initialize()
    {
        Background = Color.MidnightBlue;

        for (int i = 0; i < _balls.Length; i++)
            _balls[i] = new Ball(new Point(60f + (i * 64f), 100f + (i * 22f)), Color.Lerp(Color.Gold, Color.DeepPink, i / 13f));
    }

    protected override void FixedUpdate(GameTime time)
    {
        foreach (Ball ball in _balls)
            ball.Fall(time.Delta);
    }

    // <clock>
    protected override void Update(GameTime time)
    {
        if (Keyboard.WasPressed(Scancode.P) || Mouse.WasPressed(MouseButton.Right))
            _paused = !_paused;

        float playing = Mouse.IsDown(MouseButton.Left) ? 0.2f : 1f;
        Clock.Speed = _paused ? 0f : playing;
    }
    // </clock>

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Ball ball in _balls)
            canvas.Draw(ball);

        if (_paused)
            DrawPause(canvas, (float)frame.Time.Real.Total);
    }

    private static void DrawPause(Canvas canvas, float seconds)
    {
        Color color = Color.White.WithOpacity(0.6f + (0.4f * MathF.Sin(seconds * 4f)));

        canvas.Fill(new Rect(430f, 200f, 35f, 140f), color);
        canvas.Fill(new Rect(495f, 200f, 35f, 140f), color);
    }
}

public sealed class Ball(Point place, Color color) : IDrawable
{
    private const float Floor = 510f;

    private Point _place = place;
    private float _speed;

    public void Draw(Canvas canvas) => canvas.Fill(new Circle(_place, 26f), color);

    public void Fall(float seconds)
    {
        _speed += 900f * seconds;
        _place += new Vector2(0f, _speed * seconds);

        if (_place.Y > Floor)
        {
            _place = new Point(_place.X, Floor);
            _speed = -900f;
        }
    }
}
// </game>
