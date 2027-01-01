# One name for every key

Your game listens to the keyboard. Then a friend comes with a gamepad, another one wants the arrows, and each `if` becomes longer. An *action* is
the way out. You name what the player does, such as `Rush`, and your game never asks again which key it was.

Here is [the fight of the ducks](gamepads.md) again. Now one of them plays with the keyboard, and the corners show the actions of each player.

![A duck on the keyboard fights ducks on gamepads. In the corners, a dot shows where each player swims, a light when they rush, and a bar their force](../images/guides/actions.webp)

## Name what the player does

Write the list in a new file, `Controls.cs`. Each name comes with the keys and the buttons that it starts with.

```csharp
[InputActions]
internal enum Controls
{
    [Stick(Scancode.A, Scancode.D, Scancode.W, Scancode.S)]
    [Stick(Scancode.Left, Scancode.Right, Scancode.Up, Scancode.Down)]
    [Stick(GamepadStick.Left)]
    Swim,

    [Button(Scancode.Space, GamepadButton.South)]
    Rush,

    [Axis(Scancode.LeftShift)]
    [Axis(GamepadAxis.RightTrigger)]
    Force
}
```

Then type `Actions.` in your game, and your editor shows `Swim`, `Rush` and `Force`.

```csharp
if (Actions.Rush.WasPressed)
    _speed += Actions.Swim.Value * 350f;
```

Space and the bottom button do the same thing, and this code does not change when you add a third one.

## Three kinds of actions

| Kind | What it gives | Take it for |
| :--- | :--- | :--- |
| `[Button]` | `IsDown`, `WasPressed` and `WasReleased` | Jump, shoot, open a door |
| `[Axis]` | `Value`, a number from -1 to 1 | Steer, accelerate, zoom |
| `[Stick]` | `Value`, a direction with a length of 1 at most | Walk, swim, aim |

For a `[Stick]`, give the keys in this order, left, right, up, down. For an `[Axis]` with two keys, the first one goes to -1 and the second one to 1. With
one key or a trigger, it goes from 0 to 1.

When the player holds several at once, the one that goes the furthest wins. Nobody swims faster with the keyboard and the stick together, or on a
diagonal.

The mouse works too, with `[Button(MouseButton.Left)]` or `[Button(MouseWheel.Up)]`.

## Play together

`Actions` listens to everybody. It is what you want when one person plays, and any gamepad works.

When several people play, ask each one. `Players` has four of them, and each has their own actions and their own gamepad.

```csharp
foreach (PlayerInput player in Players)
{
    if (player.Connected && player.Actions.Rush.WasPressed)
        player.Gamepad.Rumble(0.3f, 0.3f, TimeSpan.FromSeconds(0.1));
}
```

`Connected` says whether this player has something to play with.

| Player | Plays with |
| :--- | :--- |
| `Players[0]` | The first gamepad, **and** the keyboard with the mouse |
| `Players[1]` to `Players[3]` | The gamepad of their seat |

With one gamepad and one keyboard, two people would move the same duck. So the fight gives the keyboard to the last player.

```csharp
// In Initialize
Players[3].TakeKeyboard();
```

## Press any key to start

```csharp
if (Actions.AnyPressed)
    Start();
```

It counts every key and every button, even those without an action. Ask it to each player, and you know who wants to join.

## Let the player change a key

Somebody has always rushed with <kbd>E</kbd>, and somebody else has only one hand free. Wait for the next key, and give it to the action.

```csharp
protected override void OnEvent(Event e)
{
    if (_choosing && e is KeyPressed pressed)
    {
        Actions.Rush.Rebind(pressed.Code, GamepadButton.South);
        _choosing = false;
    }
}
```

`Rebind` replaces all the keys, so the sample gives the button of the gamepad again. `ResetBindings` goes back to those of the start. It lasts until
the game closes.

The keys can also be in `appsettings.json`, which the player can open and change.

```json
{
  "input": {
    "actions": {
      "Rush": [ "Key.E", "Gamepad.South" ],
      "Swim": [ "Key.Left Key.Right Key.Up Key.Down", "Stick.Left" ]
    }
  }
}
```

The names are those of your code, after `Key`, `Mouse`, `Wheel`, `Gamepad`, `Axis` or `Stick`. When one of them has a mistake, the game keeps the
keys that it had, and the logs say why.

## The whole fight

Swim with the letters or the arrows, rush with <kbd>Space</kbd>, and hold <kbd>Shift</kbd> to be stronger. A gamepad uses its left stick, its bottom
button and its right trigger. It uses the image of [Kosmos](sprites.md#put-an-image-in-your-game).

<details>
<summary>The whole <code>Controls.cs</code></summary>

```csharp
[InputActions]
internal enum Controls
{
    [Stick(Scancode.A, Scancode.D, Scancode.W, Scancode.S)]
    [Stick(Scancode.Left, Scancode.Right, Scancode.Up, Scancode.Down)]
    [Stick(GamepadStick.Left)]
    Swim,

    [Button(Scancode.Space, GamepadButton.South)]
    Rush,

    [Axis(Scancode.LeftShift)]
    [Axis(GamepadAxis.RightTrigger)]
    Force
}
```

</details>

<details>
<summary>The whole <code>Duck.cs</code></summary>

```csharp
public sealed class Duck(Sprite sprite, PlayerInput player, Point start, Color color) : IDrawable
{
    private Point _place;
    private Vector2 _speed;

    public Circle Body => new(_place, 34f);

    public Color Color => color;

    public PlayerInput Player => player;

    public void Bump(Duck other)
    {
        if (!Body.Intersects(other.Body))
            return;

        Vector2 way = (other._place - _place).NormalizeOrZero();
        float force = Vector2.Dot(_speed - other._speed, way);

        if (force <= 0f)
            return;

        Push(way * -force);
        other.Push(way * force);
    }

    public void Draw(Canvas canvas)
    {
        canvas.Fill(Body, color);

        sprite.Position = _place;
        canvas.Draw(sprite);
    }

    public void Fall()
    {
        player.Gamepad.Rumble(RumbleEffect.Fade(1f, 0f, TimeSpan.FromSeconds(0.6)));
        Return();
    }

    public void Return()
    {
        _place = start;
        _speed = Vector2.Zero;
    }

    public void Swim(float seconds)
    {
        InputActions actions = player.Actions;

        _speed += actions.Swim.Value * (600f + (600f * actions.Force.Value)) * seconds;

        if (actions.Rush.WasPressed)
            _speed += actions.Swim.Value.NormalizeOrZero() * 350f;

        _speed *= MathF.Exp(-2f * seconds);
        _place += _speed * seconds;
    }

    private void Push(Vector2 push)
    {
        float strength = push.Length() / 500f;

        _speed += push;

        if (strength > 0.2f)
            player.Gamepad.Rumble(strength, strength, TimeSpan.FromSeconds(0.2));
    }
}
```

</details>

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private static readonly Color[] _colors = [Color.Crimson, Color.RoyalBlue, Color.Gold, Color.MediumOrchid];
    private static readonly Point[] _corners = [new(60f, 70f), new(800f, 70f), new(60f, 470f), new(800f, 470f)];
    private static readonly Circle _leaf = new(new Point(480f, 270f), 240f);

    private readonly List<Duck> _ducks = [];

    protected override void Initialize()
    {
        Background = Color.SteelBlue;

        Texture sheet = Assets.Load(Assets.KosmosSwim);
        sheet.PixelArt = true;

        Sprite kosmos = new(sheet, Point.Zero, new RectI(0, 0, 16, 16))
        {
            Origin = new Point(8f, 8f),
            Scale = new Vector2(4f, 4f)
        };

        Players[3].TakeKeyboard();

        foreach (PlayerInput player in Players)
        {
            Point start = _leaf.Center + Vector2.FromAngle(Angle.FromDegrees(180f + (player.Seat * 90f)), 150f);

            Duck duck = new(kosmos, player, start, _colors[player.Seat]);
            duck.Return();

            _ducks.Add(duck);
            player.Gamepad.SetLight(duck.Color);
        }
    }

    protected override void FixedUpdate(GameTime time)
    {
        for (int i = 0; i < _ducks.Count; i++)
        {
            Duck duck = _ducks[i];

            if (!duck.Player.Connected)
                continue;

            duck.Swim(time.Delta);

            for (int j = i + 1; j < _ducks.Count; j++)
            {
                if (_ducks[j].Player.Connected)
                    duck.Bump(_ducks[j]);
            }

            if (!_leaf.Contains(duck.Body.Center))
                duck.Fall();
        }
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        canvas.Fill(_leaf, Color.SeaGreen);
        canvas.Draw(_leaf, Color.DarkGreen, 8f);

        foreach (Duck duck in _ducks)
        {
            if (!duck.Player.Connected)
                continue;

            canvas.Draw(duck);
            DrawActions(canvas, duck);
        }
    }

    private static void DrawActions(Canvas canvas, Duck duck)
    {
        Point corner = _corners[duck.Player.Seat];
        InputActions actions = duck.Player.Actions;

        // Swim, a direction
        canvas.Draw(new Circle(corner, 40f), Color.White, 3f);
        canvas.Fill(new Circle(corner + (actions.Swim.Value * 28f), 12f), duck.Color);

        // Rush, down or up
        Circle rush = new(corner + new Vector2(70f, 0f), 18f);
        canvas.Fill(rush, actions.Rush.IsDown ? duck.Color : Color.Transparent);
        canvas.Draw(rush, Color.White, 3f);

        // Force, from 0 to 1
        float height = 80f * actions.Force.Value;
        canvas.Fill(new Rect(corner.X + 102f, corner.Y + 40f - height, 16f, height), duck.Color);
        canvas.Draw(new Rect(corner.X + 102f, corner.Y - 40f, 16f, 80f), Color.White, 3f);
    }
}
```

</details>

## Advanced

You can make a whole game without this part. Come back when you need it.

### Hold longer, go further

`HeldFor` is how long the player has held a button, in seconds. It is still there when they let go, so you know how strong the shot is.

```csharp
if (Actions.Shoot.WasReleased)
    Shoot(MathF.Min(Actions.Shoot.HeldFor, 1f));
```

### Move by one square

In a game on [a grid](maths.md#use-a-grid), one push is one square. `Step` gives it once, and `StepEvery` gives more while the player holds the direction.

```csharp
_cell += Actions.Move.Step;
_cell += Actions.Move.StepEvery(TimeSpan.FromSeconds(0.15));
```

Write one of the two lines, in `FixedUpdate`.

### Use them in another class

Give it the actions of one player, and the class works for everybody. The duck of this page takes a whole `PlayerInput`, since it also shakes the
gamepad.

```csharp
public sealed class Boat(InputActions actions)
{
    public void Sail(float seconds) => Place += actions.Swim.Value * 200f * seconds;

    public Point Place { get; private set; }
}
```

```csharp
// For one person, then for the second player of a game for several
Boat alone = new(Actions);
Boat second = new(Players[1].Actions);
```
