# Make a hit feel good

Kosmos breaks a nut in three hits. On both sides, it is the same game, with the same rules and the same keys. Which one do you want to play?

![Twice the same three hits on a nut. On the left, the nut cracks and disappears. On the right, it also turns white and flat, pieces fly, and the picture shakes](../images/guides/hit.webp)

The right side has five effects, of a few lines each. On this page, you add them one at a time. In the [whole game](#the-whole-game), the keys <kbd>1</kbd> to
<kbd>5</kbd> turn each one on and off, so you can feel what it brings.

## One place for all of them

The rules say that the nut was hit, and nothing more. What the player feels goes in one method.

```csharp
_nut.Hit();

React(_nut.Broken ? 1f : 0.5f);
```

The number is the strength. The last hit breaks the nut, so it is twice as strong as the others. Without this, the best moment feels like all the rest.

```csharp
private void React(float strength)
{
    if (_effects[0])
        _nut.Flash();

    if (_effects[1])
        Clock.Freeze(TimeSpan.FromSeconds(0.12f * strength));

    if (_effects[2])
        _shards.Throw(_nut.Top, (int)(24 * strength));

    if (_effects[3])
        _shake = strength;

    if (_effects[4])
        _nut.Flatten();
}
```

When something feels wrong, or too much, you know where to look.

## 1. Turn it white

```csharp
public void Flash() => _flash = 0.05f;
```

```csharp
// In Draw of the nut
if (_flash > 0f)
{
    canvas.Fill(_shell, Color.White);
    return;
}
```

For 0.05 seconds, the nut is all white. It is the shortest way to say *you touched it*, and the eye catches it even in the middle of ten enemies.

> [!WARNING]
> Flash one thing, and not the whole screen. Some people have a seizure when a large part of it flashes more than
> [three times per second](https://www.w3.org/WAI/WCAG22/Understanding/three-flashes-or-below-threshold.html).

## 2. Stop the time

```csharp
Clock.Freeze(TimeSpan.FromSeconds(0.12f * strength));
```

The whole game [stops](time.md#stop-on-a-hit) for 0.06 seconds, and 0.12 for the last hit. Kosmos stays on the nut for a moment, as if it was hard to go through. The
nut stays white too, since its time has stopped.

If you add only one effect, take this one.

## 3. Make pieces fly

A piece has a place, a speed and a life. A [`record struct`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/record) says it in one
line.

```csharp
public readonly record struct Shard(Point Place, Vector2 Speed, float Life);
```

Throw them upward, each one in its own direction.

```csharp
public void Throw(Point from, int count)
{
    for (int i = 0; i < count; i++)
    {
        Angle direction = Angle.FromDegrees(Random.Shared.Next(-160, -20));
        float speed = Random.Shared.Next(250, 700);

        _shards.Add(new Shard(from, Vector2.FromAngle(direction, speed), 1f));
    }
}
```

Up is -90 degrees, so -160 to -20 is a wide fan above the nut. Then each step moves them, and adds 1400 to their speed down, so they rise, slow down and fall.

```csharp
_shards[i] = new Shard(
    shard.Place + (shard.Speed * seconds),
    shard.Speed + new Vector2(0f, 1400f * seconds),
    shard.Life - seconds);
```

They get smaller with their life, so they never disappear at once. Nobody looks at one piece. Twelve of them are enough, and 24 for the end.

## 4. Shake the picture

```csharp
private void Shake(float seconds)
{
    _shake = MathF.Max(0f, _shake - (2f * seconds));

    Vector2 jolt = new(Random.Shared.NextSingle() - 0.5f, Random.Shared.NextSingle() - 0.5f);
    _camera.Center = Bounds.Center + (jolt * 50f * _shake);
}
```

It is the [shake of the camera](camera.md#shake), with one thing that changes. It counts with `time.Real`.

```csharp
// In Update
Shake(time.Real.Delta);
```

`time.Delta` is 0 while the time is stopped, and the picture would stand still at the best moment. With the real time, the game stops and the picture shakes.

## 5. Flatten it

```csharp
public void Flatten() => _squash = 1f;
```

```csharp
public void Animate(float seconds)
{
    _flash -= seconds;
    _squash = MathF.Max(0f, _squash - (5f * seconds));

    Scale = new Vector2(1f + (0.5f * _squash), 1f - (0.5f * _squash));
}
```

The nut gets wider and lower, then takes its shape back in 0.2 seconds. What it gains on one side, it loses on the other, so it looks soft and not smaller. The
middle of its drawing is on the ground, at (0, 0), so it never leaves it.

Kosmos does the opposite. It gets longer as it falls, and the eye sees a faster duck.

```csharp
private void Stretch()
{
    float length = _effects[4] && _diving ? _speed / 5000f : 0f;
    _kosmos.Scale = new Vector2(1f - length, 1f + length);
}
```

## How much is enough

| It happens | Give it |
| :--- | :--- |
| All the time, such as a step | Nothing, or two pieces of dust |
| Often, such as a hit | A flash, a short stop and a few pieces |
| Once in a while, such as the end of an enemy | All five |
| Once in a game, such as the end of the boss | All five, twice as strong, and [slow motion](time.md#slow-motion) |

When everything shakes, nothing is strong anymore. Play for ten minutes, not for ten seconds, and take away what tires you. Some players feel sick when the
picture shakes, so [let them turn it off](everyone.md#let-them-stop-the-shaking).

With a gamepad, add one more line to `React`, and [the hands feel it too](gamepads.md#make-it-shake). [Brickfall](../../demo/Brickfall/readme.md) has all of this
in a finished game.

## The whole game

Press <kbd>Space</kbd> to dive, and <kbd>1</kbd> to <kbd>5</kbd> to turn an effect on or off. The dots at the top say which ones are on. It uses `kosmos.png`, which
comes with a new game.

<details>
<summary>The whole <code>Nut.cs</code></summary>

```csharp
public sealed class Nut : Transformable, IDrawable
{
    private static readonly Circle _shell = new(new Point(0f, -36f), 36f);

    private float _flash;
    private float _squash;

    public bool Broken => Hits >= 3;

    public int Hits { get; private set; }

    public Point Top => Position + new Vector2(0f, -72f);

    public void Animate(float seconds)
    {
        _flash -= seconds;
        _squash = MathF.Max(0f, _squash - (5f * seconds));

        Scale = new Vector2(1f + (0.5f * _squash), 1f - (0.5f * _squash));
    }

    public void Draw(Canvas canvas)
    {
        using (canvas.Push(Transform))
        {
            if (_flash > 0f)
            {
                canvas.Fill(_shell, Color.White);
                return;
            }

            canvas.Fill(_shell, Color.Peru);
            canvas.Fill(new Rect(-32f, -58f, 64f, 16f), Color.SaddleBrown);

            if (Hits > 0)
                canvas.DrawLine(new Point(-4f, -42f), new Point(8f, -24f), Color.SaddleBrown, 4f);

            if (Hits > 1)
                canvas.DrawLine(new Point(8f, -24f), new Point(-6f, -6f), Color.SaddleBrown, 4f);
        }
    }

    public void Flash() => _flash = 0.05f;

    public void Flatten() => _squash = 1f;

    public void Hit() => Hits++;
}
```

</details>

<details>
<summary>The whole <code>Shards.cs</code></summary>

```csharp
public readonly record struct Shard(Point Place, Vector2 Speed, float Life);

public sealed class Shards : IDrawable
{
    private readonly List<Shard> _shards = [];

    public void Draw(Canvas canvas)
    {
        foreach (Shard shard in _shards)
            canvas.Fill(new Circle(shard.Place, 10f * shard.Life), Color.BurlyWood);
    }

    public void Move(float seconds)
    {
        for (int i = _shards.Count - 1; i >= 0; i--)
        {
            Shard shard = _shards[i];

            if (shard.Life <= seconds)
            {
                _shards.RemoveAt(i);
                continue;
            }

            _shards[i] = new Shard(
                shard.Place + (shard.Speed * seconds),
                shard.Speed + new Vector2(0f, 1400f * seconds),
                shard.Life - seconds);
        }
    }

    public void Throw(Point from, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Angle direction = Angle.FromDegrees(Random.Shared.Next(-160, -20));
            float speed = Random.Shared.Next(250, 700);

            _shards.Add(new Shard(from, Vector2.FromAngle(direction, speed), 1f));
        }
    }
}
```

</details>

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private static readonly Point _sky = new(480f, 210f);
    private static readonly Point _ground = new(480f, 440f);

    private readonly bool[] _effects = [true, true, true, true, true];
    private readonly Shards _shards = new();

    private Camera2D _camera;
    private bool _diving;
    private Sprite _kosmos;
    private Nut _nut = new() { Position = _ground };
    private float _shake;
    private float _speed;
    private float _wait;

    protected override void Initialize()
    {
        Background = Color.MidnightBlue;

        _camera = new Camera2D(Bounds);
        _kosmos = new Sprite(Assets.Load(Assets.Kosmos), _sky) { Origin = new Point(48f, 88f) };
    }

    protected override void FixedUpdate(GameTime time)
    {
        if (Keyboard.WasPressed(Scancode.Space) && _kosmos.Position == _sky && !_nut.Broken)
        {
            _diving = true;
            _speed = 0f;
        }

        if (_diving)
            Dive(time.Delta);
        else
            _kosmos.Position = _kosmos.Position.MoveTowards(_sky, 700f * time.Delta);

        if (_nut.Broken)
            Wait(time.Delta);

        _shards.Move(time.Delta);
    }

    protected override void Update(GameTime time)
    {
        for (int i = 0; i < _effects.Length; i++)
        {
            if (Keyboard.WasPressed(Scancode.Digit1 + i))
                _effects[i] = !_effects[i];
        }

        _nut.Animate(time.Delta);
        Stretch();
        Shake(time.Real.Delta);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        using (canvas.Push(_camera))
        {
            canvas.Fill(new Rect(-50f, 440f, 1060f, 200f), Color.DarkSlateBlue);

            if (!_nut.Broken)
                canvas.Draw(_nut);

            canvas.Draw(_kosmos);
            canvas.Draw(_shards);
        }

        for (int i = 0; i < _effects.Length; i++)
            canvas.Fill(new Circle(new Point(30f + (i * 30f), 30f), 9f), _effects[i] ? Color.Gold : Color.DarkSlateBlue);
    }

    private void Dive(float seconds)
    {
        _speed += 4000f * seconds;
        _kosmos.Position += new Vector2(0f, _speed * seconds);

        if (_kosmos.Position.Y < _nut.Top.Y)
            return;

        _diving = false;
        _nut.Hit();

        React(_nut.Broken ? 1f : 0.5f);
    }

    private void React(float strength)
    {
        if (_effects[0])
            _nut.Flash();

        if (_effects[1])
            Clock.Freeze(TimeSpan.FromSeconds(0.12f * strength));

        if (_effects[2])
            _shards.Throw(_nut.Top, (int)(24 * strength));

        if (_effects[3])
            _shake = strength;

        if (_effects[4])
            _nut.Flatten();
    }

    private void Shake(float seconds)
    {
        _shake = MathF.Max(0f, _shake - (2f * seconds));

        Vector2 jolt = new(Random.Shared.NextSingle() - 0.5f, Random.Shared.NextSingle() - 0.5f);
        _camera.Center = Bounds.Center + (jolt * 50f * _shake);
    }

    private void Stretch()
    {
        float length = _effects[4] && _diving ? _speed / 5000f : 0f;
        _kosmos.Scale = new Vector2(1f - length, 1f + length);
    }

    private void Wait(float seconds)
    {
        _wait += seconds;

        if (_wait < 1f)
            return;

        _nut = new Nut { Position = _ground };
        _wait = 0f;
    }
}
```

</details>
