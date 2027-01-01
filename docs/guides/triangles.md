# Bend an image, light the night

A flag in the wind, a reflection in the water, a lantern in the dark. None of them is an image that you draw or a shape that Khaos knows. All three are
made of triangles, and the same small class.

![A lantern goes from a flag that waves to Kosmos and its reflection, and the rest of the pond stays in the dark](../images/guides/triangles.webp)

On this page, you make that pond.

## One triangle

A triangle has three corners. In Khaos, a corner is a `Vertex`. It has a place and a color, and the colors blend between the corners.

![A triangle, gold at the top, blue at the left and pink at the right](../images/guides/triangle.webp)

```csharp
canvas.DrawTriangles(
    new Vertex(new Point(640f, 60f), Color.Gold),
    new Vertex(new Point(1060f, 660f), Color.DeepPink),
    new Vertex(new Point(220f, 660f), Color.DodgerBlue));
```

A corner can also say which place of an image it shows, in pixels of that image. Then move the corner, and the image follows. This is the whole trick of
this page.

## A strip

One triangle is not much. Two of them make a strip with four corners, and many strips make anything. This class keeps them for you.

```csharp
public sealed class Strips(int count)
{
    private readonly Vertex[] _vertices = new Vertex[count * 6];

    public ReadOnlySpan<Vertex> Vertices => _vertices;

    public void Set(int index, Vertex topLeft, Vertex topRight, Vertex bottomRight, Vertex bottomLeft)
    {
        int first = index * 6;

        _vertices[first] = topLeft;
        _vertices[first + 1] = topRight;
        _vertices[first + 2] = bottomRight;

        _vertices[first + 3] = topLeft;
        _vertices[first + 4] = bottomRight;
        _vertices[first + 5] = bottomLeft;
    }
}
```

Each strip takes six places, since its two triangles have three corners each. The list is made once and filled again, so the game
[stays smooth](smooth.md#use-the-same-objects-again).

## A flag in the wind

Save this picture in the `assets` folder of your game, under the name `flag.png`. It is shown larger here.

<p><img src="../images/guides/flag.png" alt="A cream flag with Kosmos in the middle, and a red band at the top and the bottom" width="288" height="192" style="image-rendering: pixelated; margin-left: 0"></p>

Cut it into 24 strips, side by side. Each one goes up and down a little later than the one before, and you have a wave.

![The same flag twice. At the left, black lines show its strips and their triangles](../images/guides/flag.webp)

```csharp
public sealed class Flag(Texture cloth) : IDrawable
{
    private const int Count = 24;

    private readonly Strips _strips = new(Count);

    public void Draw(Canvas canvas)
    {
        canvas.Fill(new Rect(146f, 70f, 14f, 400f), Color.SaddleBrown);
        canvas.DrawTriangles(cloth, _strips.Vertices);
    }

    public void Wave(float seconds)
    {
        for (int i = 0; i < Count; i++)
        {
            float left = i / (float)Count;
            float right = (i + 1) / (float)Count;

            _strips.Set(i, Corner(left, 0f, seconds), Corner(right, 0f, seconds), Corner(right, 1f, seconds), Corner(left, 1f, seconds));
        }
    }

    // 0 is the pole and the top, 1 is the other end and the bottom
    private Vertex Corner(float across, float down, float seconds)
    {
        float wave = (across * 9f) - (seconds * 5f);

        Point place = new(160f + (across * 300f), 90f + (down * 200f) + (MathF.Sin(wave) * across * 26f));
        Point inImage = new(across * cloth.Size.Width, down * cloth.Size.Height);

        float shadow = (MathF.Cos(wave) + 1f) * 0.3f * across;

        return new Vertex(place, Color.Lerp(Color.White, Color.MidnightBlue, shadow), inImage);
    }
}
```

Look at `Corner`, where everything happens.

- `across` and `down` go from 0 to 1. They give the place on the screen and the place in the image.
- `MathF.Sin` makes [the wave](maths.md). It is multiplied by `across`, which is 0 at the pole, so the flag stays attached.
- The color tints the image. White leaves it as it is, and a darker color makes the folds. Without it, the flag looks like paper that slides.

## A reflection in the water

The reflection is the same image, with the strips one under the other. The first strip shows the bottom of Kosmos, and the last one shows the top of the
head, so the duck is upside down.

![Kosmos on the water. Under the line, the same duck upside down, bluer, bent, and fading with the depth](../images/guides/reflection.webp)

```csharp
public sealed class Reflection(Texture kosmos) : IDrawable
{
    private const int Count = 20;

    private readonly Strips _strips = new(Count);

    public void Draw(Canvas canvas) => canvas.DrawTriangles(kosmos, _strips.Vertices);

    public void Ripple(float seconds)
    {
        for (int i = 0; i < Count; i++)
        {
            float top = i / (float)Count;
            float bottom = (i + 1) / (float)Count;

            _strips.Set(i, Corner(0f, top, seconds), Corner(1f, top, seconds), Corner(1f, bottom, seconds), Corner(0f, bottom, seconds));
        }
    }

    // 0 is the line of the water, 1 is the deepest row
    private static Vertex Corner(float across, float depth, float seconds)
    {
        float sway = MathF.Sin((depth * 14f) - (seconds * 3f)) * (3f + (depth * 16f));

        Point place = new(740f + (across * 240f) + sway, 440f + (depth * 200f));
        Point inImage = new(across * 96f, 80f - (depth * 80f));

        return new Vertex(place, Color.LightSkyBlue.WithOpacity(0.5f * (1f - depth)), inImage);
    }
}
```

Each row slides to the left and to the right, and more in the deep. The opacity goes down to 0, so the water takes it away.

The feet of Kosmos are in the water, below the pixel 80 of the image. This is why the reflection starts there, and why the game draws only what is above.

```csharp
canvas.Draw(_kosmos, new RectI(0, 0, 96, 80), new Rect(740f, 240f, 240f, 200f));
```

## A lantern in the dark

To light a place, draw the dark everywhere else. It is a ring around the lantern, with nothing in its middle. Its color goes from invisible to almost
black, then stays so up to the edges of the screen.

```csharp
public sealed class Night : IDrawable
{
    private const int Slices = 48;

    private static readonly Color _dark = new(6, 6, 26);

    private readonly Strips _glow = new(Slices);
    private readonly Strips _shade = new(Slices * 2);

    public void Draw(Canvas canvas)
    {
        canvas.DrawTriangles(_shade.Vertices);
        canvas.DrawTriangles(_glow.Vertices);
    }

    public void Light(Point lantern, float seconds)
    {
        float radius = 280f + (8f * MathF.Sin(seconds * 9f));

        for (int i = 0; i < Slices; i++)
        {
            Ring(_glow, i, i, lantern, (0f, Color.Orange.WithOpacity(0.3f)), (radius, Color.Orange.WithOpacity(0f)));

            Ring(_shade, i, i, lantern, (60f, _dark.WithOpacity(0f)), (radius, _dark.WithOpacity(0.92f)));
            Ring(_shade, Slices + i, i, lantern, (radius, _dark.WithOpacity(0.92f)), (1600f, _dark.WithOpacity(0.92f)));
        }
    }

    private static void Ring(Strips strips, int index, int slice, Point center, (float Radius, Color Color) inside, (float Radius, Color Color) outside)
    {
        Vector2 from = Vector2.FromAngle(Angle.FromDegrees(slice * 360f / Slices), 1f);
        Vector2 to = Vector2.FromAngle(Angle.FromDegrees((slice + 1) * 360f / Slices), 1f);

        strips.Set(
            index,
            new Vertex(center + (from * outside.Radius), outside.Color),
            new Vertex(center + (to * outside.Radius), outside.Color),
            new Vertex(center + (to * inside.Radius), inside.Color),
            new Vertex(center + (from * inside.Radius), inside.Color));
    }
}
```

Draw it after the rest, since it covers everything. `(float Radius, Color Color)` is a
[tuple](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/value-tuples), two values that go together without a class.

A second ring, orange, gives its warmth to the light. Both ends have the same color, and only the opacity changes. With `Color.Transparent`, which is a
black that one cannot see, the light would turn gray at its edge.

The light follows the mouse. The [sine](maths.md) in `radius` makes it tremble like a flame.

## The whole pond

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(1280, 720)
{
    private readonly Night _night = new();

    private Flag _flag;
    private Texture _kosmos;
    private Point _lantern = new(860f, 340f);
    private Reflection _reflection;

    protected override void Initialize()
    {
        Background = Color.SteelBlue;

        Texture cloth = Assets.Load(Assets.Flag);
        cloth.PixelArt = true;

        _kosmos = Assets.Load(Assets.Kosmos);
        _kosmos.PixelArt = true;

        _flag = new Flag(cloth);
        _reflection = new Reflection(_kosmos);
    }

    protected override void Update(GameTime time)
    {
        float seconds = (float)time.Total;

        if (Mouse.InWindow)
            _lantern = Mouse.Position;

        _flag.Wave(seconds);
        _reflection.Ripple(seconds);
        _night.Light(_lantern, seconds);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        canvas.Fill(new Rect(0f, 440f, 1280f, 280f), new Color(24, 62, 104));

        canvas.Draw(_flag);
        canvas.Draw(_reflection);
        canvas.Draw(_kosmos, new RectI(0, 0, 96, 80), new Rect(740f, 240f, 240f, 200f));
        canvas.DrawLine(new Point(715f, 441f), new Point(975f, 441f), Color.White.WithOpacity(0.6f), 3f);

        canvas.Draw(_night);
        canvas.Fill(new Circle(_lantern, 9f), Color.LightYellow);
    }
}
```

</details>

## What else can you bend

The same `Strips` can make many other things.

- **The trail of a ship.** Keep its last 20 places. Put a strip between each one and the next, thinner and more invisible toward the end.
- **The light of a flashlight.** Keep only a few slices of the ring, in front of the player.
- **Jelly and grass.** Move the top of an image, and leave the bottom where it is.
- **A road that turns.** Each strip starts where the last one ends.

For a shape of one color, [`PolygonShape`](shapes.md) is shorter.

## Advanced

You can make a whole game without this part. Come back when you need it.

### How far can you go

This galaxy has 20,000 stars. Each one is a strip, and they are all in a single `DrawTriangles`.

![A galaxy with three arms, yellow in the middle and blue at the ends](../images/guides/galaxy.webp)

Here is the time of one picture in the browser, where your game is the slowest. You have [16 milliseconds](smooth.md#sixteen-milliseconds). The last
column is with [`RunAOTCompilation`](smooth.md#make-the-browser-faster-with-one-line).

| How the stars turn | Time | With AOT |
| :--- | ---: | ---: |
| Compute all the corners again in each picture | 14 ms | 1.9 ms |
| Compute them once, and turn everything with `Push` | 9 ms | 1.3 ms |
| One `canvas.Fill` for each star | 8.4 ms | 2.2 ms |

So when your triangles keep their form, compute them only once. This is what the galaxy does, in its constructor. And for a few squares, `Fill` is fast
enough and simpler.

```csharp
public sealed class Galaxy : IDrawable
{
    private const int Count = 20_000;

    private readonly Strips _stars = new(Count);

    public Galaxy()
    {
        for (int i = 0; i < Count; i++)
        {
            float far = MathF.Sqrt(Random.Shared.NextSingle());
            float arm = Random.Shared.Next(3) * 120f;
            float turn = arm + (far * 300f) + (Random.Shared.NextSingle() * 50f);

            Point place = Point.Zero + Vector2.FromAngle(Angle.FromDegrees(turn), far * 620f);
            float size = 1f + Random.Shared.NextSingle();
            Color color = Color.Lerp(Color.LightGoldenrodYellow, Color.DodgerBlue, far);

            _stars.Set(
                i,
                new Vertex(place + new Vector2(-size, -size), color),
                new Vertex(place + new Vector2(size, -size), color),
                new Vertex(place + new Vector2(size, size), color),
                new Vertex(place + new Vector2(-size, size), color));
        }
    }

    public Angle Rotation { get; set; }

    public void Draw(Canvas canvas)
    {
        Transform turn = Transform.CreateRotation(Rotation);
        Transform flatten = Transform.CreateScale(new Vector2(1f, 0.5f));
        Transform center = Transform.CreateTranslation(new Vector2(640f, 360f));

        // From right to left, so it turns first
        using (canvas.Push(center * flatten * turn))
            canvas.DrawTriangles(_stars.Vertices);
    }
}
```

`center * flatten * turn` applies [the three changes](transforms.md) from right to left.

### When you see the strips

- **The image has sharp angles.** Use more strips. 24 are enough for a flag, and more of them only take time.
- **A line shows between two strips.** Their corners must be at exactly the same place. Compute both with the same method and the same numbers, as `Corner`
  does here.
- **Khaos says that vertices leave a triangle unfinished.** The number of corners must be a multiple of three.
