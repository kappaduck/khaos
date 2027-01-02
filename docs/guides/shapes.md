# Make your own shapes

[Draw](drawing.md) showed circles, rectangles and a few triangles. On this page, you build the rest. A ship with a round window, stars that turn,
and a jelly that wobbles. The only image is the one of Kosmos.

![Kosmos flies in a rocket, seen through its round window, among stars that turn, a gray asteroid and a green jelly that wobbles](../images/guides/space.webp)

## Put corners around it

A `PolygonShape` is made of corners, one after the other. Here is the ship.

![The ship with its seven corners, numbered around it, and the point (0, 0) in its middle](../images/guides/hull.svg)

```csharp
private readonly PolygonShape _hull = new(new Point(0f, -190f), new Point(80f, -90f), new Point(80f, 90f), new Point(130f, 150f), new Point(-130f, 150f), new Point(-80f, 90f), new Point(-80f, -90f))
{
    FillColor = Color.Gainsboro
};
```

Count the corners from the middle of the ship, and not from the screen. That middle, the point (0, 0), is what goes on `Position`, and what the
ship turns around.

Go around the shape in one direction or the other. The sides can go in, as above the fins, but two of them must never cross.

> [!TIP]
> Draw your shape on squared paper first. Put a cross in the middle, and read the corners from there.

## Count the sides

When all the sides are the same, give a radius and how many there are.

![A triangle, a diamond, a pentagon, a hexagon and an octagon](../images/guides/sides.webp)

```csharp
private readonly PolygonShape _asteroid = new(new Point(160f, 400f), 60f, 6) { FillColor = Color.SlateGray };
```

There are 3, 4, 5, 6 and 8 sides in the picture. The first corner is always at the top.

## Make a star

A star has corners too. One is far from the middle, the next one is near, and so on all the way around.

```csharp
private static Point[] StarCorners(int branches, float outside, float inside)
{
    Point[] corners = new Point[branches * 2];

    for (int i = 0; i < corners.Length; i++)
    {
        Angle direction = Angle.FromDegrees((i * 180f / branches) - 90f);
        corners[i] = Point.Zero + Vector2.FromAngle(direction, i % 2 == 0 ? outside : inside);
    }

    return corners;
}
```

`Vector2.FromAngle` goes from the middle in a direction, for a length. An angle of 0 looks to the right, so the `- 90f` puts the first corner at the
top.

```csharp
PolygonShape star = new(StarCorners(5, 20f, 9f)) { FillColor = Color.Gold };
```

Try 8 branches, or bring 9 closer to 20. You get a sun, a flower or a gear.

## Draw the outline

```csharp
OutlineColor = Color.Firebrick,
OutlineThickness = 10f
```

The outline goes inside the shape, so a circle of 50 stays a circle of 50. Every shape has one, and it follows the corners by itself.

## Put an image inside

A sprite is always a rectangle. To see Kosmos through a round window, give its image to a circle.

```csharp
private readonly CircleShape _window = new(56f)
{
    OutlineColor = Color.Gold,
    OutlineThickness = 8f
};
```

```csharp
// When the image is loaded
_window.Texture = kosmos;
_window.Region = new RectI(0, 0, 16, 16);
```

`Region` is the part of the image to show, [as for a sprite](sprites.md#animate-it). Change it, and Kosmos swims behind the glass.

The image is stretched to the size of the shape. `FillColor` tints it, and leaves it alone when it is white, which it is at the start. Where the image
is transparent, you see what is behind. The ship draws a blue circle there, for the sky.

## Move the corners

The corners can change while the game runs. The jelly puts its 40 corners in a circle, and pushes each of them a little, in and out.

```csharp
public void Wobble(float seconds)
{
    for (int i = 0; i < _corners.Length; i++)
    {
        Angle direction = Angle.FromDegrees(i * 360f / _corners.Length);
        float radius = 70f + (8f * MathF.Sin((direction.Radians * 3f) + (seconds * 5f)));

        _corners[i] = Point.Zero + Vector2.FromAngle(direction, radius);
    }

    _body.Points = _corners;
}
```

`MathF.Sin` goes up and down [like a wave](maths.md#go-up-and-down), between -1 and 1. So the radius goes from 62 to 78. The 3 is how many bumps there are, and the 5 is how
fast they turn. Change these numbers, and see what your jelly becomes.

Keep the same array of corners from one frame to the next, as `_corners` here. Then nothing is thrown away, and the game stays smooth.

To move a shape, to turn it or to make it larger, change its `Position`, its `Rotation` or its `Scale`. Khaos then has nothing to build again.

## Which one to use

| You want | Use |
| :--- | :--- |
| A circle or a rectangle, here and now | `canvas.Fill` and `canvas.Draw` |
| A circle or a rectangle that turns, or that has an image inside | `CircleShape`, `RectangleShape` |
| Any other shape | `PolygonShape` |
| An image as it is | A [sprite](sprites.md) |
| Several shapes that move together | A class of your own, [as the tank](transforms.md) |

## The whole space

It uses the image of [Kosmos](sprites.md#put-an-image-in-your-game).

<details>
<summary>The whole <code>Ship.cs</code></summary>

```csharp
public sealed class Ship : Transformable, IDrawable
{
    private readonly PolygonShape _hull = new(new Point(0f, -190f), new Point(80f, -90f), new Point(80f, 90f), new Point(130f, 150f), new Point(-130f, 150f), new Point(-80f, 90f), new Point(-80f, -90f))
    {
        FillColor = Color.Gainsboro,
        OutlineColor = Color.Firebrick,
        OutlineThickness = 10f
    };

    private readonly CircleShape _sky = new(50f) { FillColor = Color.SteelBlue };

    private readonly CircleShape _window = new(56f)
    {
        OutlineColor = Color.Gold,
        OutlineThickness = 8f
    };

    public Ship(Texture kosmos)
    {
        _window.Texture = kosmos;
        ShowPicture(0);
    }

    public void Draw(Canvas canvas)
    {
        using (canvas.Push(Transform))
        {
            canvas.Draw(_hull);
            canvas.Draw(_sky);
            canvas.Draw(_window);
        }
    }

    public void ShowPicture(int picture) => _window.Region = new RectI(picture * 16, 0, 16, 16);
}
```

</details>

<details>
<summary>The whole <code>Jelly.cs</code></summary>

```csharp
public sealed class Jelly : Transformable, IDrawable
{
    private readonly Point[] _corners = new Point[40];

    private readonly PolygonShape _body = new(70f, 40)
    {
        FillColor = Color.MediumSeaGreen,
        OutlineColor = Color.PaleGreen,
        OutlineThickness = 6f
    };

    public void Draw(Canvas canvas)
    {
        using (canvas.Push(Transform))
        {
            canvas.Draw(_body);

            canvas.Fill(new Circle(new Point(-20f, -10f), 12f), Color.White);
            canvas.Fill(new Circle(new Point(20f, -10f), 12f), Color.White);
            canvas.Fill(new Circle(new Point(-20f, -10f), 5f), Color.Black);
            canvas.Fill(new Circle(new Point(20f, -10f), 5f), Color.Black);
        }
    }

    public void Wobble(float seconds)
    {
        for (int i = 0; i < _corners.Length; i++)
        {
            Angle direction = Angle.FromDegrees(i * 360f / _corners.Length);
            float radius = 70f + (8f * MathF.Sin((direction.Radians * 3f) + (seconds * 5f)));

            _corners[i] = Point.Zero + Vector2.FromAngle(direction, radius);
        }

        _body.Points = _corners;
    }
}
```

</details>

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private readonly PolygonShape _asteroid = new(new Point(160f, 400f), 60f, 6)
    {
        FillColor = Color.SlateGray,
        OutlineColor = Color.Silver,
        OutlineThickness = 8f
    };

    private readonly Jelly _jelly = new() { Position = new Point(790f, 330f) };
    private readonly PolygonShape[] _stars = new PolygonShape[14];

    private Ship _ship;

    protected override void Initialize()
    {
        Background = Color.MidnightBlue;

        Texture sheet = Assets.Load(Assets.KosmosSwim);
        sheet.PixelArt = true;

        _ship = new Ship(sheet);

        Random random = new(5);
        Point[] corners = StarCorners(5, 20f, 9f);

        for (int i = 0; i < _stars.Length; i++)
        {
            float size = 0.4f + (random.NextSingle() * 0.8f);

            _stars[i] = new PolygonShape(corners)
            {
                FillColor = Color.Gold,
                Position = new Point(random.Next(40, 920), random.Next(30, 510)),
                Scale = new Vector2(size, size)
            };
        }
    }

    protected override void Update(GameTime time)
    {
        float seconds = (float)time.Total;

        foreach (PolygonShape star in _stars)
            star.Rotation += Angle.FromDegrees(30f) * time.Delta;

        _asteroid.Rotation -= Angle.FromDegrees(20f) * time.Delta;
        _jelly.Wobble(seconds);

        _ship.Position = new Point(460f, 270f + (16f * MathF.Sin(seconds * 2f)));
        _ship.Rotation = Angle.FromDegrees(4f * MathF.Sin(seconds));
        _ship.ShowPicture((int)(seconds * 6f) % 4);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (PolygonShape star in _stars)
            canvas.Draw(star);

        canvas.Draw(_asteroid);
        canvas.Draw(_jelly);
        canvas.Draw(_ship);
    }

    private static Point[] StarCorners(int branches, float outside, float inside)
    {
        Point[] corners = new Point[branches * 2];

        for (int i = 0; i < corners.Length; i++)
        {
            Angle direction = Angle.FromDegrees((i * 180f / branches) - 90f);
            corners[i] = Point.Zero + Vector2.FromAngle(direction, i % 2 == 0 ? outside : inside);
        }

        return corners;
    }
}
```

</details>

## Advanced

You can make a whole game without this part. Come back when you need it.

### Repeat an image

A wall of bricks or a lawn is one small image, again and again. A shape stretches its image, but the triangles of
[Draw](drawing.md#blend-colors) can repeat it.

![The same small ducks, side by side, on the whole picture](../images/guides/wallpaper.webp)

Each corner says where it is on the screen, then where it is in the image. When you go past the edge of the image, it starts again.

```csharp
protected override void Draw(Canvas canvas, Frame frame)
{
    Vertex topLeft = new(new Point(0f, 0f), Color.White, new Point(0f, 0f));
    Vertex topRight = new(new Point(960f, 0f), Color.White, new Point(320f, 0f));
    Vertex bottomRight = new(new Point(960f, 220f), Color.White, new Point(320f, 73f));
    Vertex bottomLeft = new(new Point(0f, 220f), Color.White, new Point(0f, 73f));

    canvas.DrawTriangles(_ducks, topLeft, topRight, bottomRight, topLeft, bottomRight, bottomLeft);
}
```

The image is 64 pixels wide, and the corners on the right are at 320, so you see it 5 times. 960 units for 320 pixels also makes it 3 times larger.

Triangles can also [bend an image and light the night](triangles.md).

> [!IMPORTANT]
> Draw the image with a width and a height of 16, 32, 64, 128 or 256 pixels. With another size, the browser stretches its edge instead of
> repeating it.
