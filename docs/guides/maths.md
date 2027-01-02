# The maths of a game

You need very little of it, and you can see all of it move. In this garden, each thing follows the mouse or the time with one idea. Take the ones
you need, and leave the others for another day.

![At night, lanterns hang in a wave, a lamp turns toward the mouse, fireflies go around Kosmos, a moth glides, and one square of the garden is lit](../images/guides/maths.webp)

| What you see | The idea |
| :--- | :--- |
| Kosmos goes to the mouse | [A steady speed](#go-straight-to-a-place) |
| The moth glides to it | [A part of the way that is left](#glide-to-a-place) |
| The lamp turns toward it | [An angle](#look-at-something) |
| The fireflies go around Kosmos | [An angle and a length](#go-around-something) |
| The lanterns go up and down | [A wave](#go-up-and-down) |
| One square is lit | [A grid](#use-a-grid) |

## A place and a move

A `Point` is a place. A `Vector2` is a move, with how far to the right, then how far down. To go from a frog to Kosmos, take the second place
minus the first one.

![From the frog at (100, 100) to Kosmos at (400, 300), the move is 300 to the right and 200 down](../images/guides/move.svg)

```csharp
Point frog = new(100f, 100f);
Point kosmos = new(400f, 300f);

Vector2 way = kosmos - frog;              // (300, 200)
Point halfway = frog + (way * 0.5f);      // (250, 200)
float distance = way.Length();            // about 360
```

| You write | You get |
| :--- | :--- |
| A place minus a place | The move between them |
| A place plus a move | Another place |
| A move times a number | A longer or a shorter move |
| A place plus a place | An error. It means nothing, so your editor tells you |

A speed is a move too, for one second. Multiply it by `time.Delta`, and you have [the move of this step](game-loop.md#move-at-the-same-speed-everywhere).

## Go straight to a place

Kosmos goes to the mouse at a steady speed, 150 units per second, and stops on it.

```csharp
_kosmos.Position = _kosmos.Position.MoveTowards(Mouse.Position, 150f * time.Delta);
```

Give `MoveTowards` where to go, and how far it can go in this step. Take it for an enemy, an elevator or a door.

## Glide to a place

The moth has no speed. At each step, it goes *a part of the way that is left*. Say that it is 100 units away, and goes a quarter of the way each time.

| Step | It goes | It is still |
| :--- | :--- | :--- |
| 1 | 25 units | 75 units away |
| 2 | 19 units | 56 units away |
| 3 | 14 units | 42 units away |

Nobody told it to slow down. The way that is left gets shorter, so a quarter of it does too. It leaves fast, and lands softly.

`Point.Lerp` finds the point that is a part of the way between two others.

![Between the moth and the place where it goes, 0 is on the moth, 0.25 at a quarter of the way, 0.5 in the middle and 1 on the place](../images/guides/lerp.svg)

Give it where the moth is, where it goes, and the part. What comes back is the new place of the moth.

```csharp
// In FixedUpdate
Point above = Mouse.Position + new Vector2(0f, -70f);
_moth = Point.Lerp(_moth, above, 0.06f);
```

There are 60 steps in a second, so a part is small. Here it is 0.06, which is 6% of what is left. Try 0.02 for a lazy moth, and 0.3 for a nervous one.

Take it for a camera that follows, or a menu that slides in. `Color.Lerp` and `float.Lerp` do the same with a color and a number.

## Look at something

An `Angle` is a direction. It starts at the right, and turns like the hands of a clock.

![A circle with 0 degrees to the right, 90 down, 180 to the left, and 270 or -90 up](../images/guides/angles.svg)

Every move has an `Angle`. So to look at the mouse, take the move that goes to it.

```csharp
Angle wanted = (Mouse.Position - _beam.Position).Angle;
```

Put it in `Rotation`, and the lamp looks there at once. To turn little by little, use `MoveTowards` again.

```csharp
_beam.Rotation = _beam.Rotation.MoveTowards(wanted, Angle.FromDegrees(40f) * time.Delta);
```

It turns by 40 degrees per second, and always by the shorter side. From 350 to 10 degrees, it goes through 0 and not all the way around.

## Go around something

The other way is useful too. `Vector2.FromAngle` takes a direction and a length, and gives the move.

```csharp
Angle direction = Angle.FromDegrees(seconds * 120f);
Point firefly = _kosmos.Position + Vector2.FromAngle(direction, 70f);
```

The angle grows with the time, so the firefly goes around Kosmos in 3 seconds, 70 units away. The garden has five of them. Each one starts 72
degrees after the last, since 5 times 72 makes a whole turn.

It also makes a shot that leaves in a direction, a menu in a circle, or [a star](shapes.md#make-a-star).

## Go up and down

`MathF.Sin` is a wave. Give it the time, and it goes from -1 to 1 and back, forever.

```csharp
float height = 70f + (20f * MathF.Sin(seconds * 2f));
```

| The number | What it is | Larger, it goes |
| :--- | :--- | :--- |
| `70f` | The middle | Lower on the screen |
| `20f` | How far it goes from the middle | Farther |
| `2f` | The speed | Faster |

Add a little for each lantern, and they no longer move together. The wave goes from one to the next.

```csharp
float height = 70f + (20f * MathF.Sin((seconds * 2f) + (i * 0.6f)));
```

Use it for a coin that floats, a light that breathes, or [a ship at sea](camera.md#zoom-and-turn).

## Use a grid

Many games are made of squares. To know which one is under the mouse, divide by the size of a square, and drop the decimals with `Floor`.

```csharp
PointI under = new Point(Mouse.Position.X / 80f, (Mouse.Position.Y - 300f) / 80f).Floor();
```

The squares are 80 units wide, and the garden starts 300 units down. `under` is (0, 0) for the first square, (1, 0) for the next one on its right, and so
on.

A `PointI` is a point with whole numbers. The I is for *integer*. A `RectI` is a rectangle of squares, and `Cells` gives them one by one.

```csharp
private static readonly RectI _garden = new(0, 0, 12, 3);
```

```csharp
foreach (PointI cell in _garden.Cells)
{
    Rect tile = new(cell.X * 80f, 300f + (cell.Y * 80f), 80f, 80f);
    canvas.Fill(tile, cell == under ? Color.YellowGreen : Color.DarkGreen);
}
```

To go back to the screen, multiply by 80 again. `_garden.Contains(under)` says whether the mouse is in the garden.

## Add some luck

```csharp
int die = Random.Shared.Next(1, 7);                                // 1 to 6
float speed = 100f + (Random.Shared.NextSingle() * 50f);           // 100 to 150
bool lucky = Random.Shared.NextSingle() < 0.1f;                    // one time out of ten
Color color = _colors[Random.Shared.Next(_colors.Length)];         // one of the list
```

`Next` never gives its second number. For a die that stops at 6, write 7.

## The whole garden

It uses `kosmos.png`, which comes with a new game.

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private static readonly RectI _garden = new(0, 0, 12, 3);

    private readonly PolygonShape _beam = new(new Point(0f, 0f), new Point(1100f, -90f), new Point(1100f, 90f))
    {
        FillColor = Color.LightYellow.WithOpacity(0.25f),
        Position = new Point(40f, 500f)
    };

    private Sprite _kosmos;
    private Point _moth = new(480f, 100f);

    protected override void Initialize()
    {
        Background = Color.MidnightBlue;

        Texture image = Assets.Load(Assets.Kosmos);
        _kosmos = new Sprite(image, new Point(480f, 300f)) { Origin = new Point(48f, 48f) };
    }

    protected override void FixedUpdate(GameTime time)
    {
        // A steady speed
        _kosmos.Position = _kosmos.Position.MoveTowards(Mouse.Position, 150f * time.Delta);

        // A glide, a little above the mouse
        Point above = Mouse.Position + new Vector2(0f, -70f);
        _moth = Point.Lerp(_moth, above, 0.06f);

        // The lamp turns to the mouse
        Angle wanted = (Mouse.Position - _beam.Position).Angle;
        _beam.Rotation = _beam.Rotation.MoveTowards(wanted, Angle.FromDegrees(40f) * time.Delta);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        float seconds = (float)frame.Time.Total;

        DrawGarden(canvas);
        DrawLanterns(canvas, seconds);

        canvas.Draw(_beam);
        canvas.Fill(new Circle(_beam.Position, 18f), Color.Gold);

        canvas.Draw(_kosmos);
        DrawFireflies(canvas, seconds);

        canvas.Fill(new Circle(_moth + new Vector2(-9f, 0f), 9f), Color.Lavender);
        canvas.Fill(new Circle(_moth + new Vector2(9f, 0f), 9f), Color.Lavender);

        canvas.Draw(new Circle(Mouse.Position, 10f), Color.White, 2f);
    }

    private void DrawGarden(Canvas canvas)
    {
        PointI under = new Point(Mouse.Position.X / 80f, (Mouse.Position.Y - 300f) / 80f).Floor();

        foreach (PointI cell in _garden.Cells)
        {
            Rect tile = new(cell.X * 80f, 300f + (cell.Y * 80f), 80f, 80f);
            Color grass = (cell.X + cell.Y) % 2 == 0 ? Color.DarkGreen : Color.DarkOliveGreen;

            canvas.Fill(tile, cell == under ? Color.YellowGreen : grass);
        }
    }

    private void DrawFireflies(Canvas canvas, float seconds)
    {
        for (int i = 0; i < 5; i++)
        {
            Angle direction = Angle.FromDegrees((i * 72f) + (seconds * 120f));
            Point firefly = _kosmos.Position + Vector2.FromAngle(direction, 70f);

            canvas.Fill(new Circle(firefly, 6f), Color.Gold);
        }
    }

    private static void DrawLanterns(Canvas canvas, float seconds)
    {
        for (int i = 0; i < 12; i++)
        {
            float height = 70f + (20f * MathF.Sin((seconds * 2f) + (i * 0.6f)));
            canvas.Fill(new Circle(new Point(40f + (i * 80f), height), 16f), Color.OrangeRed);
        }
    }
}
```

</details>

## Advanced

You can make a whole game without this part. Come back when you need it.

### Compare two numbers

Add 0.1 ten times, and you do not get 1. You get 1.0000001, because a `float` keeps only about seven digits. So `==` can say no to two places that
look the same.

```csharp
if (ball.IsApproximately(hole, 0.5f))
    Win();
```

`IsApproximately` says whether they are closer than the number that you give. `MoveTowards` stops exactly on its target, so there `==` works.

### Glide in `Update`

In `FixedUpdate`, every step is as long as the others. In `Update`, a step is longer on a slow computer, so the same part would make the moth slower there.
This line gives the right part for each step.

```csharp
float part = 1f - MathF.Exp(-4f * time.Delta);
_moth = Point.Lerp(_moth, above, part);
```

Write a larger number than 4 to go faster. You do not have to know why it works to use it.

### Bounce

When a ball hits the floor, its speed turns back up. `Vector2.Reflect` does it for a wall in any direction. Give it the speed, and the direction that the
wall looks at.

```csharp
_speed = Vector2.Reflect(_speed, Vector2.Up);      // (3, 4) becomes (3, -4)
```
