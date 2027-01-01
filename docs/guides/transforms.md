# Move several parts as one

A tank is a body, two tracks and a turret. When the tank moves, they all move, and the turret turns on its own. On this page you
build one that you drive, and you learn the two tools behind it, `Transform` and `canvas.Push`.

![A tank seen from above drives in a circle, while its turret follows the mouse and fires](../images/guides/tank.webp)

If you have never drawn a shape, [start with the lighthouse](drawing.md).

## The problem

You could draw the tank with its real places on the screen.

```csharp
canvas.Fill(new Rect(140f, 70f, 120f, 60f), Color.OliveDrab);
canvas.Fill(new Circle(new Point(190f, 100f), 24f), Color.DarkOliveGreen);
```

It works, until the tank moves. You then have to change both places. And when it turns, a `Rect` cannot follow, and you need
trigonometry to find where the turret went.

## The tank has its own space

Forget the screen. Draw the tank on a sheet of paper, with its middle at (0, 0) and its front to the right.

![The tank on its sheet, 120 units long and 90 wide, with (0, 0) in its middle](../images/guides/tank-sheet.svg)

These numbers never change. Wherever the tank goes, its front is at 60 and its middle at 0.

What changes is where the sheet lies on the screen. This is what a `Transform` says.

## What a transform is

A `Transform` is a position, a rotation and a scale, in one value. It takes a point of the sheet, and gives its place on the screen.

Every shape and every sprite has one. Your own class gets one too when it derives from `Transformable`, from the properties that
you set.

| Property | What it does to the sheet |
| :--- | :--- |
| `Position` | Puts its (0, 0) at this place of the screen |
| `Rotation` | Turns it around its (0, 0), clockwise |
| `Scale` | Makes everything on it larger or smaller |
| `Origin` | Takes another point than (0, 0) for the three above |

## Draw through it

`canvas.Push` puts the sheet on the screen. What you draw after it uses the places of the sheet.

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

The last line is a small light at the front. Here is where it shows, for a tank at (200, 100).

| The tank | The light on the sheet | The light on the screen |
| :--- | :--- | :--- |
| Not turned | (50, -20) | (250, 80) |
| Turned by 90 degrees | (50, -20) | (220, 150) |
| Not turned, with a scale of 2 | (50, -20) | (300, 60) |

You never compute the last column. You write (50, -20), and the light stays on its tank.

The push ends at the closing brace, and you are back on the screen. The
[`using`](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/using) does it for you, even if an error happens in
between.

To move the tank, change its properties. Its parts follow.

```csharp
_tank.Position = new Point(200f, 100f);
_tank.Rotation = Angle.FromDegrees(90f);
```

## A push inside another

The turret turns on its own, so it has its own sheet. It lies on the one of the tank.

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

## Ask a transform where something is

A transform is not only for drawing. Your game can ask it questions, with points and with directions.

| Method | Give it | It answers |
| :--- | :--- | :--- |
| `TransformPoint` | A place on the sheet | This place on the screen |
| `TransformVector` | A direction or a speed on the sheet | The same one on the screen |

The tank goes forward. On its sheet, forward is always to the right. `TransformVector` gives where that is on the screen.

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

## Go back to the sheet

Sometimes you have a place on the screen, and you want it on the sheet. `TryInvert` gives the transform that goes the other way.

The turret aims at the mouse. The mouse is on the screen, and the turret turns on the tank, so bring the mouse to the tank first.

```csharp
if (Transform.TryInvert(out Transform toTank))
    _turret.Rotation = (toTank.TransformPoint(target) - _turret.Position).Angle;
```

It also tells whether a click is on the tank, even when the tank is turned. On the sheet, it is a plain rectangle.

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

## Push without a class

You do not always need a class. For something small, make the transform yourself and push it.

```csharp
using (canvas.Push(Transform.CreateRotation(Angle.FromDegrees(10f), Bounds.Center)))
{
    canvas.Draw(_sign);     // the sign hangs a little sideways
}
```

| Method | What it makes |
| :--- | :--- |
| `Transform.Create` | A position, a rotation and a scale, all at once |
| `Transform.CreateTranslation` | A move |
| `Transform.CreateRotation` | A rotation, around (0, 0) or around a point that you give |
| `Transform.CreateScale` | A scale |

## Three things to remember

- **Always write `using`.** Without it, the push never ends, and the rest of your game is drawn on the wrong sheet. While
  you work on your game, Khaos stops it and tells you.
- **The last one applies first.** `Transform * _turret.Transform` puts the point on the turret, then on the tank. The other way around
  gives another place.
- **`default` is not an empty transform.** It sends everything to (0, 0). To change nothing, use `Transform.Identity`.

> [!NOTE]
> If you know matrices, a `Transform` holds a
> [`Matrix3x2`](https://learn.microsoft.com/dotnet/api/system.numerics.matrix3x2), in its `Matrix` property. You can also make a
> transform from a matrix of your own. To make things like this tank, you never have to.
