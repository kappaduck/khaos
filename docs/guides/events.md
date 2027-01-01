# React to events

A key goes down, the mouse clicks, the player looks at another window. Each of these is an *event*, and Khaos tells your game about it at
once. On this page, you make fireworks over a lake. A click sends a rocket, and the rocket sends an event of its own when it bursts.

![Rockets fly from the lake and burst in the sky. At each burst, the sky lights up and Kosmos jumps. Then the game pauses, and goes on](../images/guides/fireworks.webp)

## Listen to what happens

Khaos calls `OnEvent` once for each event. Say which ones you want, and the others pass by.

```csharp
protected override void OnEvent(Event e)
{
    switch (e)
    {
        case KeyPressed { Code: Scancode.Space }:
            _paused = !_paused;
            break;

        case MouseButtonPressed(MouseButton.Left, Point place):
            _rockets.Add(new Rocket(new Point(480f, 480f), place, Color.Gold));
            break;
    }
}
```

Read each `case` as a question. Is it a key that went down, and is it Space? Is it the left button of the mouse, and where? C# calls it
[pattern matching](https://learn.microsoft.com/dotnet/csharp/fundamentals/functional/pattern-matching).

An event carries what you need to know. A click comes with its place, so the rocket knows where to go. When you hold a key, `KeyPressed`
comes only once.

For a single event, `if` is enough.

```csharp
if (e is WindowResized resized)
    _size = resized.Size;
```

## Ask, or listen

There are two ways to know that a key is down. You can listen to its event, or ask `Keyboard` at any time.

| You want to | Use |
| :--- | :--- |
| Move while a key is held | `Keyboard.IsDown`, in `FixedUpdate` |
| Jump or shoot, once for each press | `Keyboard.WasPressed`, in `FixedUpdate` |
| Know what happens to the window or to a gamepad | `OnEvent` |
| React to something that your own game did | `OnEvent` |
| Catch any key, such as for "press a key to start" | `OnEvent`, with `case KeyPressed:` |

To move the player, ask. The question is where the code that moves is, so everything is in one place. [Keyboard and mouse](input.md) shows how.

## Pause when the player looks away

Someone talks to your player, who goes to another window. Three different events can say so, and `PlayerLookedAway` groups them.

```csharp
// First in OnEvent
if (e.PlayerLookedAway)
    _paused = true;
```

```csharp
// First in FixedUpdate
if (_paused)
    return;
```

Nothing moves anymore, and the picture stays. Write `true` and not `!_paused`, since two of these events often come together. The second one
would start the game again.

## Send your own event

When a rocket bursts, three things happen. Sparks fly, the sky lights up and Kosmos jumps. The rocket should not know about any of them.
It says what happened, and the game decides what to do.

```text
                               sparks fly
Rocket  ──►  RocketBurst  ──►  the sky lights up
                               Kosmos jumps
```

First, say what your event is, in a new file.

```csharp
public readonly record struct RocketBurst(Point Place, Color Color);

[CustomEvents(typeof(RocketBurst))]
public readonly partial struct ShowEvents;
```

`RocketBurst` is the event, with what it carries. `ShowEvents` is the list of all the events of your game. When you have another one, add its
`typeof` after a comma.

Then the rocket sends it.

```csharp
EventQueue.TryPush(new RocketBurst(target, color));
```

And the game receives it in `OnEvent`, beside the others.

```csharp
case CustomEvent { ShowEvents: RocketBurst burst }:
    _sparks.Add(new Sparks(burst.Place, burst.Color));
    _light = burst.Color;
    _hop = 1f;
    break;
```

It arrives at the start of the next frame, so the player never sees the wait. Tomorrow, you can add a sound or count the points here, and
never open `Rocket.cs`.

> [!WARNING]
> Do not send an event each time you receive the same one. Khaos gives you all the events before it draws, so a chain without an end
> freezes the game.

### Why these three words

An event is a `readonly record struct`, and each word helps you.

- **`struct`** makes it a small value, like a number. Sending it leaves nothing for .NET to clean up.
- **`record`** writes the rest for you, in one line, and shows its content in the logs, such as `LevelFinished { Level = 3 }`.
- **`readonly`** says that it never changes. What happened has happened.

It can carry numbers, texts and other small values, and not a list or a class. Your editor [tells you](../rules/khaos203.md) when something does not fit. The docs of
C# say more about [records](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/records).

## All the events

| The player | It carries |
| :--- | :--- |
| `KeyPressed`, `KeyReleased` | `Code`, the key |
| `MouseButtonPressed` | `Button`, `Position`, and `Clicks`, which is 2 for a double click |
| `MouseButtonReleased` | `Button` and `Position` |
| `MouseMoved` | `Position`, and `Delta`, how far it moved |
| `MouseWheelScrolled` | `Delta`, and `Position`, where the mouse is |
| `MouseEntered`, `MouseExited` | Nothing. The mouse comes over the window, or leaves it |
| `GamepadConnected`, `GamepadDisconnected` | `Seat`, the place of the player, from 0 to 3 |
| `GamepadButtonPressed`, `GamepadButtonReleased` | `Seat` and `Button` |
| `GamepadAxisMoved` | `Seat`, `Axis` and `Value`, for a stick or a trigger |

| The window | It carries |
| :--- | :--- |
| `WindowFocusGained`, `WindowFocusLost` | Nothing. The player comes to your window, or goes to another one |
| `WindowResized` | `Size`, the new size |
| `WindowMinimized`, `WindowRestored` | Nothing |
| `WindowShown`, `WindowHidden` | Nothing. In the browser, the player comes back to the tab or leaves it |
| `WindowDisplayChanged` | `Display`, the screen that it is on now |
| `WindowPixelDensityChanged` | `PixelDensity`, for a screen with smaller pixels |
| `DisplayAdded`, `DisplayRemoved` | `Display`, a screen that is plugged in or unplugged |
| `QuitRequested` | Nothing. The player wants to [close the game](game-loop.md#close-the-game) |

## The whole show

Click in the sky, and press <kbd>Space</kbd> to pause. It uses the image of [Kosmos](sprites.md#put-an-image-in-your-game).

<details>
<summary>The whole <code>ShowEvents.cs</code></summary>

```csharp
public readonly record struct RocketBurst(Point Place, Color Color);

[CustomEvents(typeof(RocketBurst))]
public readonly partial struct ShowEvents;
```

</details>

<details>
<summary>The whole <code>Rocket.cs</code></summary>

```csharp
public sealed class Rocket(Point start, Point target, Color color) : IDrawable
{
    private Point _place = start;

    public bool Done { get; private set; }

    public void Draw(Canvas canvas)
    {
        Vector2 tail = (_place - target).ClampLength(40f);

        canvas.DrawLine(_place, _place + tail, Color.Gray, 3f);
        canvas.Fill(new Circle(_place, 5f), color);
    }

    public void Fly(float seconds)
    {
        _place = _place.MoveTowards(target, 500f * seconds);

        if (_place != target)
            return;

        Done = true;
        EventQueue.TryPush(new RocketBurst(target, color));
    }
}
```

</details>

<details>
<summary>The whole <code>Sparks.cs</code></summary>

```csharp
public sealed class Sparks(Point center, Color color) : IDrawable
{
    private float _age;

    public bool Done => _age >= 1f;

    public void Draw(Canvas canvas)
    {
        float distance = 130f * MathF.Sqrt(_age);
        Color light = color.WithOpacity(1f - _age);

        for (int i = 0; i < 24; i++)
        {
            Angle direction = Angle.FromDegrees(i * 15f);
            float length = i % 2 == 0 ? distance : distance * 0.6f;

            Point spark = center + Vector2.FromAngle(direction, length) + new Vector2(0f, 60f * _age * _age);
            canvas.Fill(new Circle(spark, 5f), light);
        }
    }

    public void Fade(float seconds) => _age = MathF.Min(1f, _age + (seconds * 0.8f));
}
```

</details>

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private static readonly Color[] _colors = [Color.Gold, Color.HotPink, Color.Aquamarine, Color.Orange, Color.White];

    private readonly List<Rocket> _rockets = [];
    private readonly List<Sparks> _sparks = [];

    private float _hop;
    private Sprite _kosmos;
    private Color _light;
    private bool _paused;

    protected override void Initialize()
    {
        Background = Color.MidnightBlue;

        Texture sheet = Assets.Load(Assets.KosmosSwim);
        sheet.PixelArt = true;

        _kosmos = new Sprite(sheet, new Point(480f, 440f), new RectI(0, 0, 16, 16))
        {
            Origin = new Point(8f, 8f),
            Scale = new Vector2(5f, 5f)
        };
    }

    protected override void OnEvent(Event e)
    {
        if (e.PlayerLookedAway)
            _paused = true;

        switch (e)
        {
            case KeyPressed { Code: Scancode.Space }:
                _paused = !_paused;
                break;

            case MouseButtonPressed(MouseButton.Left, Point place) when !_paused:
                Color color = _colors[Random.Shared.Next(_colors.Length)];
                _rockets.Add(new Rocket(new Point(480f, 480f), place, color));
                break;

            case CustomEvent { ShowEvents: RocketBurst burst }:
                _sparks.Add(new Sparks(burst.Place, burst.Color));
                _light = burst.Color;
                _hop = 1f;
                break;
        }
    }

    protected override void FixedUpdate(GameTime time)
    {
        if (_paused)
            return;

        foreach (Rocket rocket in _rockets)
            rocket.Fly(time.Delta);

        foreach (Sparks sparks in _sparks)
            sparks.Fade(time.Delta);

        _rockets.RemoveAll(rocket => rocket.Done);
        _sparks.RemoveAll(sparks => sparks.Done);

        _hop = MathF.Max(0f, _hop - (2f * time.Delta));
        _kosmos.Position = new Point(480f, 440f - (50f * MathF.Sin(_hop * MathF.PI)));
        Background = Color.Lerp(Color.MidnightBlue, _light, _hop * 0.3f);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Rocket rocket in _rockets)
            canvas.Draw(rocket);

        foreach (Sparks sparks in _sparks)
            canvas.Draw(sparks);

        canvas.Fill(new Rect(0f, 460f, 960f, 80f), Color.DarkSlateBlue);
        canvas.Draw(_kosmos);

        if (_paused)
        {
            canvas.Fill(Bounds, Color.Black.WithOpacity(0.5f));
            canvas.Fill(new Rect(440f, 210f, 25f, 100f), Color.White);
            canvas.Fill(new Rect(495f, 210f, 25f, 100f), Color.White);
        }
    }
}
```

</details>

## Advanced

You can make a whole game without this part. Come back when you need it.

### Wait for something slow

A score that comes from the internet can take a second, and your game must not stop for it. Ask for it in a method that returns a `Task`, and
send the answer as an event. `TryPush` works from anywhere, even from another thread.

```csharp
private static readonly HttpClient _client = new();

protected override void Initialize() => _ = AskBestScoreAsync();

private static async Task AskBestScoreAsync()
{
    string answer = await _client.GetStringAsync("https://example.com/best-score");
    EventQueue.TryPush(new BestScoreReceived(int.Parse(answer)));
}
```

`OnEvent` always runs on the thread of the game, so you can change anything there. If the internet does not answer, the event never comes, and
the game goes on without it. The docs of C# explain
[`async` and `await`](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/).

### Send many at once

Up to 16 events of the same type can wait for the next frame. When there is no more room, `TryPush` gives `false`, and the event is not sent.
To make more room, say it once in `Initialize`.

```csharp
EventQueue.Register<RocketBurst>(64);
```
