# Move several parts as one

A tank is a body, two tracks and a turret. When the tank moves, they all move, and the turret turns on its own. On this page you
build one that you drive. First, a boat and the sky show you the tool behind it, `canvas.Push`.

![A tank seen from above drives in a circle, while its turret follows the mouse and fires](../images/guides/tank.webp)

If you have never drawn a shape, [start with the lighthouse](drawing.md).

## One drawing, in several places

Here is a boat. It is three rectangles, drawn around the point (0, 0), which is the middle of its deck.

```csharp
private static void DrawBoat(Canvas canvas)
{
    canvas.Fill(new Rect(-60f, 0f, 120f, 26f), Color.SaddleBrown);     // the hull
    canvas.Fill(new Rect(-4f, -90f, 8f, 90f), Color.BurlyWood);        // the mast
    canvas.Fill(new Rect(4f, -84f, 48f, 52f), Color.White);            // the sail
}
```

Call it in `Draw`, and you see half of a hull in the corner of the screen. There, (0, 0) is the top left corner, so the rest of the boat is outside.

```csharp
protected override void Draw(Canvas canvas, Frame frame) => DrawBoat(canvas);
```

You could add the place of the boat to every number of `DrawBoat`. But then, how do you turn it? A `Rect` never leans. So leave the boat alone, and
move the (0, 0) instead. This is what `canvas.Push` does.

```csharp
protected override void Draw(Canvas canvas, Frame frame)
{
    using (canvas.Push(Transform.CreateTranslation(new Vector2(300f, 300f))))
        DrawBoat(canvas);
}
```

Now (0, 0) is at 300 to the right and 300 down, and the boat is there. `DrawBoat` has not changed, and it knows nothing about it.

Push again for another boat. A `Transform` can also turn what you draw, or change its size.

```csharp
protected override void Draw(Canvas canvas, Frame frame)
{
    using (canvas.Push(Transform.Create(new Point(200f, 300f), Angle.Zero, Vector2.One)))
        DrawBoat(canvas);

    using (canvas.Push(Transform.Create(new Point(480f, 300f), Angle.FromDegrees(20f), Vector2.One)))
        DrawBoat(canvas);

    using (canvas.Push(Transform.Create(new Point(760f, 300f), Angle.Zero, new Vector2(2f, 2f))))
        DrawBoat(canvas);
}
```

![On the left, without a push, half of a hull is in the corner. On the right, with three pushes, one boat is straight, one leans and one is twice as large](../images/guides/boats.webp)

## How to think of a push

The canvas is someone who draws what you say. They keep a finger on the (0, 0), and measure everything from there.

- `canvas.Push` says **"from now on, this is where (0, 0) is"**, and how much to turn and to grow.
- The closing brace says **"go back to where you were"**.

It is a state of the canvas. It does not touch what you have already drawn, and it changes nothing in your boat. It only counts for what you draw *between
the braces*. Draw the same dot three times to see it.

```csharp
Circle dot = new(Point.Zero, 10f);

canvas.Fill(dot, Color.Red);             // in the corner of the screen

using (canvas.Push(Transform.CreateTranslation(new Vector2(300f, 300f))))
{
    canvas.Fill(dot, Color.Red);         // at (300, 300)
}

canvas.Fill(dot, Color.Red);             // in the corner again
```

The [`using`](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/using) is what goes back, even if an error happens in between. Never
leave it out.

| Method | What the push does |
| :--- | :--- |
| `Transform.CreateTranslation` | Moves |
| `Transform.CreateRotation` | Turns, around (0, 0) or around a point that you give |
| `Transform.CreateScale` | Makes larger or smaller |
| `Transform.Create` | All three at once |

## A push inside another

The three boats came one after the other, so each one started from the screen. When you push *inside* a push, the second one starts from the first.

![The Earth turns around the Sun, and the Moon turns around the Earth and follows it](../images/guides/sky.webp)

```csharp
protected override void Draw(Canvas canvas, Frame frame)
{
    float seconds = (float)frame.Time.Total;

    Vector2 toEarth = Vector2.FromAngle(Angle.FromDegrees(seconds * 60f), 180f);
    Vector2 toMoon = Vector2.FromAngle(Angle.FromDegrees(seconds * 240f), 55f);

    using (canvas.Push(Transform.CreateTranslation(new Vector2(480f, 270f))))
    {
        // (0, 0) is the Sun
        canvas.Fill(new Circle(Point.Zero, 60f), Color.Gold);

        using (canvas.Push(Transform.CreateTranslation(toEarth)))
        {
            // (0, 0) is the Earth
            canvas.Fill(new Circle(Point.Zero, 24f), Color.DeepSkyBlue);

            using (canvas.Push(Transform.CreateTranslation(toMoon)))
            {
                // (0, 0) is the Moon
                canvas.Fill(new Circle(Point.Zero, 9f), Color.LightGray);
            }
        }
    }
}
```

`toMoon` only says how the Moon goes around the Earth. Nobody computes its place around the Sun, which would be a strange curve. The
Earth carries the Moon, because the push of the Moon is between the braces of the Earth.

| You push | The second one starts from |
| :--- | :--- |
| One after the other | The screen, as the first one did |
| One inside the other | The first one, which carries it |

`Vector2.FromAngle` [gives a direction and a length](maths.md#go-around-something).

## A class that pushes for itself

A boat that sails has a place that changes, so it becomes a class. This is where the tank starts. Draw it as the boat, around (0, 0), with its front to the
right.

![The tank, 120 units long and 90 wide, with (0, 0) in its middle](../images/guides/tank-sheet.svg)

These numbers never change. Wherever the tank goes, its front is at 60 and its middle at 0.

Derive your class from `Transformable`. It gives the tank four properties, and puts them together in one `Transform`, ready to push.

| Property | What it does |
| :--- | :--- |
| `Position` | Where the (0, 0) of the tank goes |
| `Rotation` | Turns the tank around its (0, 0), clockwise |
| `Scale` | Makes it larger or smaller |
| `Origin` | Takes another point than (0, 0) for the three above |

`IDrawable` lets you write `canvas.Draw(_tank)`. In its `Draw`, the tank pushes its own `Transform` once, then draws its parts.

```csharp
public sealed class Tank : Transformable, IDrawable
{
    private readonly RectangleShape _tracks = new(-60f, -45f, 120f, 90f) { FillColor = Color.DarkSlateGray };
    private readonly RectangleShape _hull = new(-60f, -30f, 120f, 60f) { FillColor = Color.OliveDrab };

    public void Draw(Canvas canvas)
    {
        using (canvas.Push(Transform))
        {
            canvas.Draw(_tracks);
            canvas.Draw(_hull);
            canvas.Fill(new Circle(new Point(50f, -20f), 5f), Color.LightYellow);
        }
    }
}
```

The `Draw` of your game has nothing to push. It says what to draw, and each thing knows where it is.

```csharp
protected override void Draw(Canvas canvas, Frame frame) => canvas.Draw(_tank);
```

> [!IMPORTANT]
> Without the push, the tank stays in the corner of the screen, whatever its `Position`. The property only keeps the place. The push is what uses it.

The last line of the tank is a small light at the front. Here is where it shows, for a tank at (200, 100).

| The tank | The light on the tank | The light on the screen |
| :--- | :--- | :--- |
| Not turned | (50, -20) | (250, 80) |
| Turned by 90 degrees | (50, -20) | (220, 150) |
| Not turned, with a scale of 2 | (50, -20) | (300, 60) |

You never compute the last column. You write (50, -20), and the light stays on its tank.

To move the tank, change its properties. Its parts follow.

```csharp
_tank.Position = new Point(200f, 100f);
_tank.Rotation = Angle.FromDegrees(90f);
```

## A part that turns on its own

The turret turns without the tank, so it is a class of its own, with its own push. It is the Moon of the tank.

```csharp
public sealed class Turret : Transformable, IDrawable
{
    private readonly RectangleShape _barrel = new(0f, -6f, 80f, 12f) { FillColor = Color.DarkOliveGreen };
    private readonly CircleShape _dome = new(24f) { FillColor = Color.DarkOliveGreen };

    public void Draw(Canvas canvas)
    {
        using (canvas.Push(Transform))
        {
            canvas.Draw(_barrel);
            canvas.Draw(_dome);
        }
    }
}
```

The tank keeps one, a little behind its middle, and draws it inside its own push.

```csharp
private readonly Turret _turret = new() { Position = new Point(-10f, 0f) };
```

```csharp
using (canvas.Push(Transform))
{
    canvas.Draw(_tracks);
    canvas.Draw(_hull);
    canvas.Draw(_turret);
}
```

The second push adds to the first one. When the tank turns, the turret turns with it. When the turret turns, the tank does not.

You can go on like this, with a flag on the turret, or a soldier who holds a sword. Each part only knows where it is on the one
that carries it.

## Who has to push?

| What you draw | Who pushes |
| :--- | :--- |
| One sprite or one shape | Nobody. Its own `Position` and `Rotation` are enough |
| Several parts that move together | The class that holds them, once, in its `Draw` |
| A part that also moves on its own | The part too, and it is drawn inside the push of the first |
| Something small, without a class | You, in the `Draw` of your game |
| The whole world, seen by a camera | You, with [`canvas.Push(_camera)`](camera.md) |

## Ask a transform where something is

A transform is not only for drawing. Your game can ask it questions, with points and with directions.

| Method | Give it | It answers |
| :--- | :--- | :--- |
| `TransformPoint` | A place on the tank | This place on the screen |
| `TransformVector` | A direction or a speed on the tank | The same one on the screen |

The tank goes forward. For the tank, forward is always to the right. `TransformVector` gives where that is on the screen.

```csharp
Position += Transform.TransformVector(new Vector2(200f, 0f)) * time.Delta;
```

A speed has no place, only a direction and a length. This is why it has a method of its own, which turns it but does not move it.

### Fire from the end of the barrel

The barrel is on the turret, and the turret is on the tank. Put the two transforms together with `*`, first the one that carries,
then the one that is carried.

```csharp
Transform turret = Transform * _turret.Transform;

Point tip = turret.TransformPoint(new Point(80f, 0f));
Vector2 speed = turret.TransformVector(new Vector2(700f, 0f));
```

`tip` is where the shell starts, at the end of the barrel, and `speed` is how it flies. It is right whichever way the tank and its
turret are turned.

## From the screen to the tank

Sometimes you have a place on the screen, and you want it on the tank. `TryInvert` gives the transform that goes the other way.

The turret aims at the mouse. The mouse is on the screen, and the turret turns on the tank, so bring the mouse to the tank first.

```csharp
if (Transform.TryInvert(out Transform toTank))
    _turret.Rotation = (toTank.TransformPoint(target) - _turret.Position).Angle;
```

It also tells whether a click is on the tank, even when the tank is turned. For the tank itself, it is a plain rectangle.

```csharp
public bool IsUnder(Point point)
{
    return Transform.TryInvert(out Transform toTank)
        && new Rect(-60f, -45f, 120f, 90f).Contains(toTank.TransformPoint(point));
}
```

`TryInvert` answers `false` when the scale is 0. Everything is then at the same place, so there is no way back.

## The whole tank

Drive with <kbd>W</kbd>, <kbd>A</kbd>, <kbd>S</kbd> and <kbd>D</kbd>, aim with the mouse, and click to fire.

<details>
<summary><code>Tank.cs</code></summary>

```csharp
public sealed class Tank : Transformable, IDrawable
{
    private readonly RectangleShape _tracks = new(-60f, -45f, 120f, 90f) { FillColor = Color.DarkSlateGray };
    private readonly RectangleShape _hull = new(-60f, -30f, 120f, 60f) { FillColor = Color.OliveDrab };
    private readonly Turret _turret = new() { Position = new Point(-10f, 0f) };

    public void Aim(Point target)
    {
        if (Transform.TryInvert(out Transform toTank))
            _turret.Rotation = (toTank.TransformPoint(target) - _turret.Position).Angle;
    }

    public void Draw(Canvas canvas)
    {
        using (canvas.Push(Transform))
        {
            canvas.Draw(_tracks);
            canvas.Draw(_hull);
            canvas.Fill(new Circle(new Point(50f, -20f), 5f), Color.LightYellow);
            canvas.Draw(_turret);
        }
    }

    public void Drive(float forward, float turn, float seconds)
    {
        Rotation += Angle.FromDegrees(120f) * turn * seconds;
        Position += Transform.TransformVector(new Vector2(200f, 0f)) * forward * seconds;
    }

    public Shell Fire()
    {
        Transform turret = Transform * _turret.Transform;

        Point tip = turret.TransformPoint(new Point(80f, 0f));
        Vector2 speed = turret.TransformVector(new Vector2(700f, 0f));

        return new Shell(tip, speed);
    }
}
```

</details>

<details>
<summary><code>Shell.cs</code></summary>

```csharp
public sealed class Shell(Point place, Vector2 speed) : IDrawable
{
    private readonly CircleShape _shape = new(place, 7f) { FillColor = Color.Firebrick };

    public Point Position => _shape.Position;

    public void Draw(Canvas canvas) => canvas.Draw(_shape);

    public void Fly(float seconds) => _shape.Position += speed * seconds;
}
```

</details>

<details>
<summary><code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private readonly List<Shell> _shells = [];
    private readonly Tank _tank = new() { Position = new Point(480f, 270f) };

    protected override void Initialize() => Background = Color.DarkSeaGreen;

    protected override void FixedUpdate(GameTime time)
    {
        float forward = 0f;
        float turn = 0f;

        if (Keyboard.IsDown(Scancode.W))
            forward = 1f;

        if (Keyboard.IsDown(Scancode.S))
            forward = -1f;

        if (Keyboard.IsDown(Scancode.A))
            turn = -1f;

        if (Keyboard.IsDown(Scancode.D))
            turn = 1f;

        _tank.Drive(forward, turn, time.Delta);
        _tank.Aim(Mouse.Position);

        if (Mouse.WasPressed(MouseButton.Left))
            _shells.Add(_tank.Fire());

        foreach (Shell shell in _shells)
            shell.Fly(time.Delta);

        _shells.RemoveAll(shell => !Bounds.Contains(shell.Position));
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Shell shell in _shells)
            canvas.Draw(shell);

        canvas.Draw(_tank);
    }
}
```

</details>

`Turret.cs` is the one above.

## Three things to remember

- **Always write `using`.** Without it, the push never ends, and the rest of your game is drawn at the wrong place. While
  you work on your game, Khaos stops it and tells you.
- **The last one applies first.** `Transform * _turret.Transform` puts the point on the turret, then on the tank. The other way around
  gives another place.
- **`default` is not an empty transform.** It sends everything to (0, 0). To change nothing, use `Transform.Identity`.

> [!NOTE]
> If you know matrices, a `Transform` holds a
> [`Matrix3x2`](https://learn.microsoft.com/dotnet/api/system.numerics.matrix3x2), in its `Matrix` property. You can also make a
> transform from a matrix of your own. To make things like this tank, you never have to.
