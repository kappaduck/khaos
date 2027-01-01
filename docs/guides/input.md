# Keyboard and mouse

On this page, you plant a garden on a lake. The keyboard makes Kosmos swim, the mouse aims, a click throws a seed, and the wheel chooses the
flower.

![Kosmos throws seeds that become water lilies. The cursor changes color with the flower, and a pale circle of water makes two lilies grow](../images/guides/garden.webp)

## Three questions

`Keyboard` and `Mouse` are always there in your game. You ask the same three questions to both.

| You ask | The answer is yes | Use it to |
| :--- | :--- | :--- |
| `IsDown` | All the time that the player holds it | Swim, water, aim |
| `WasPressed` | Once, when it goes down | Jump, throw, choose |
| `WasReleased` | Once, when it goes up | Let go of a bow |

```csharp
Keyboard.IsDown(Scancode.Space)
Mouse.WasPressed(MouseButton.Left)
```

## Swim with the keyboard

Each key adds a direction. Here, two keys do the same thing, so the player can use the letters or the arrows.

```csharp
Vector2 direction = Vector2.Zero;

if (Keyboard.IsDown(Scancode.A) || Keyboard.IsDown(Scancode.Left))
    direction += Vector2.Left;

if (Keyboard.IsDown(Scancode.D) || Keyboard.IsDown(Scancode.Right))
    direction += Vector2.Right;

// The same for up and down
```

Then move Kosmos that way, and faster with <kbd>Shift</kbd>.

```csharp
float speed = Keyboard.IsDown(Scancode.LeftShift) ? 500f : 250f;
_kosmos.Position += direction.NormalizeOrZero() * speed * time.Delta;
```

Right and down together make a longer arrow than right alone, so Kosmos would swim faster on a diagonal. `NormalizeOrZero` gives every
direction the same length. When the player holds left and right at once, they cancel each other, and Kosmos stays there.

## A key is a place

On a French keyboard, the letters <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> are not side by side. What matters is where the
fingers are, so a `Scancode` is the *place* of a key, and has the name that it has on a US keyboard.

![The same four keys are red on two keyboards. They say W, A, S and D on the US one, and Z, Q, S and D on the French one](../images/guides/keys.svg)

`Scancode.W` is the key above <kbd>S</kbd> for everybody. Your game works on both keyboards, and you have nothing to do.

Think of it when you write the controls on the screen. "Press W" is wrong for a French player, and the arrows are the same everywhere.

> [!TIP]
> Type `Scancode.` and your editor shows all the keys. The numbers above the letters are `Digit1` to `Digit0`, and those on the right are
> `Keypad1` to `Keypad0`.

## Aim with the mouse

`Mouse.Position` is where the mouse is, in the units of your game. Kosmos looks at it.

```csharp
_kosmos.Scale = new Vector2(Mouse.Position.X < _kosmos.Position.X ? -5f : 5f, 5f);
```

A click throws a seed. Ask for the place of the click at the same time.

```csharp
if (Mouse.WasPressed(MouseButton.Left, out Point click))
    _lilies.Add(new Lily(_kosmos.Position, click, _colors[_choice]));
```

The hand of the player goes on moving after the click. `click` is where it was at that moment, and `Mouse.Position` can already be further.

The right button waters as long as it is held, so it is `IsDown`.

```csharp
if (Mouse.IsDown(MouseButton.Right))
    lily.Water(new Circle(Mouse.Position, 60f), time.Delta);
```

## Turn the wheel

The wheel goes from one flower to the next, one notch at a time.

```csharp
_choice = Math.Clamp(_choice - Mouse.WheelNotches, 0, _colors.Length - 1);
```

`WheelNotches` is 0 most of the time. It is 1 when the player turns the wheel away, and -1 when they turn it back. `Math.Clamp` stops at the
first flower and at the last one.

A touchpad has no notches, and slides little by little. Khaos adds up these small moves until they make one. To zoom, you want them all, so
take `Wheel` instead.

```csharp
_camera.Zoom = Math.Clamp(_camera.Zoom + (0.1f * Mouse.Wheel.Y), 0.5f, 3f);
```

## Draw your own cursor

Hide the cursor of the system, and draw yours where the mouse is.

```csharp
// In Initialize
Mouse.CursorVisible = false;
```

```csharp
// Last in Draw
if (Mouse.InWindow)
    canvas.Draw(new Circle(Mouse.Position, 14f), _colors[_choice], 4f);
```

`InWindow` is `false` when the mouse leaves the window, and your cursor leaves with it.

## Where to ask

Ask in `FixedUpdate` when the answer changes the game, and in `Update` for the rest, such as a key that closes it. Each of them sees every press
once, even a very short one.

When the player goes to another window, Khaos lets go of all the keys. Nobody comes back to a duck that swims alone against a wall.

To learn about the window, or to catch any key, [listen to the events](events.md#ask-or-listen).

## In the browser

Your code is the same there. Three things are different for the player.

- **The game hears the keyboard after a click on it.** The button that starts it is enough.
- **A finger is a left click.** A game that only needs it works on a phone. There is no keyboard there, no wheel and no right button.
- **The browser keeps some keys for itself**, such as <kbd>Ctrl</kbd>+<kbd>N</kbd>. Choose <kbd>Shift</kbd> rather than
  <kbd>Ctrl</kbd> for a key that the player holds.

## The whole garden

Swim with the letters or the arrows, and click to throw a seed. The wheel or <kbd>1</kbd>, <kbd>2</kbd> and <kbd>3</kbd> choose the flower, and
the right button waters. It uses the image of [Kosmos](sprites.md#put-an-image-in-your-game).

<details>
<summary>The whole <code>Lily.cs</code></summary>

```csharp
public sealed class Lily(Point start, Point target, Color color) : IDrawable
{
    private Point _place = start;
    private float _size = 0.2f;

    public void Draw(Canvas canvas)
    {
        if (_place == target)
            canvas.Fill(new Circle(_place, 40f * _size), Color.SeaGreen);

        for (int i = 0; i < 6; i++)
        {
            Vector2 petal = Vector2.FromAngle(Angle.FromDegrees(i * 60f), 14f * _size);
            canvas.Fill(new Circle(_place + petal, 10f * _size), color);
        }

        canvas.Fill(new Circle(_place, 7f * _size), Color.Orange);
    }

    public void Grow(float seconds)
    {
        _place = _place.MoveTowards(target, 600f * seconds);

        if (_place == target && _size < 1f)
            _size += seconds;
    }

    public void Water(Circle water, float seconds)
    {
        if (water.Contains(_place))
            _size = MathF.Min(2f, _size + (2f * seconds));
    }
}
```

</details>

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private static readonly Color[] _colors = [Color.HotPink, Color.Gold, Color.White];

    private readonly List<Lily> _lilies = [];

    private int _choice;
    private Sprite _kosmos;

    protected override void Initialize()
    {
        Background = Color.SteelBlue;
        Mouse.CursorVisible = false;

        Texture sheet = Assets.Load(Assets.KosmosSwim);
        sheet.PixelArt = true;

        _kosmos = new Sprite(sheet, Bounds.Center, new RectI(0, 0, 16, 16))
        {
            Origin = new Point(8f, 8f),
            Scale = new Vector2(5f, 5f)
        };
    }

    protected override void FixedUpdate(GameTime time)
    {
        Swim(time.Delta);
        Choose();

        if (Mouse.WasPressed(MouseButton.Left, out Point click))
            _lilies.Add(new Lily(_kosmos.Position, click, _colors[_choice]));

        foreach (Lily lily in _lilies)
        {
            if (Mouse.IsDown(MouseButton.Right))
                lily.Water(new Circle(Mouse.Position, 60f), time.Delta);

            lily.Grow(time.Delta);
        }
    }

    protected override void Update(GameTime time)
    {
        int picture = (int)(time.Total * 6.0) % 4;
        _kosmos.Region = new RectI(picture * 16, 0, 16, 16);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Lily lily in _lilies)
            canvas.Draw(lily);

        canvas.Draw(_kosmos);

        for (int i = 0; i < _colors.Length; i++)
            canvas.Fill(new Circle(new Point(40f + (i * 50f), 500f), i == _choice ? 20f : 10f), _colors[i]);

        if (Mouse.InWindow)
            DrawCursor(canvas);
    }

    private void Swim(float seconds)
    {
        Vector2 direction = Vector2.Zero;

        if (Keyboard.IsDown(Scancode.A) || Keyboard.IsDown(Scancode.Left))
            direction += Vector2.Left;

        if (Keyboard.IsDown(Scancode.D) || Keyboard.IsDown(Scancode.Right))
            direction += Vector2.Right;

        if (Keyboard.IsDown(Scancode.W) || Keyboard.IsDown(Scancode.Up))
            direction += Vector2.Up;

        if (Keyboard.IsDown(Scancode.S) || Keyboard.IsDown(Scancode.Down))
            direction += Vector2.Down;

        float speed = Keyboard.IsDown(Scancode.LeftShift) ? 500f : 250f;
        Point place = _kosmos.Position + (direction.NormalizeOrZero() * speed * seconds);

        _kosmos.Position = place.Clamp(Bounds.Grow(-40f));
        _kosmos.Scale = new Vector2(Mouse.Position.X < place.X ? -5f : 5f, 5f);
    }

    private void Choose()
    {
        if (Keyboard.WasPressed(Scancode.Digit1))
            _choice = 0;

        if (Keyboard.WasPressed(Scancode.Digit2))
            _choice = 1;

        if (Keyboard.WasPressed(Scancode.Digit3))
            _choice = 2;

        _choice = Math.Clamp(_choice - Mouse.WheelNotches, 0, _colors.Length - 1);
    }

    private void DrawCursor(Canvas canvas)
    {
        if (Mouse.IsDown(MouseButton.Right))
            canvas.Fill(new Circle(Mouse.Position, 60f), Color.LightCyan.WithOpacity(0.4f));

        canvas.DrawLine(_kosmos.Position, Mouse.Position, Color.White.WithOpacity(0.3f), 2f);
        canvas.Draw(new Circle(Mouse.Position, 14f), _colors[_choice], 4f);
    }
}
```

</details>

## Advanced

You can make a whole game without this part. Come back when you need it.

### Turn without an edge

In some games, the mouse turns the player and points at nothing. The cursor would stop at the edge of the screen, so lock it.

```csharp
// In Initialize
Mouse.Locked = true;
```

```csharp
// In FixedUpdate
_aim += Angle.FromDegrees(0.2f) * Mouse.Delta.X;
```

The cursor disappears, and `Delta` is how far the mouse has moved. Set `Locked` to `false` when you open a menu. In the browser, the lock starts at
the next click, and <kbd>Esc</kbd> ends it.

### Ask from another class

`Keyboard` and `Mouse` belong to your game. When another class needs one, give it.

```csharp
public sealed class Swimmer(Keyboard keyboard)
{
    public Point Position { get; private set; }

    public void Swim(float seconds)
    {
        if (keyboard.IsDown(Scancode.D))
            Position += Vector2.Right * 250f * seconds;
    }
}
```

```csharp
// In Initialize
_swimmer = new Swimmer(Keyboard);
```

What is between the parentheses of the class is a
[primary constructor](https://learn.microsoft.com/dotnet/csharp/whats-new/tutorials/primary-constructors). It keeps the keyboard for the whole class.

### One name for several keys

When your game also listens to a gamepad, the list of keys becomes long. Give it a name, such as `Jump`, and ask for the name. The
[example of the actions](../examples/input/actions/readme.md) shows how.
