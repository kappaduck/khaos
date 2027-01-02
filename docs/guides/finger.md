# Play with a finger

Your game is on a web page, and your friend opens it on a phone. There is no keyboard and no mouse, only a thumb. On this page, you make a game for that thumb.
Kosmos goes down a river, swims around the logs and jumps over the widest ones.

![A river seen from above, with a finger at the bottom. When it slides, Kosmos goes to the same side and passes beside a log. When it taps, Kosmos jumps over a log as wide as the river](../images/guides/finger.webp)

## A finger is a click

For Khaos, a finger on the screen is the left button of the mouse. So you already know how to read it, and your game works with a mouse too.

| The player | You write |
| :--- | :--- |
| Puts a finger on the screen | `Mouse.WasPressed(MouseButton.Left, out Point finger)` |
| Keeps it there, or slides it | `Mouse.IsDown(MouseButton.Left)`, with `Mouse.Position` |
| Takes it away | `Mouse.WasReleased(MouseButton.Left)` |

Two things are not like a mouse.

- **Only the first finger counts.** When a second one touches the screen, the game does not see it. So never ask for a thumb that steers and another one that jumps.
- **A finger leaves its place behind.** After a touch, `Mouse.Position` stays where the finger was, and `Mouse.InWindow` stays `true`. A button that lights up under
  the mouse then stays lit, so light it only while `IsDown`.

## One finger, two moves

Here, one thumb has to steer and to jump. Ask how long it stays. When it holds and slides, Kosmos follows. When it taps, Kosmos jumps.

```csharp
// In FixedUpdate
if (Mouse.WasPressed(MouseButton.Left))
    _held = 0f;

if (Mouse.IsDown(MouseButton.Left))
    _held += time.Delta;
```

```csharp
if (Mouse.IsDown(MouseButton.Left) && _held > 0.15f)
{
    Point place = new(Math.Clamp(Mouse.Position.X, 75f, 465f), _kosmos.Position.Y);
    _kosmos.Position = _kosmos.Position.MoveTowards(place, 500f * time.Delta);
}

if (Mouse.WasReleased(MouseButton.Left) && _held <= 0.15f && !InTheAir)
    _jump = 0.7f;
```

Under 0.15 second, it is a tap. Above, it is a hold. Try 0.1 and 0.25 on a real phone, and keep what your thumb likes.

## Do not hide the game

A thumb covers a good part of a phone. If Kosmos was under it, the player would not see the next log.

Only `Mouse.Position.X` moves Kosmos. So the thumb stays at the bottom of the screen, slides left and right, and the whole river is free above it. In a game where
things go everywhere, put them a little above the finger instead.

```csharp
Point place = Mouse.Position + new Vector2(0f, -90f);
```

## Make large buttons

A mouse hits a button of 20 units. A thumb misses it. The [rule for the web](https://www.w3.org/WAI/WCAG22/Understanding/target-size-enhanced.html) asks for at
least 44 pixels on each side, and here is what it makes in your game, on a phone of 390 by 844.

| Your game | How it is held | 44 pixels are |
| :--- | :--- | :--- |
| 540 by 960 | Upright | 61 units |
| 960 by 540 | On its side | 61 units |
| 960 by 540 | Upright, so the game is small | 108 units |

The pause button is 80 units wide. Around it, 20 more units count too, and nobody sees them. The player thinks that they aim well.

```csharp
private static readonly Rect _pauseButton = new(440f, 20f, 80f, 80f);
private static readonly Rect _pauseArea = _pauseButton.Grow(20f);
```

```csharp
// In Update, since FixedUpdate stops during a pause
if (Mouse.WasPressed(MouseButton.Left, out Point finger) && _pauseArea.Contains(finger))
{
    _paused = !_paused;
    Clock.Speed = _paused ? 0f : 1f;
}
```

A finger on this button must not make Kosmos jump. In the whole game, `_onRiver` remembers where the finger started.

## Choose a tall game

People hold a phone upright, with one hand. A tall game fills the screen.

```csharp
public sealed class Game() : Game2D(540, 960)
```

On a computer, the same game has [a bar on each side](scaling.md#when-the-shape-is-different). If yours has to be wide, ask the player to turn the phone, in
[the words above the Play button](page-style.md#change-the-words).

## Try it

You do not need a phone to start. Run `Pond.Web`, press <kbd>F12</kbd> in Edge or Chrome, and turn on the
[device mode](https://developer.chrome.com/docs/devtools/device-mode), the button with a phone and a tablet. The mouse becomes a finger, and the page has the size of a
phone.

Then put a draft on [itch.io](browser.md#put-it-on-itchio) and open it on a real one. Only a real thumb tells you that a button is too high, or that a tap is too
long.

## When your game needs a keyboard

Look at each key, and ask what one finger could do in its place.

| With a keyboard | With a finger |
| :--- | :--- |
| Arrows to move | Slide, and it follows |
| <kbd>Space</kbd> to jump or to fire | Tap anywhere |
| Move and fire at once | Move with the finger, and fire by itself |
| <kbd>Escape</kbd> for a pause | A button in a corner |
| Many keys | Fewer things to do, or say on the page that it needs a keyboard |

The player on a computer can keep the keyboard. Read both, and each one takes what they have.

## The whole game

Hold and slide to swim, and tap to jump. It uses [the swimming Kosmos](sprites.md#put-an-image-in-your-game).

<details>
<summary>The whole <code>River.cs</code></summary>

```csharp
public sealed class River : IDrawable
{
    private readonly List<Circle> _berries = [];
    private readonly List<Rect> _logs = [];

    private float _next = 1f;
    private bool _wide;

    public void Draw(Canvas canvas)
    {
        canvas.Fill(new Rect(40f, 0f, 460f, 960f), Color.SteelBlue);

        foreach (Circle berry in _berries)
            canvas.Fill(berry, Color.Crimson);

        foreach (Rect log in _logs)
            canvas.Fill(log, Color.SaddleBrown);
    }

    public bool Eat(Circle mouth) => _berries.RemoveAll(berry => berry.Intersects(mouth)) > 0;

    public void Flow(float seconds)
    {
        Vector2 move = new(0f, 300f * seconds);

        for (int i = 0; i < _berries.Count; i++)
            _berries[i] = new Circle(_berries[i].Center + move, 14f);

        for (int i = 0; i < _logs.Count; i++)
            _logs[i] = new Rect(_logs[i].Position + move, _logs[i].Size);

        _berries.RemoveAll(static berry => berry.Center.Y > 1000f);
        _logs.RemoveAll(static log => log.Top > 1000f);

        _next -= seconds;

        if (_next <= 0f)
            Bring();
    }

    public bool Hits(Circle body)
    {
        foreach (Rect log in _logs)
        {
            if (log.Intersects(body))
                return true;
        }

        return false;
    }

    private void Bring()
    {
        // A log of half the river, to swim around, then a whole one, to jump over
        float left = _wide || Random.Shared.Next(2) == 0 ? 40f : 270f;

        _logs.Add(new Rect(left, -40f, _wide ? 460f : 230f, 36f));
        _berries.Add(new Circle(new Point(Random.Shared.Next(80, 460), -220f), 14f));

        _wide = !_wide;
        _next = 1.3f;
    }
}
```

</details>

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(540, 960)
{
    private static readonly Rect _pauseButton = new(440f, 20f, 80f, 80f);
    private static readonly Rect _pauseArea = _pauseButton.Grow(20f);

    private int _berries;
    private float _held;
    private float _jump;
    private Sprite _kosmos;
    private bool _onRiver;
    private bool _paused;
    private River _river = new();

    private Circle Body => new(_kosmos.Position, 26f);

    private bool InTheAir => _jump > 0f;

    protected override void Initialize()
    {
        Background = Color.DarkOliveGreen;

        Texture sheet = Assets.Load(Assets.KosmosSwim);
        sheet.PixelArt = true;

        _kosmos = new Sprite(sheet, new Point(270f, 680f), new RectI(0, 0, 16, 16)) { Origin = new Point(8f, 8f) };
    }

    protected override void FixedUpdate(GameTime time)
    {
        Steer(time.Delta);

        _jump -= time.Delta;
        _river.Flow(time.Delta);

        if (_river.Eat(Body))
            _berries++;

        if (!InTheAir && _river.Hits(Body))
            StartOver();
    }

    protected override void Update(GameTime time)
    {
        if (Mouse.WasPressed(MouseButton.Left, out Point finger) && _pauseArea.Contains(finger))
        {
            _paused = !_paused;
            Clock.Speed = _paused ? 0f : 1f;
        }

        float height = InTheAir ? MathF.Sin(_jump / 0.7f * MathF.PI) : 0f;
        _kosmos.Scale = new Vector2(4f + (2f * height), 4f + (2f * height));
        _kosmos.Region = new RectI((int)(time.Total * 6.0) % 4 * 16, 0, 16, 16);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        canvas.Draw(_river);

        if (InTheAir)
            canvas.Fill(new Circle(_kosmos.Position + new Vector2(0f, 40f), 20f), Color.Black.WithOpacity(0.3f));

        canvas.Draw(_kosmos);

        for (int i = 0; i < _berries; i++)
            canvas.Fill(new Circle(new Point(20f, 940f - (i * 30f)), 10f), Color.Crimson);

        DrawPause(canvas);
    }

    private void DrawPause(Canvas canvas)
    {
        canvas.Fill(_pauseButton, Color.Black.WithOpacity(0.4f));

        if (_paused)
        {
            canvas.DrawTriangles(
                new Vertex(new Point(466f, 38f), Color.White),
                new Vertex(new Point(466f, 82f), Color.White),
                new Vertex(new Point(502f, 60f), Color.White));
        }
        else
        {
            canvas.Fill(new Rect(464f, 40f, 11f, 40f), Color.White);
            canvas.Fill(new Rect(485f, 40f, 11f, 40f), Color.White);
        }
    }

    private void StartOver()
    {
        _berries = 0;
        _river = new River();
        Clock.Freeze(TimeSpan.FromSeconds(0.3));
    }

    private void Steer(float seconds)
    {
        if (Mouse.WasPressed(MouseButton.Left, out Point finger))
        {
            _held = 0f;
            _onRiver = !_pauseArea.Contains(finger);
        }

        if (!_onRiver)
            return;

        if (Mouse.IsDown(MouseButton.Left))
            _held += seconds;

        if (Mouse.IsDown(MouseButton.Left) && _held > 0.15f)
        {
            Point place = new(Math.Clamp(Mouse.Position.X, 75f, 465f), _kosmos.Position.Y);
            _kosmos.Position = _kosmos.Position.MoveTowards(place, 500f * seconds);
        }

        if (Mouse.WasReleased(MouseButton.Left) && _held <= 0.15f && !InTheAir)
            _jump = 0.7f;
    }
}
```

</details>
