# Play with time

Kosmos shoots bubbles at falling fruit. Hold <kbd>Shift</kbd>, and everything slows down. When a bubble hits, the game stops for an instant. Press
<kbd>P</kbd>, and it waits for you.

![Fruit falls on a pond, and Kosmos shoots bubbles at it. The picture turns purple and everything slows down, then two white bars say that the game is paused](../images/guides/time.webp)

Time belongs to your game. On this page, you count it, slow it down and stop it.

## Wait between two shots

Without a limit, Kosmos shoots 60 bubbles per second. Give it a time to reload, and count it down.

```csharp
private void Shoot(float seconds)
{
    _reload -= seconds;

    if (_reload > 0f || !Keyboard.IsDown(Scancode.Space))
        return;

    _bubbles.Add(new Bubble(_kosmos.Position - new Vector2(0f, 40f)));
    _reload = 0.25f;
}
```

Call it in `FixedUpdate` with `time.Delta`, which is how many seconds have passed since the last step. After a shot, `_reload` takes a quarter of a second to
go back to 0. The same few lines make a sword rest, a shield last or a door close.

## Do it again and again

A fruit falls every half second. It is the same idea, with one more trick.

```csharp
_nextFruit -= seconds;

if (_nextFruit > 0f)
    return;

// Add a fruit
_nextFruit += 0.5f;
```

Look at the `+=`. The count is never exactly 0 when the fruit falls, it is a little under. `+=` keeps that little rest for the next one, so the rhythm is
still right after an hour.

## Count down a round

```csharp
// In FixedUpdate
_left -= time.Delta;

if (_left <= 0f)
    EndRound();
```

```csharp
// In Update
Window.SetTitle($"{MathF.Ceiling(_left):0} seconds left");
```

> [!IMPORTANT]
> Count with `time`, and never with `DateTime.Now`, `Task.Delay` or a `Timer` of .NET. They follow the clock on the wall, which goes on during a pause.

## Slow motion

`Clock` is the time of your whole game. One line changes its speed.

```csharp
Clock.Speed = 0.25f;     // four times slower
Clock.Speed = 1f;        // normal
Clock.Speed = 2f;        // twice as fast
```

There is nothing to change in the rest of the code. Think of [the metronome](game-loop.md#move-at-the-same-speed-everywhere). It beats slower, and each step
stays the same. So the bubbles, the fruit and the time to reload all slow down together.

## Stop on a hit

```csharp
fruit.Pop();
Clock.Freeze(TimeSpan.FromSeconds(0.08));
```

The game stops for 0.08 seconds, then goes on by itself. Nobody sees that it stopped, and everybody feels that it hit hard. Try 0.05 for a small hit and
0.15 for a huge one. [Make a hit feel good](hit.md) adds four other effects to it.

## Pause

A pause is a clock at 0.

```csharp
protected override void Update(GameTime time)
{
    if (Keyboard.WasPressed(Scancode.P))
        _paused = !_paused;

    if (_paused)
        Clock.Speed = 0f;
    else if (Keyboard.IsDown(Scancode.LeftShift))
        Clock.Speed = 0.25f;
    else
        Clock.Speed = 1f;
}
```

This is in `Update`, and it matters. At 0, the metronome does not beat anymore, so `FixedUpdate` is not called. It could never end the pause.

| | `FixedUpdate` | `Update` and `Draw` |
| :--- | :--- | :--- |
| Normal | 60 times per second | Once per picture |
| `Clock.Speed = 0.5f` | 30 times per second | Once per picture |
| Paused or frozen | Never | Once per picture |

What the player taps during the pause is forgotten, so nothing jumps when the game goes on.

## What never stops

During a pause, the two white bars still blink. They use `Real`, the time that `Clock` does not touch.

```csharp
float seconds = (float)frame.Time.Real.Total;
Color color = Color.White.WithOpacity(0.7f + (0.3f * MathF.Sin(seconds * 4f)));
```

`time.Real` is there in `Update` too. Use it for the menus, and for all that is in front of the game rather than in it.

## The whole game

<details>
<summary>The whole <code>Bubble.cs</code></summary>

```csharp
public sealed class Bubble(Point position) : IDrawable
{
    public Circle Shape { get; private set; } = new(position, 12f);

    public void Draw(Canvas canvas) => canvas.Draw(Shape, Color.LightCyan, 3f);

    public void Rise(float seconds) => Shape = new Circle(Shape.Center - new Vector2(0f, 520f * seconds), 12f);
}
```

</details>

<details>
<summary>The whole <code>Fruit.cs</code></summary>

```csharp
public sealed class Fruit(Point position, Color color) : IDrawable
{
    private float _popped;

    public bool Gone => _popped > 0.4f || Shape.Center.Y > 580f;

    public bool Popped => _popped > 0f;

    public Circle Shape { get; private set; } = new(position, 24f);

    public void Draw(Canvas canvas)
    {
        if (Popped)
            canvas.Draw(new Circle(Shape.Center, 24f + (_popped * 200f)), color.WithOpacity(1f - (_popped / 0.4f)), 6f);
        else
            canvas.Fill(Shape, color);
    }

    public void Fall(float seconds)
    {
        if (Popped)
            _popped += seconds;
        else
            Shape = new Circle(Shape.Center + new Vector2(0f, 170f * seconds), 24f);
    }

    public void Pop() => _popped = 0.001f;
}
```

</details>

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private static readonly Color[] _colors = [Color.Tomato, Color.Gold, Color.YellowGreen, Color.Orchid];

    private readonly List<Bubble> _bubbles = [];
    private readonly List<Fruit> _fruits = [];

    private Sprite _kosmos;
    private float _nextFruit;
    private bool _paused;
    private float _reload;

    protected override void Initialize()
    {
        Background = Color.MidnightBlue;

        Texture image = Assets.Load(Assets.Kosmos);
        image.PixelArt = true;

        _kosmos = new Sprite(image, new Point(480f, 480f)) { Origin = new Point(48f, 48f) };
    }

    protected override void FixedUpdate(GameTime time)
    {
        MoveKosmos(time.Delta);
        Shoot(time.Delta);
        DropFruits(time.Delta);

        foreach (Bubble bubble in _bubbles)
            bubble.Rise(time.Delta);

        foreach (Fruit fruit in _fruits)
            fruit.Fall(time.Delta);

        PopFruits();

        _bubbles.RemoveAll(bubble => bubble.Shape.Center.Y < -20f);
        _fruits.RemoveAll(fruit => fruit.Gone);
    }

    protected override void Update(GameTime time)
    {
        if (Keyboard.WasPressed(Scancode.P))
            _paused = !_paused;

        if (_paused)
            Clock.Speed = 0f;
        else if (Keyboard.IsDown(Scancode.LeftShift))
            Clock.Speed = 0.25f;
        else
            Clock.Speed = 1f;
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        if (Clock.Speed < 1f)
            canvas.Fill(Bounds, Color.Indigo);

        foreach (Bubble bubble in _bubbles)
            canvas.Draw(bubble);

        foreach (Fruit fruit in _fruits)
            canvas.Draw(fruit);

        canvas.Draw(_kosmos);

        if (_paused)
            DrawPause(canvas, (float)frame.Time.Real.Total);
    }

    private static void DrawPause(Canvas canvas, float seconds)
    {
        Color color = Color.White.WithOpacity(0.7f + (0.3f * MathF.Sin(seconds * 4f)));

        canvas.Fill(new Rect(430f, 210f, 35f, 120f), color);
        canvas.Fill(new Rect(495f, 210f, 35f, 120f), color);
    }

    private void DropFruits(float seconds)
    {
        _nextFruit -= seconds;

        if (_nextFruit > 0f)
            return;

        Point place = new(Random.Shared.Next(60, 900), -30f);
        _fruits.Add(new Fruit(place, _colors[Random.Shared.Next(_colors.Length)]));
        _nextFruit += 0.5f;
    }

    private void MoveKosmos(float seconds)
    {
        if (Keyboard.IsDown(Scancode.Left))
            _kosmos.Position -= new Vector2(360f, 0f) * seconds;

        if (Keyboard.IsDown(Scancode.Right))
            _kosmos.Position += new Vector2(360f, 0f) * seconds;
    }

    private void PopFruits()
    {
        foreach (Fruit fruit in _fruits)
        {
            if (fruit.Popped || _bubbles.RemoveAll(bubble => bubble.Shape.Intersects(fruit.Shape)) == 0)
                continue;

            fruit.Pop();
            Clock.Freeze(TimeSpan.FromSeconds(0.08));
        }
    }

    private void Shoot(float seconds)
    {
        _reload -= seconds;

        if (_reload > 0f || !Keyboard.IsDown(Scancode.Space))
            return;

        _bubbles.Add(new Bubble(_kosmos.Position - new Vector2(0f, 40f)));
        _reload = 0.25f;
    }
}
```

</details>

## Advanced

You can make a whole game without this part. Come back when you need it.

### Slow down little by little

A speed that changes at once feels hard. Bring it closer in each picture, with the real time, or it would slow down its own change.

```csharp
float wanted = Keyboard.IsDown(Scancode.LeftShift) ? 0.25f : 1f;
Clock.Speed = float.Lerp(Clock.Speed, wanted, MathF.Min(time.Real.Delta * 8f, 1f));
```

### Slow down one thing

`Clock` is for everything. For a single fruit that is caught in honey, give it less time than the others.

```csharp
fruit.Fall(time.Delta * 0.3f);
```

To keep Kosmos fast while the world is slow, do the opposite, and divide by `Clock.Speed`. It works as long as the speed is not 0, and `FixedUpdate` does not
run at 0.
