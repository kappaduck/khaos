# When two things touch

On this page, Kosmos eats berries, bumps into logs and runs away from a frog. All of it comes from one question, asked again and again. Do
these two things touch?

![Kosmos slides along a log and eats berries. White lines show the shape of each thing, then a frog catches Kosmos, who turns pale](../images/guides/touching.webp)

## Give each thing a shape

An image is full of small details, and the game does not need them. Put a circle or a rectangle around each thing, and compare these
shapes.

```csharp
private readonly Rect[] _logs = [new(300f, 90f, 50f, 260f), new(540f, 330f, 260f, 50f)];

private Circle Body => new(_kosmos.Position, 30f);
```

The logs never move, so they stay in a field. `Body` is a
[property](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/properties) that makes its circle again each
time you read it, so it is always where Kosmos is.

`Intersects` says whether two shapes touch. It works with two circles, two rectangles, or one of each.

```csharp
if (log.Intersects(Body))
    // Kosmos is on the log
```

> [!TIP]
> Make the shape a little smaller than the picture. A player forgives a frog that misses by a feather, and never one that bites from too
> far.

## See the shapes

When something touches too early or too late, look at the shapes. Draw them over the game while you hold a key.

```csharp
// Last in Draw
if (Keyboard.IsDown(Scancode.Space))
{
    canvas.Draw(Body, Color.White, 3f);

    foreach (Rect log in _logs)
        canvas.Draw(log, Color.White, 3f);
}
```

![White lines around Kosmos, the frog, the berries and the logs](../images/guides/touching-shapes.webp)

The eyes of the frog are out of its circle. You can touch them, and nothing happens.

## Eat a berry

The berries are a list of circles. Each one that touches Kosmos leaves the list.

```csharp
for (int i = _berries.Count - 1; i >= 0; i--)
{
    if (_berries[i].Intersects(Body))
        _berries.RemoveAt(i);
}
```

The loop goes from the last berry to the first. When you remove one, those after it move down by one place, and you have already seen them.

Do it in `FixedUpdate`, after Kosmos moves.

## Stop at a log

Move Kosmos, then look. If it is on a log, put it back where it was.

```csharp
private void Swim(Vector2 move)
{
    Point before = _kosmos.Position;
    _kosmos.Position = (before + move).Clamp(Bounds.Grow(-30f));

    foreach (Rect log in _logs)
    {
        if (log.Intersects(Body))
            _kosmos.Position = before;
    }
}
```

Call it twice, once for each direction.

```csharp
Swim(new Vector2(move.X, 0f));
Swim(new Vector2(0f, move.Y));
```

When Kosmos swims to the right and down against a log, only the move to the right is refused. Kosmos slides along the log instead of
being stuck to it.

`Clamp` keeps Kosmos in the game. `Bounds.Grow(-30f)` is the whole game, 30 units smaller on each side, so that its body stays in too.

> [!NOTE]
> Your game moves 60 times per second. At 300 units per second, Kosmos moves by 5 units each time. Something at 6000 units per second
> moves by 100, and jumps over a log of 50 without touching it. Make the log thicker, or the thing slower.

## Chase the player

The frog waits until Kosmos is near, then follows it.

```csharp
if (Point.Distance(_frog.Position, _kosmos.Position) < 280f)
    _frog.Position = _frog.Position.MoveTowards(_kosmos.Position, 140f * time.Delta);
```

`MoveTowards` takes one step in the right direction, and stops on the target. The frog makes 140 units per second and Kosmos 300, so the
duck can escape. For an enemy that looks for the player and gives up, see [Enemies that think](enemies.md).

A few more questions have a short answer.

| You want | Write |
| :--- | :--- |
| How far it is | `Point.Distance(frog, kosmos)` |
| The way from the frog to Kosmos | `kosmos - frog`, which is a `Vector2` |
| Only its direction, with a length of 1 | `(kosmos - frog).NormalizeOrZero()` |
| The angle to look at Kosmos | `(kosmos - frog).Angle` |

A `Point` is a place, and a `Vector2` is a move. A place plus a move gives a new place.

## Bite once

Two things that touch still touch a moment later. Without care, the frog bites 60 times per second, and the three hearts are gone before you
see it.

After a bite, leave Kosmos alone for a moment.

```csharp
_safe -= time.Delta;

if (_safe <= 0f && _frog.Body.Intersects(Body))
{
    _hearts--;
    _safe = 1.5f;
}
```

`_safe` is the time that is left, in seconds. Show it to the player, with a duck that you can see through.

```csharp
_kosmos.Color = Color.White.WithOpacity(_safe > 0f ? 0.4f : 1f);
```

The `?` and the `:` [choose between two values](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/conditional-operator),
0.4 while Kosmos is safe and 1 after.

## Touch with the mouse

The mouse is a point, and `Contains` says whether a point is in a shape. Here is a button.

```csharp
private readonly Rect _button = new(400f, 240f, 160f, 60f);
```

```csharp
// In Update
if (Mouse.WasPressed(MouseButton.Left, out Point click) && _button.Contains(click))
    Start();
```

```csharp
// In Draw
canvas.Fill(_button, _button.Contains(Mouse.Position) ? Color.Gold : Color.Goldenrod);
```

When you look at your level through a camera, [ask the camera](camera.md#click-on-the-level) where the click is.

## Which one to use

| You want to know | Use |
| :--- | :--- |
| Whether two shapes touch | `Intersects` |
| Whether a point is in a shape | `Contains` |
| Whether something is near | `Point.Distance` |
| How to stay in a rectangle | `Clamp` |

Take a **circle** for what is alive, turns or rolls, and a **rectangle** for walls, floors and buttons. A `Rect` never turns, so a circle
is better for something that does.

Two shapes side by side, with nothing between them, do not touch yet. A box can stand on a floor without being in it.

## The whole game

Swim with the arrows, and hold <kbd>Space</kbd> to see the shapes. It uses the image of [Kosmos](sprites.md#put-an-image-in-your-game).

<details>
<summary>The whole <code>Frog.cs</code></summary>

```csharp
public sealed class Frog : Transformable, IDrawable
{
    public Circle Body => new(Position, 30f);

    public void Draw(Canvas canvas)
    {
        using (canvas.Push(Transform))
        {
            canvas.Fill(new Circle(new Point(0f, 0f), 30f), Color.YellowGreen);

            canvas.Fill(new Circle(new Point(-15f, -24f), 12f), Color.White);
            canvas.Fill(new Circle(new Point(15f, -24f), 12f), Color.White);
            canvas.Fill(new Circle(new Point(-15f, -24f), 5f), Color.Black);
            canvas.Fill(new Circle(new Point(15f, -24f), 5f), Color.Black);

            canvas.DrawLine(new Point(-14f, 8f), new Point(14f, 8f), Color.DarkGreen, 4f);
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
    private static readonly Point[] _bushes =
    [
        new(180f, 120f), new(440f, 110f), new(440f, 250f), new(660f, 250f),
        new(120f, 450f), new(420f, 440f), new(640f, 440f), new(860f, 440f)
    ];

    private readonly List<Circle> _berries = [];
    private readonly Frog _frog = new();
    private readonly Rect[] _logs = [new(300f, 90f, 50f, 260f), new(540f, 330f, 260f, 50f)];

    private int _hearts;
    private Sprite _kosmos;
    private float _safe;

    private Circle Body => new(_kosmos.Position, 30f);

    protected override void Initialize()
    {
        Background = Color.SteelBlue;

        Texture sheet = Assets.Load(Assets.KosmosSwim);
        sheet.PixelArt = true;

        _kosmos = new Sprite(sheet, Bounds.Center, new RectI(0, 0, 16, 16))
        {
            Origin = new Point(8f, 8f),
            Scale = new Vector2(5f, 5f)
        };

        Start();
    }

    protected override void FixedUpdate(GameTime time)
    {
        Vector2 direction = Vector2.Zero;

        if (Keyboard.IsDown(Scancode.Left))
            direction += Vector2.Left;

        if (Keyboard.IsDown(Scancode.Right))
            direction += Vector2.Right;

        if (Keyboard.IsDown(Scancode.Up))
            direction += Vector2.Up;

        if (Keyboard.IsDown(Scancode.Down))
            direction += Vector2.Down;

        Vector2 move = direction.NormalizeOrZero() * 300f * time.Delta;

        Swim(new Vector2(move.X, 0f));
        Swim(new Vector2(0f, move.Y));

        if (direction.X != 0f)
            _kosmos.Scale = new Vector2(direction.X * 5f, 5f);

        Eat();
        Chase(time.Delta);
    }

    protected override void Update(GameTime time)
    {
        int picture = (int)(time.Total * 6.0) % 4;
        _kosmos.Region = new RectI(picture * 16, 0, 16, 16);
        _kosmos.Color = Color.White.WithOpacity(_safe > 0f ? 0.4f : 1f);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Circle berry in _berries)
            canvas.Fill(berry, Color.Crimson);

        foreach (Rect log in _logs)
            canvas.Fill(log, Color.SaddleBrown);

        canvas.Draw(_kosmos);
        canvas.Draw(_frog);

        for (int i = 0; i < _hearts; i++)
            canvas.Fill(new Circle(new Point(30f + (i * 34f), 30f), 12f), Color.HotPink);

        if (Keyboard.IsDown(Scancode.Space))
            DrawShapes(canvas);
    }

    private void Start()
    {
        _hearts = 3;
        _safe = 0f;
        _kosmos.Position = new Point(140f, 300f);
        _frog.Position = new Point(840f, 120f);

        Grow();
    }

    private void Grow()
    {
        _berries.Clear();

        foreach (Point bush in _bushes)
            _berries.Add(new Circle(bush, 12f));
    }

    private void Swim(Vector2 move)
    {
        Point before = _kosmos.Position;
        _kosmos.Position = (before + move).Clamp(Bounds.Grow(-30f));

        foreach (Rect log in _logs)
        {
            if (log.Intersects(Body))
                _kosmos.Position = before;
        }
    }

    private void Eat()
    {
        for (int i = _berries.Count - 1; i >= 0; i--)
        {
            if (_berries[i].Intersects(Body))
                _berries.RemoveAt(i);
        }

        if (_berries.Count == 0)
            Grow();
    }

    private void Chase(float seconds)
    {
        if (Point.Distance(_frog.Position, _kosmos.Position) < 280f)
            _frog.Position = _frog.Position.MoveTowards(_kosmos.Position, 140f * seconds);

        _safe -= seconds;

        if (_safe > 0f || !_frog.Body.Intersects(Body))
            return;

        _hearts--;
        _safe = 1.5f;

        if (_hearts == 0)
            Start();
    }

    private void DrawShapes(Canvas canvas)
    {
        canvas.Draw(Body, Color.White, 3f);
        canvas.Draw(_frog.Body, Color.White, 3f);

        foreach (Circle berry in _berries)
            canvas.Draw(berry, Color.White, 3f);

        foreach (Rect log in _logs)
            canvas.Draw(log, Color.White, 3f);
    }
}
```

</details>
