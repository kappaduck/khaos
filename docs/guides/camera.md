# Follow the player

A level can be much larger than the screen. A camera shows a part of it, and moves with the player. On this page, Kosmos explores a lake of
3200 by 1800 units, through a window of 960 by 540.

![Kosmos swims across a large lake, and the view follows, while a small map shows where it is](../images/guides/lake.webp)

## Create a camera

```csharp
private static readonly Rect _lake = new(0f, 0f, 3200f, 1800f);

private readonly Camera2D _camera = new(new SizeI(960, 540)) { Bounds = _lake };
```

The camera takes the size of your game. `Bounds` is the size of the level, and the camera never shows what is past it.

## Look through it

Push the camera, and draw the level inside its braces, with the places of the level.

```csharp
protected override void Draw(Canvas canvas, Frame frame)
{
    using (canvas.Push(_camera))
    {
        foreach (Circle lily in _lilies)
            canvas.Fill(lily, Color.SeaGreen);

        canvas.Draw(_kosmos);
    }

    DrawMap(canvas);
}
```

What you draw after the closing brace does not move with the level. It is where a map, a score or a menu goes.

It is the same `Push` as for [the tank](transforms.md). A camera always comes first, so push the tank inside the camera and never the other way
around.

## Follow someone

`Center` is the point of the level in the middle of the screen. Give it the place of the player in each frame.

```csharp
protected override void Update(GameTime time) => _camera.Center = _kosmos.Position;
```

Near the edge of the lake, the camera stops and Kosmos goes on alone. This is what `Bounds` does.

## Click on the level

The mouse gives a place on the screen, and the level has moved under it. `ToWorld` gives the place of the level under the mouse.

```csharp
if (Mouse.WasPressed(MouseButton.Left, out Point click))
    _lilies.Add(new Circle(_camera.ToWorld(click), 30f));
```

`ToScreen` goes the other way, such as to draw a name over a player, outside the camera.

## Zoom and turn

```csharp
_camera.Zoom = 2f;                              // everything is twice as large
_camera.Zoom = 0.5f;                            // you see twice as far
_camera.Rotation = Angle.FromDegrees(5f);       // the view leans
```

Change them a little in each frame, and the view comes to life. This line rocks it like a boat.

```csharp
_camera.Rotation = Angle.FromDegrees(2f) * MathF.Sin((float)time.Total);
```

## Bring the view to life

So far, the view sticks to Kosmos. Here, it catches up, shakes with a splash, and steps back to show more of the lake.

![The view glides behind Kosmos, shakes when a white ring bursts around the duck, then steps back to show twice as much of the lake](../images/guides/lake-effects.webp)

### Catch up with the player

Keep the place that the view looks at in a field, and bring it a little closer to Kosmos each time.

```csharp
private Point _view;
```

```csharp
// In FixedUpdate, after Kosmos moves
float part = 1f - MathF.Exp(-5f * time.Delta);

_view = Point.Lerp(_view, _kosmos.Position, part);
_camera.Center = _view;
```

`Point.Lerp` gives a point between two others, and `part` is how far to go, from 0 to 1. The view is fast when Kosmos is far, and slows down
as it arrives. Write a larger number than 5 to catch up faster.

It replaces the line in `Update`. The camera and Kosmos now move at the same moment, so the duck does not tremble on the screen.

### Shake

A shake starts strong and fades. Keep its strength in a field, and set it to 1 when something big happens.

```csharp
if (Keyboard.WasPressed(Scancode.Space))
    _shake = 1f;
```

Then move the center by a little, in any direction.

```csharp
_shake = MathF.Max(0f, _shake - (2f * time.Delta));

Vector2 jolt = new(Random.Shared.NextSingle() - 0.5f, Random.Shared.NextSingle() - 0.5f);
_camera.Center = _view + (jolt * 50f * _shake);
```

It lasts half a second, and moves the view by 25 units at most to each side. Near the edge of the lake, `Bounds` still holds, so the shake
never shows what is past it.

> [!TIP]
> Some players feel sick when the screen shakes. Keep it short, and [let them turn it off](everyone.md#let-them-stop-the-shaking).

### Step back

Choose the zoom that you want, and go there in the same way.

```csharp
float zoom = Keyboard.IsDown(Scancode.Z) ? 0.5f : 1f;
_camera.Zoom = float.Lerp(_camera.Zoom, zoom, part);
```

It also works when Kosmos enters a cave, meets a boss or wins.

## Add a small map

The map in the corner is a second camera. It fills a small part of the screen, and looks at the whole lake.

```csharp
private readonly Camera2D _map = new(new Rect(780f, 20f, 160f, 90f)) { Center = _lake.Center, Zoom = 0.05f };
```

The lake is 3200 units wide and the map 160, which is 20 times less, so its zoom is 0.05. Put the code that draws the lake in a method, and call
it for each camera.

```csharp
private void DrawMap(Canvas canvas)
{
    canvas.Fill(_map.Viewport, Color.MidnightBlue);
    DrawLake(canvas, _map);

    using (canvas.Push(_map))
        canvas.Fill(new Circle(_kosmos.Position, 80f), Color.Gold);

    canvas.Draw(_map.Viewport, Color.White, 2f);
}
```

`Viewport` is the part of the screen that a camera fills. Kosmos is too small to see on the map, so a large gold circle takes its place.

## Two players, two views

A camera can also fill a part of the screen. Here, Kosmos has the left half and a friend has the right one.

![The screen is cut in two. Two ducks swim toward each other, and each half follows its own duck](../images/guides/two-players.webp)

Give each camera its half, as a rectangle of the screen.

```csharp
private readonly Camera2D _left = new(new Rect(0f, 0f, 480f, 540f)) { Bounds = _lake };
private readonly Camera2D _right = new(new Rect(480f, 0f, 480f, 540f)) { Bounds = _lake };
```

Each one follows its own player.

```csharp
// In Update
_left.Center = _kosmos.Position;
_right.Center = _friend.Position;
```

Write a method that draws the lake with both ducks, and call it once for each camera.

```csharp
private void DrawLake(Canvas canvas, Camera2D camera)
{
    using (canvas.Push(camera))
    {
        foreach (Circle lily in _lilies)
            canvas.Fill(lily, Color.SeaGreen);

        canvas.Draw(_kosmos);
        canvas.Draw(_friend);
    }
}
```

```csharp
protected override void Draw(Canvas canvas, Frame frame)
{
    DrawLake(canvas, _left);
    DrawLake(canvas, _right);

    canvas.DrawLine(new Point(480f, 0f), new Point(480f, 540f), Color.White, 4f);
}
```

It is the same lake, drawn twice. When the ducks are close, each player sees both of them. Nothing goes past its half, and the white line
comes last, on top of the two views.

Kosmos swims with <kbd>W</kbd>, <kbd>A</kbd>, <kbd>S</kbd> and <kbd>D</kbd>, and the friend with the arrows.

<details>
<summary>The whole <code>Game.cs</code> for two players</summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private static readonly Rect _lake = new(0f, 0f, 3200f, 1800f);

    private readonly Camera2D _left = new(new Rect(0f, 0f, 480f, 540f)) { Bounds = _lake };
    private readonly Camera2D _right = new(new Rect(480f, 0f, 480f, 540f)) { Bounds = _lake };
    private readonly List<Circle> _lilies = [];

    private Sprite _friend;
    private Sprite _kosmos;

    protected override void Initialize()
    {
        Background = Color.SteelBlue;

        Texture sheet = Assets.Load(Assets.KosmosSwim);
        sheet.PixelArt = true;

        _kosmos = CreateDuck(sheet, new Point(1200f, 900f), Color.White);
        _friend = CreateDuck(sheet, new Point(1900f, 900f), Color.Yellow);

        Random random = new(7);

        for (int i = 0; i < 120; i++)
        {
            Point place = new(random.Next(3200), random.Next(1800));
            _lilies.Add(new Circle(place, random.Next(18, 46)));
        }
    }

    protected override void FixedUpdate(GameTime time)
    {
        Swim(_kosmos, Scancode.A, Scancode.D, Scancode.W, Scancode.S, time.Delta);
        Swim(_friend, Scancode.Left, Scancode.Right, Scancode.Up, Scancode.Down, time.Delta);
    }

    protected override void Update(GameTime time)
    {
        int picture = (int)(time.Total * 6.0) % 4;

        _kosmos.Region = new RectI(picture * 16, 0, 16, 16);
        _friend.Region = new RectI(picture * 16, 0, 16, 16);

        _left.Center = _kosmos.Position;
        _right.Center = _friend.Position;
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        DrawLake(canvas, _left);
        DrawLake(canvas, _right);

        canvas.DrawLine(new Point(480f, 0f), new Point(480f, 540f), Color.White, 4f);
    }

    private static Sprite CreateDuck(Texture sheet, Point place, Color color)
    {
        return new Sprite(sheet, place, new RectI(0, 0, 16, 16))
        {
            Color = color,
            Origin = new Point(8f, 8f),
            Scale = new Vector2(5f, 5f)
        };
    }

    private void Swim(Sprite duck, Scancode left, Scancode right, Scancode up, Scancode down, float seconds)
    {
        Vector2 direction = Vector2.Zero;

        if (Keyboard.IsDown(left))
            direction += Vector2.Left;

        if (Keyboard.IsDown(right))
            direction += Vector2.Right;

        if (Keyboard.IsDown(up))
            direction += Vector2.Up;

        if (Keyboard.IsDown(down))
            direction += Vector2.Down;

        Point place = duck.Position + (direction.NormalizeOrZero() * 420f * seconds);
        duck.Position = place.Clamp(_lake);

        if (direction.X != 0f)
            duck.Scale = new Vector2(direction.X * 5f, 5f);
    }

    private void DrawLake(Canvas canvas, Camera2D camera)
    {
        using (canvas.Push(camera))
        {
            foreach (Circle lily in _lilies)
                canvas.Fill(lily, Color.SeaGreen);

            canvas.Draw(_kosmos);
            canvas.Draw(_friend);
        }
    }
}
```

</details>

## Draw only what shows

In a large level, most things are out of sight. `VisibleArea` is the part of the level that the camera shows, so you can skip the rest.

```csharp
Rect visible = _camera.VisibleArea;

foreach (Circle lily in _lilies)
{
    if (lily.Intersects(visible))
        canvas.Fill(lily, Color.SeaGreen);
}
```

You need it with thousands of things, not with a hundred.

## The whole lake

Swim with the arrows, and click to add a lily pad. <kbd>Space</kbd> makes a splash, and <kbd>Z</kbd> shows more of the lake. It uses the image
of [Kosmos](sprites.md#put-an-image-in-your-game).

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private static readonly Rect _lake = new(0f, 0f, 3200f, 1800f);

    private readonly Camera2D _camera = new(new SizeI(960, 540)) { Bounds = _lake };
    private readonly Camera2D _map = new(new Rect(780f, 20f, 160f, 90f)) { Center = _lake.Center, Zoom = 0.05f };
    private readonly List<Circle> _lilies = [];

    private Sprite _kosmos;
    private float _shake;
    private Circle _splash;
    private Point _view;

    protected override void Initialize()
    {
        Background = Color.SteelBlue;

        Texture sheet = Assets.Load(Assets.KosmosSwim);
        sheet.PixelArt = true;

        _kosmos = new Sprite(sheet, new Point(700f, 500f), new RectI(0, 0, 16, 16))
        {
            Origin = new Point(8f, 8f),
            Scale = new Vector2(5f, 5f)
        };

        _view = _kosmos.Position;

        Random random = new(7);

        for (int i = 0; i < 120; i++)
        {
            Point place = new(random.Next(3200), random.Next(1800));
            _lilies.Add(new Circle(place, random.Next(18, 46)));
        }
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

        Point place = _kosmos.Position + (direction.NormalizeOrZero() * 420f * time.Delta);
        _kosmos.Position = place.Clamp(_lake);

        if (direction.X != 0f)
            _kosmos.Scale = new Vector2(direction.X * 5f, 5f);

        if (Mouse.WasPressed(MouseButton.Left, out Point click))
            _lilies.Add(new Circle(_camera.ToWorld(click), 30f));

        if (Keyboard.WasPressed(Scancode.Space))
        {
            _shake = 1f;
            _splash = new Circle(_kosmos.Position, 40f);
        }

        _splash = _splash with { Radius = _splash.Radius + (600f * time.Delta) };

        MoveCamera(time.Delta);
    }

    protected override void Update(GameTime time)
    {
        int picture = (int)(time.Total * 6.0) % 4;
        _kosmos.Region = new RectI(picture * 16, 0, 16, 16);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        DrawLake(canvas, _camera);
        DrawMap(canvas);
    }

    private void DrawLake(Canvas canvas, Camera2D camera)
    {
        using (canvas.Push(camera))
        {
            foreach (Circle lily in _lilies)
                canvas.Fill(lily, Color.SeaGreen);

            if (_shake > 0f)
                canvas.Draw(_splash, Color.White.WithOpacity(_shake), 12f);

            canvas.Draw(_kosmos);
        }
    }

    private void DrawMap(Canvas canvas)
    {
        canvas.Fill(_map.Viewport, Color.MidnightBlue);
        DrawLake(canvas, _map);

        using (canvas.Push(_map))
            canvas.Fill(new Circle(_kosmos.Position, 80f), Color.Gold);

        canvas.Draw(_map.Viewport, Color.White, 2f);
    }

    private void MoveCamera(float seconds)
    {
        float part = 1f - MathF.Exp(-5f * seconds);
        float zoom = Keyboard.IsDown(Scancode.Z) ? 0.5f : 1f;

        _view = Point.Lerp(_view, _kosmos.Position, part);
        _shake = MathF.Max(0f, _shake - (2f * seconds));

        Vector2 jolt = new(Random.Shared.NextSingle() - 0.5f, Random.Shared.NextSingle() - 0.5f);

        _camera.Center = _view + (jolt * 50f * _shake);
        _camera.Zoom = float.Lerp(_camera.Zoom, zoom, part);
    }
}
```

</details>
