# Draw

On this page you draw a lighthouse at night, with its beam that turns and a boat on the sea. You need no image, only shapes.

![A lighthouse turns its beam over a dark sea, and a small boat rocks on the water](../images/guides/night.webp)

To follow along, start from an [empty window](project-structure.md#start-from-an-empty-window), and write in `Game.cs`.

## Draw your first shapes

Everything happens in `Draw`. It gives you a `canvas`, and you put shapes on it.

```csharp
public sealed class Game() : Game2D(1280, 720)
{
    protected override void Initialize() => Background = Color.MidnightBlue;

    protected override void Draw(Canvas canvas, Frame frame)
    {
        // The moon
        canvas.Fill(new Circle(new Point(1060f, 130f), 50f), Color.LightYellow);

        // The lighthouse, with its lamp, its tower and a red stripe
        canvas.Fill(new Rect(290f, 200f, 60f, 40f), Color.Gold);
        canvas.Fill(new Rect(280f, 240f, 80f, 280f), Color.White);
        canvas.Fill(new Rect(280f, 320f, 80f, 60f), Color.Firebrick);

        // The sea
        canvas.Fill(new Rect(0f, 520f, 1280f, 200f), Color.DarkSlateBlue);
    }
}
```

![A white lighthouse with a red stripe stands by the sea, under the moon](../images/guides/night-first.png)

`Background` is the color behind everything. Khaos paints it before each `Draw`, so you always start from a clean picture.

| Method | What it draws |
| :--- | :--- |
| `canvas.Fill` | A full circle or rectangle |
| `canvas.Draw` | Only its outline. Add a number to make it thicker, as in `canvas.Draw(moon, Color.Gold, 4f)` |
| `canvas.DrawLine` | A line between two points |

## Where things go

A place is a `Point`, with how far it is to the right, then how far it is **down**. The top left corner is (0, 0).

![X goes to the right and Y goes down, from (0, 0) at the top left to (1280, 720)](../images/guides/axes.svg)

A `Circle` takes its center and its radius. A `Rect` takes its left side, its top, its width and its height.

These numbers are in units, not in pixels. Your game is always 1280 units wide, in a small window or on a large screen, and Khaos makes
the picture fit. `Bounds` is the whole game as a rectangle, so `Bounds.Center` is its middle.

## What is in front

What you draw last goes on top. In the sample, the red stripe comes after the tower. The other way around, the tower would hide it.

Start with what is far away, and finish with what is near.

## Choose a color

```csharp
Color red = Color.Firebrick;                 // by its name
Color sand = Color.FromHex("#E8D5A3");       // as in a paint program
Color sky = new(25, 25, 112);                // red, green and blue
Color fog = Color.White.WithOpacity(0.2f);   // you see through it
```

Red, green and blue go from 0 to 255. The names are those of the web, and [this page](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Values/named-color) shows them all.

`Color.Lerp` mixes two colors. At 0.5, you get the middle.

## Keep a shape and make it move

So far, every shape is drawn and forgotten. The beam must turn, so the game keeps it, in a field.

```csharp
private readonly PolygonShape _beam = new(new Point(0f, 0f), new Point(1200f, -120f), new Point(1200f, 120f))
{
    Position = new Point(320f, 220f),
    FillColor = Color.LightYellow.WithOpacity(0.25f)
};
```

A `PolygonShape` is made of its corners, one after the other around it. This one is a long triangle, which starts at the lamp.

Turn it in `Update`, and draw it before the lighthouse, so that it passes behind.

```csharp
protected override void Update(GameTime time)
{
    _beam.Rotation += Angle.FromDegrees(45f) * time.Delta;
}
```

```csharp
// In Draw, before the lamp
canvas.Draw(_beam);
```

It turns by 45 degrees per second, a whole turn in 8 seconds.

There are three shapes to keep.

| Shape | What it needs | Where its `Position` is |
| :--- | :--- | :--- |
| `CircleShape` | A radius | Its center |
| `RectangleShape` | A size | Its top left corner |
| `PolygonShape` | Its corners, or a radius and a number of sides | The point (0, 0) of its corners |

They all have the same properties.

| Property | What it changes |
| :--- | :--- |
| `Position` | Where it is |
| `Rotation` | How much it is turned |
| `Scale` | How much it is stretched. At 2, it is twice as large |
| `Origin` | The point of the shape that goes on `Position`, and that it turns around |
| `FillColor` | The color inside |
| `OutlineColor` and `OutlineThickness` | Its outline, which stays inside the shape |
| `Texture` | An image to show inside, such as a round portrait |

> [!TIP]
> A rectangle turns around its top left corner, which is rarely what you want. Put its `Origin` in its middle. For a size of
> 120 by 20, it is `new Point(60f, 10f)`.

## Your own drawable

The boat has a hull and a sail, and they must move together. Make it a class of your own, in a new file, `Boat.cs`.

```csharp
public sealed class Boat : Transformable, IDrawable
{
    private readonly PolygonShape _hull = new(new Point(-80f, 0f), new Point(80f, 0f), new Point(50f, 40f), new Point(-50f, 40f))
    {
        FillColor = Color.SaddleBrown
    };

    private readonly PolygonShape _sail = new(new Point(0f, -130f), new Point(70f, -15f), new Point(0f, -15f))
    {
        FillColor = Color.WhiteSmoke
    };

    public void Draw(Canvas canvas)
    {
        using (canvas.Push(Transform))
        {
            canvas.Draw(_sail);
            canvas.Draw(_hull);
        }
    }
}
```

- `Transformable` gives the boat a `Position`, a `Rotation` and a `Scale`, like any shape.
- `IDrawable` says that the game can draw it, with its `Draw` method.
- `Transform` is the three of them in one value. It says where the boat is, and how it is turned.
- `canvas.Push(Transform)` applies it to everything that you draw inside its braces.

So the hull and the sail have their places on the boat, counted from its middle, and never on the screen. The mast is at 0 and the
back at -80, wherever the boat goes. When the boat turns, both turn with it.

Your game now has a boat, and rocks it on the waves.

```csharp
private readonly Boat _boat = new() { Position = new Point(860f, 540f) };
```

```csharp
// In Update
_boat.Rotation = Angle.FromDegrees(4f * MathF.Sin((float)time.Total * 2f));
```

```csharp
// In Draw, after the sea
canvas.Draw(_boat);
```

[Move several parts as one](transforms.md) goes further, with a tank whose turret turns on its own.

> [!IMPORTANT]
> Write `class`, not `struct`. C# makes a copy of a struct each time you draw it, and .NET has to clean these copies up while the
> game runs.

## Blend colors

The sky is lighter near the sea. To go from one color to another, draw triangles, and give a color to each corner. Two triangles make a
rectangle.

```csharp
private readonly Vertex[] _sky =
[
    new(new Point(0f, 0f), Color.MidnightBlue),
    new(new Point(1280f, 0f), Color.MidnightBlue),
    new(new Point(1280f, 520f), Color.SlateBlue),

    new(new Point(0f, 0f), Color.MidnightBlue),
    new(new Point(1280f, 520f), Color.SlateBlue),
    new(new Point(0f, 520f), Color.SlateBlue)
];
```

```csharp
// First in Draw
canvas.DrawTriangles(_sky);
```

Your scene is finished.

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(1280, 720)
{
    private readonly Vertex[] _sky =
    [
        new(new Point(0f, 0f), Color.MidnightBlue),
        new(new Point(1280f, 0f), Color.MidnightBlue),
        new(new Point(1280f, 520f), Color.SlateBlue),

        new(new Point(0f, 0f), Color.MidnightBlue),
        new(new Point(1280f, 520f), Color.SlateBlue),
        new(new Point(0f, 520f), Color.SlateBlue)
    ];

    private readonly PolygonShape _beam = new(new Point(0f, 0f), new Point(1200f, -120f), new Point(1200f, 120f))
    {
        Position = new Point(320f, 220f),
        FillColor = Color.LightYellow.WithOpacity(0.25f)
    };

    private readonly Boat _boat = new() { Position = new Point(860f, 540f) };

    protected override void Initialize() => Background = Color.MidnightBlue;

    protected override void Update(GameTime time)
    {
        _beam.Rotation += Angle.FromDegrees(45f) * time.Delta;
        _boat.Rotation = Angle.FromDegrees(4f * MathF.Sin((float)time.Total * 2f));
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        canvas.DrawTriangles(_sky);
        canvas.Fill(new Circle(new Point(1060f, 130f), 50f), Color.LightYellow);

        canvas.Draw(_beam);
        canvas.Fill(new Rect(290f, 200f, 60f, 40f), Color.Gold);
        canvas.Fill(new Rect(280f, 240f, 80f, 280f), Color.White);
        canvas.Fill(new Rect(280f, 320f, 80f, 60f), Color.Firebrick);
        canvas.Fill(new Rect(0f, 520f, 1280f, 200f), Color.DarkSlateBlue);

        canvas.Draw(_boat);
    }
}
```

</details>

## Which one to use

| You want to | Use |
| :--- | :--- |
| Draw something simple, here and now | `canvas.Fill` and `canvas.Draw` |
| Turn something, stretch it or give it an outline | A shape that you keep in a field |
| Move several parts together | A class of your own, with `Transformable` and `IDrawable` |
| Go from one color to another | `canvas.DrawTriangles` |

Create what you keep in a field or in `Initialize`, never in `Draw`, which runs again for each frame.

Next, [show an image](sprites.md), [make your own shapes](shapes.md), or [move several parts as one](transforms.md).
