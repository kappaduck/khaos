// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Brickfall.Effects;
using Brickfall.Hud;
using Brickfall.Play;

namespace Brickfall;

public sealed class BrickfallGame() : Game2D("Brickfall", Width, Height)
{
    private const int Height = 540;
    private const int Width = 960;

    private const int Seed = 1;

    private readonly Backdrop _backdrop = new(Width, Height);
    private readonly BallsLeft _ballsLeft = new();
    private readonly Match _match = new(Width, Height, new Random(Seed));
    private readonly Shake _shake = new(Width, Height);
    private readonly Shards _shards = new(Width, new Random(Seed));

    protected override void Initialize()
    {
        Mouse.CursorVisible = false;

        _match.Start();
    }

    protected override void OnEvent(Event e)
    {
        switch (e)
        {
            case CustomEvent { MatchEvents: BrickBroken brick }:
                React(brick);
                break;

            case CustomEvent { MatchEvents: BrickCollapsed brick }:
                _shards.Break(brick.Bounds, brick.Color, 1f);
                break;

            case CustomEvent { MatchEvents: WallFell }:
                _shake.Add(0.6f);
                Rumble(RumbleEffect.Pulse(0.7f, TimeSpan.FromMilliseconds(70), 2));
                break;

            case CustomEvent { MatchEvents: WallCleared cleared }:
                Clock.Speed = 0.25f;
                _shards.Celebrate(cleared.Ball.Y);
                _shake.Add(1f);
                Rumble(RumbleEffect.Fade(1f, 0f, TimeSpan.FromSeconds(1)));
                break;

            case CustomEvent { MatchEvents: WallBuilt }:
                Clock.Speed = 1f;
                break;

            case CustomEvent { MatchEvents: BallLost ball }:
                _shards.Splash(new Point(ball.Place.X, Height), ball.Glow);
                _shake.Add(0.8f);
                Rumble(RumbleEffect.Fade(0.9f, 0f, TimeSpan.FromMilliseconds(600)));
                break;

            case CustomEvent { MatchEvents: MatchLost }:
                Clock.Freeze(TimeSpan.FromMilliseconds(180));
                _shake.Add(1f);
                Rumble(RumbleEffect.Fade(1f, 0f, TimeSpan.FromSeconds(1)));
                break;

            case KeyPressed { Code: Scancode.Escape }:
                Exit();
                break;
        }
    }

    protected override void FixedUpdate(GameTime time)
    {
        float? pointer = Mouse.Delta.X != 0f ? Mouse.Position.X : null;
        _match.Step(Actions.Move.Value, pointer, Actions.Launch.WasPressed, time.Delta);
    }

    protected override void Update(GameTime time)
    {
        _ballsLeft.Count = _match.BallsLeft;

        _backdrop.Update(_match.Danger, time.Total);
        _shards.Update(time.Delta);
        _shake.Update(time.Real.Delta);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        _match.Glide(frame.Alpha);

        canvas.Draw(_backdrop);

        using (canvas.Push(_shake.Camera))
        {
            canvas.Draw(_match);
            canvas.Draw(_shards);
        }

        canvas.Draw(_ballsLeft);
    }

    private void React(BrickBroken brick)
    {
        float strength = MathF.Min(brick.Combo / 8f, 1f);

        Clock.Freeze(TimeSpan.FromMilliseconds(30f + (30f * strength)));
        Gamepads.FirstConnected.SetLight(brick.Color);

        _shards.Break(brick.Bounds, brick.Color, strength);
        _shake.Add(0.15f + (0.2f * strength));

        Rumble(RumbleEffect.Fade(0.2f + (0.5f * strength), 0f, TimeSpan.FromMilliseconds(120)));
    }

    private void Rumble(RumbleEffect effect) => Gamepads.FirstConnected.Rumble(effect);
}
