# When your game grows

At the beginning, everything goes in `Game.cs`, and it is the right place. Then come the lives, the menu, the effects. One evening you look for a line, and
you scroll for a minute to find it.

![A box named Game.cs, full of mixed colors, becomes five small boxes, each with a single color](../images/guides/grow.svg)

On this page, you cut such a game into pieces. Kosmos catches berries and avoids stones, with a menu before and the score after.

![A large Kosmos waits above a play sign. A click starts the round, berries and stones fall, and the picture flashes red on a stone. At the end, the berries are lined up in a box](../images/guides/grow.webp)

There is no need to start that way. Write in `Game.cs` first, and take out a piece when it bothers you. Each step below works alone, so run your game after
each one.

## One thing, one class

Here are the fields of this game after a weekend.

```csharp
private readonly List<Color> _fallingColors = [];
private readonly List<bool> _fallingIsGood = [];
private readonly List<Point> _fallingPlaces = [];
private int _berries;
private float _flash;
private Sprite _kosmos;
private int _lives = 3;
private float _next;
private bool _over;
private bool _started;
```

Three names start with `_falling`. This is the sign that a class wants to come out. What falls has a place, a color and a kind, so make it one thing.

```csharp
public sealed class Falling(Point place, bool good) : IDrawable
{
    public bool Good => good;

    public Circle Shape { get; private set; } = new(place, 16f);

    public void Draw(Canvas canvas) => canvas.Fill(Shape, good ? Color.Tomato : Color.SlateGray);

    public void Fall(float seconds) => Shape = new Circle(Shape.Center + new Vector2(0f, 280f * seconds), 16f);
}
```

Three lists become one.

```csharp
private readonly List<Falling> _falling = [];
```

It pays at once. To remove a berry, you removed it from three lists, and the day you forgot one, the colors were wrong. That mistake cannot happen anymore.

## The rules together

To play again, the game put everything back by hand.

```csharp
_berries = 0;
_lives = 3;
_next = 0f;
_fallingColors.Clear();
// And so on, and one is always forgotten
```

All of it belongs to a *round*. Give the round its class, with its rules, and everything that it needs to know.

```csharp
public sealed class Round(Texture image) : IDrawable
{
    private readonly List<Falling> _falling = [];
    private readonly Sprite _kosmos = new(image, new Point(480f, 470f)) { Origin = new Point(48f, 48f) };

    private float _next;

    public int Berries { get; private set; }

    public int Lives { get; private set; } = 3;

    public bool Over => Lives <= 0;

    public void Draw(Canvas canvas)
    {
        foreach (Falling thing in _falling)
            canvas.Draw(thing);

        canvas.Draw(_kosmos);

        for (int i = 0; i < Lives; i++)
            canvas.Fill(new Circle(new Point(30f + (i * 32f), 30f), 10f), Color.Gold);
    }

    public void Step(float target, float seconds)
    {
        Swim(target, seconds);
        Drop(seconds);

        foreach (Falling thing in _falling)
            thing.Fall(seconds);

        Catch();
        _falling.RemoveAll(thing => thing.Shape.Center.Y > 560f);
    }

    private void Catch()
    {
        Circle mouth = new(_kosmos.Position, 40f);

        for (int i = _falling.Count - 1; i >= 0; i--)
        {
            Falling thing = _falling[i];

            if (!thing.Shape.Intersects(mouth))
                continue;

            _falling.RemoveAt(i);

            if (thing.Good)
                Berries++;
            else
                Lives--;

            EventQueue.TryPush(new Caught(thing.Shape.Center, thing.Good));
        }
    }

    private void Drop(float seconds)
    {
        _next -= seconds;

        if (_next > 0f)
            return;

        _falling.Add(new Falling(new Point(Random.Shared.Next(40, 920), -20f), Random.Shared.Next(3) > 0));
        _next += 0.45f;
    }

    private void Swim(float target, float seconds)
    {
        float step = Math.Clamp(target - _kosmos.Position.X, -600f * seconds, 600f * seconds);
        _kosmos.Position += new Vector2(step, 0f);
    }
}
```

To play again is now one line. A new round is new, so there is nothing to forget.

```csharp
_round = new Round(_image);
```

Look at what `Round` does not know. It has never heard of the menu, the window or the mouse. It receives a place to go to, `target`, so tomorrow a gamepad can
play too.

## One screen at a time

`_started` and `_over` are two switches for three screens. They allow a fourth one, which is over and never started, and nobody knows what it shows. Name the
screens, with an [`enum`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/enum).

```csharp
public enum Screen
{
    Menu,
    Round,
    Results
}
```

The game is on one screen, and only one.

```csharp
private Screen _screen = Screen.Menu;
```

```csharp
// In Draw
switch (_screen)
{
    case Screen.Menu:
        canvas.Draw(_menu);
        break;

    case Screen.Round:
        canvas.Draw(_round);
        break;

    case Screen.Results:
        canvas.Draw(_round);
        canvas.Draw(_results);
        break;
}
```

The results are drawn over the round that has just ended, so the player still sees it. `Menu` and `Results` are two small
[drawables](drawing.md#your-own-drawable), like the others.

## Let the pieces talk

A stone makes the picture flash and the time stop. If `Round` did it, it would need the clock, the flash, and tomorrow the sound. Let it only say what happened,
with [an event](events.md#send-your-own-event).

```csharp
public readonly record struct Caught(Point Place, bool Good);

[CustomEvents(typeof(Caught))]
public readonly partial struct PondEvents;
```

```csharp
// In Round
EventQueue.TryPush(new Caught(thing.Shape.Center, thing.Good));
```

The game hears it, and decides what the player feels.

```csharp
protected override void OnEvent(Event e)
{
    if (e is CustomEvent { PondEvents: Caught { Good: false } })
    {
        _flash.Start();
        Clock.Freeze(TimeSpan.FromSeconds(0.1));
    }
}
```

The next effect goes here, and you will not open `Round.cs` for it.

## What is left in Game.cs

It says which screen is there, and gives each piece its turn. You read it in a minute.

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private Flash _flash;
    private Texture _image;
    private Menu _menu;
    private Results _results;
    private Round _round;
    private Screen _screen = Screen.Menu;

    protected override void Initialize()
    {
        Background = new Color(18, 67, 61);

        _image = Assets.Load(Assets.Kosmos);
        _image.PixelArt = true;

        _flash = new Flash(Bounds);
        _menu = new Menu(_image);
        _results = new Results();
        _round = new Round(_image);
    }

    protected override void OnEvent(Event e)
    {
        if (e is CustomEvent { PondEvents: Caught { Good: false } })
        {
            _flash.Start();
            Clock.Freeze(TimeSpan.FromSeconds(0.1));
        }
    }

    protected override void FixedUpdate(GameTime time)
    {
        switch (_screen)
        {
            case Screen.Menu or Screen.Results:
                if (Mouse.WasPressed(MouseButton.Left))
                    StartRound();

                break;

            case Screen.Round:
                _round.Step(Mouse.Position.X, time.Delta);

                if (_round.Over)
                    ShowResults();

                break;
        }
    }

    protected override void Update(GameTime time)
    {
        _menu.Animate((float)time.Total);
        _flash.Fade(time.Real.Delta);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        switch (_screen)
        {
            case Screen.Menu:
                canvas.Draw(_menu);
                break;

            case Screen.Round:
                canvas.Draw(_round);
                break;

            case Screen.Results:
                canvas.Draw(_round);
                canvas.Draw(_results);
                break;
        }

        canvas.Draw(_flash);
    }

    private void ShowResults()
    {
        _results.Berries = _round.Berries;
        _screen = Screen.Results;
    }

    private void StartRound()
    {
        _round = new Round(_image);
        _screen = Screen.Round;
    }
}
```

Now that there are several files, put those that change together in the same folder. Khaos does not ask for any order.

```text
Pond/
├─ Effects/    Flash.cs
├─ Play/       Falling.cs, PondEvents.cs, Round.cs
├─ Screens/    Menu.cs, Results.cs, Screen.cs
└─ Game.cs
```

## When to cut, and when to stop

| You see | Do this |
| :--- | :--- |
| Names that start with the same word, such as `_bossPlace` and `_bossLives` | Make a class, `Boss` |
| A long list of values to put back before playing again | Put them in a class, and make a new one |
| Two or three `bool` that say where the game is | An `enum` |
| A rule that needs the sound, the clock or the camera | Send an event |
| The same ten lines in two places | One method |

Cut when it hurts, and not before. A class with one method that is called once only makes you open one more file. A name such as `GameManager` is another sign.
It says nothing of what is inside, so everything ends up there, and you have your large file again.

[Brickfall](../../demo/Brickfall/readme.md) is cut the same way, in a finished game.

[Keep the high score](high-score.md) goes on with this game, and remembers the best round of the player.

A small class is also one that the computer can check for you. [Test your game](testing.md) goes on from here, with a shield for Kosmos.

## The whole game

`Falling.cs`, `Round.cs`, `PondEvents.cs`, `Screen.cs` and `Game.cs` are above. Here are the three others.

<details>
<summary>The whole <code>Flash.cs</code></summary>

```csharp
public sealed class Flash(Rect area) : IDrawable
{
    private float _strength;

    public void Draw(Canvas canvas) => canvas.Fill(area, Color.Tomato.WithOpacity(_strength * 0.5f));

    public void Fade(float seconds) => _strength = MathF.Max(_strength - (seconds * 3f), 0f);

    public void Start() => _strength = 1f;
}
```

</details>

<details>
<summary>The whole <code>Menu.cs</code></summary>

```csharp
public sealed class Menu(Texture image) : IDrawable
{
    private readonly Sprite _kosmos = new(image) { Origin = new Point(48f, 48f), Scale = new Vector2(3f, 3f) };

    private readonly PolygonShape _play = new([new Point(0f, 0f), new Point(60f, 35f), new Point(0f, 70f)])
    {
        FillColor = Color.Gold,
        Position = new Point(455f, 410f)
    };

    public void Animate(float seconds) => _kosmos.Position = new Point(480f, 230f + (12f * MathF.Sin(seconds * 2f)));

    public void Draw(Canvas canvas)
    {
        canvas.Draw(_kosmos);
        canvas.Draw(_play);
    }
}
```

</details>

<details>
<summary>The whole <code>Results.cs</code></summary>

```csharp
public sealed class Results : IDrawable
{
    public int Berries { get; set; }

    public void Draw(Canvas canvas)
    {
        canvas.Fill(new Rect(150f, 100f, 660f, 340f), Color.Black.WithOpacity(0.6f));

        for (int i = 0; i < Berries; i++)
            canvas.Fill(new Circle(new Point(205f + (i % 12 * 50f), 150f + (i / 12 * 50f)), 16f), Color.Tomato);
    }
}
```

</details>
