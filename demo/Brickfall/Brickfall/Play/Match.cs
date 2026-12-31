// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace Brickfall.Play;

internal sealed class Match : IDrawable
{
    public const int StartingBalls = 3;

    private const int BouncesPerFall = 5;
    private const float ClearedSeconds = 0.3f;
    private const int FirstRows = 3;

    private readonly Ball _ball;
    private readonly Paddle _paddle;
    private readonly Random _random;
    private readonly Wall _wall;
    private readonly int _height;
    private int _bounces;
    private float _clearedFor;
    private int _combo;
    private bool _launched;
    private int _rows;

    public Match(int width, int height, Random random)
    {
        _height = height;
        _ball = new(width);
        _paddle = new(width);
        _wall = new(width);
        _random = random;

        EventQueue.Register<BrickCollapsed>(Wall.MostBricks);
    }

    public int BallsLeft { get; private set; }

    public float Danger => Math.Clamp(1f - ((Paddle.Top - _wall.LowestEdge) / (Wall.RowStep * 4f)), 0f, 1f);

    public void Draw(Canvas canvas)
    {
        canvas.Draw(_wall);
        canvas.Draw(_paddle);
        canvas.Draw(_ball);
    }

    public void Glide(float alpha)
    {
        _ball.Glide(alpha);
        _paddle.Glide(alpha);
        _wall.Glide(alpha);
    }

    public void Start()
    {
        BallsLeft = StartingBalls;
        BuildWall(FirstRows);
    }

    public void Step(float direction, float? pointer, bool launch, float seconds)
    {
        _paddle.Step(direction, pointer, seconds);
        _wall.Step(seconds);

        if (!_launched)
        {
            _ball.RestOn(_paddle.Middle);

            if (launch)
                Launch();

            return;
        }

        _ball.Step(seconds);
        _ball.BounceOffEdges();

        BounceOnPaddle();
        BreakBrick();

        if (_clearedFor > 0f)
        {
            WaitForNextWall(seconds);
        }
        else if (_wall.LowestEdge >= Paddle.Top)
        {
            Lose();
        }
        else if (_ball.Circle.Bounds.Top > _height)
        {
            LoseBall();
        }
    }

    private void Launch()
    {
        _launched = true;
        _ball.Launch(float.Lerp(-0.5f, 0.5f, _random.NextSingle()));
    }

    private void BounceOnPaddle()
    {
        if (!_ball.Falling || !_paddle.Bounds.Intersects(_ball.Circle))
            return;

        _ball.BounceUp(Paddle.Top, _paddle.SideOf(_ball.Center));
        _paddle.Flatten();

        _combo = 0;
        _bounces++;

        if (_bounces % BouncesPerFall != 0)
            return;

        _wall.Fall();
        _ = EventQueue.TryPush(new WallFell());
    }

    private void BreakBrick()
    {
        if (!_wall.TryBreak(_ball.Circle, out Brick? brick))
            return;

        Rect bounds = _wall.BoundsOf(brick);

        _ball.BounceOff(bounds);
        _ = EventQueue.TryPush(new BrickBroken(bounds, brick.Color, _combo));

        _combo++;

        if (_wall.Standing > 0)
            return;

        _clearedFor = ClearedSeconds;
        _ = EventQueue.TryPush(new WallCleared(_ball.Center));
    }

    private void WaitForNextWall(float seconds)
    {
        _clearedFor -= seconds;

        if (_clearedFor <= 0f)
            BuildWall(Math.Min(_rows + 1, Wall.MaxRows));
    }

    private void LoseBall()
    {
        BallsLeft--;
        _ = EventQueue.TryPush(new BallLost(_ball.Center, _ball.Glow));

        if (BallsLeft == 0)
        {
            Lose();
        }
        else
        {
            BackOnPaddle();
        }
    }

    private void Lose()
    {
        _wall.Collapse();
        _ = EventQueue.TryPush(new MatchLost());

        Start();
    }

    private void BuildWall(int rows)
    {
        _rows = rows;
        _bounces = 0;

        _wall.Build(rows);
        _ = EventQueue.TryPush(new WallBuilt());

        BackOnPaddle();
    }

    private void BackOnPaddle()
    {
        _combo = 0;
        _launched = false;
    }
}
