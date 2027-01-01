# Gamepads

On this page, up to four ducks fight on a large leaf, and push each other into the lake. Each player has a gamepad, which shakes at every hit.

![Four ducks arrive one by one on a round leaf, then run into each other, and some of them fall into the water](../images/guides/brawl.webp)

You need one gamepad to follow along, and friends to fight. To let one of them play with the keyboard, go on with [the actions](actions.md)
after this page.

## Four seats

Your game has four seats, numbered from 0 to 3. The first gamepad takes seat 0, the next one seat 1, and so on.

```csharp
Gamepad first = Gamepads[0];
Gamepad second = Gamepads[1];
```

A seat is always there, even when it is empty. Its sticks are then in the middle and no button is down, so you can read it without any check. To
know whether someone is there, ask `Connected`.

```csharp
if (Gamepads[seat].Connected)
    canvas.Draw(_ducks[seat]);
```

For a game with one player, take `Gamepads.FirstConnected`. Ask for it each time, since the player can change gamepads.

## A button is a place

The same button says A on an Xbox gamepad, B on a Nintendo one, and has a cross on a PlayStation one. So a button has the name of its place, such
as `South` for the one at the bottom.

![The four face buttons of three gamepads. The one at the bottom is red, and is A on Xbox, a cross on PlayStation and B on Nintendo](../images/guides/buttons.svg)

You ask the same questions as for [the keyboard](input.md#three-questions).

```csharp
if (pad.WasPressed(GamepadButton.South))
    _speed += pad.LeftStick.NormalizeOrZero() * 350f;
```

When you show the button on the screen, show what is printed on it. `GetLabel` tells you.

```csharp
Texture jump = pad.GetLabel(GamepadButton.South) switch
{
    GamepadButtonLabel.Cross => Assets.Load(Assets.Buttons.Cross),
    GamepadButtonLabel.B => Assets.Load(Assets.Buttons.B),
    _ => Assets.Load(Assets.Buttons.A)
};
```

The others are `East`, `West` and `North`, the four of the `DPad`, `LeftShoulder` and `RightShoulder` on top, and `Start` and `Back` in the center.

## Sticks and triggers

A stick is a move, from -1 to 1 in each direction. Multiply it by a speed, and you are done.

```csharp
_place += pad.LeftStick * 300f * time.Delta;
```

When the player pushes it halfway, the duck swims at half the speed. Down is positive, as on the screen.

A stick never comes back exactly to its middle. Khaos ignores the first 15% of the way, which is called the *dead zone*, so nothing moves by
itself.

A trigger goes from 0 to 1. Here, it makes the duck up to twice as strong.

```csharp
_speed += pad.LeftStick * (600f + (600f * pad.RightTrigger)) * seconds;
```

## Make it shake

```csharp
pad.Rumble(0.8f, 0.3f, TimeSpan.FromSeconds(0.2));
```

There are two motors in a gamepad. The first number is for the big one, which feels like a hit. The second one is for the small one, which feels like a
bee.

Some shakes change with the time.

| You write | It feels like |
| :--- | :--- |
| `RumbleEffect.Fade(1f, 0f, TimeSpan.FromSeconds(0.6))` | A fall, strong and then nothing |
| `RumbleEffect.Fade(0f, 1f, TimeSpan.FromSeconds(2))` | Something large that comes near |
| `RumbleEffect.Pulse(1f, TimeSpan.FromSeconds(0.1), 2)` | Two beats of a heart |

```csharp
pad.Rumble(RumbleEffect.Fade(1f, 0f, TimeSpan.FromSeconds(0.6)));
```

A new shake replaces the one before. In the fight, two ducks that push each other touch at each step, and each of these tiny hits would stop the big
one. So only a real hit shakes the gamepad.

```csharp
if (strength > 0.2f)
    pad.Rumble(strength, strength, TimeSpan.FromSeconds(0.2));
```

> [!TIP]
> Some players do not like it, and it can hurt some hands. Give them a choice, and put it in `pad.RumbleStrength`. At 0, nothing shakes.

## Give it a color

The gamepads of PlayStation have a light. Give it the color of the player, and everyone finds their duck.

```csharp
Gamepads[seat].SetLight(_colors[seat]);
```

On a gamepad without a light, nothing happens. You do not have to check.

## When a gamepad leaves

A battery dies in the middle of a fight. The buttons of that seat go up, and the duck stops or disappears, as you want. When your game has one
player, pause it.

```csharp
protected override void OnEvent(Event e)
{
    if (e is GamepadDisconnected)
        _paused = true;
}
```

`GamepadConnected` says that one has arrived. Both carry the `Seat`. [React to events](events.md) says more about them.

## In the browser

- **Press a button first.** The browser hides a gamepad until then, even when it was there before.
- **It may not shake.** It depends on the browser and on the gamepad, and `CanRumble` tells you.
- **The light keeps its color.** A page cannot change it.

## The whole fight

Swim with the left stick, rush with the bottom button, and press the right trigger to be stronger. It uses the image of
[Kosmos](sprites.md#put-an-image-in-your-game).

<details>
<summary>The whole <code>Duck.cs</code></summary>

```csharp
public sealed class Duck(Sprite sprite, Gamepad pad, Point start, Color color) : IDrawable
{
    private Point _place;
    private Vector2 _speed;

    public Circle Body => new(_place, 34f);

    public bool Playing => pad.Connected;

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
        pad.Rumble(RumbleEffect.Fade(1f, 0f, TimeSpan.FromSeconds(0.6)));
        Return();
    }

    public void Return()
    {
        _place = start;
        _speed = Vector2.Zero;
    }

    public void Swim(float seconds)
    {
        _speed += pad.LeftStick * (600f + (600f * pad.RightTrigger)) * seconds;

        if (pad.WasPressed(GamepadButton.South))
            _speed += pad.LeftStick.NormalizeOrZero() * 350f;

        _speed *= MathF.Exp(-2f * seconds);
        _place += _speed * seconds;
    }

    private void Push(Vector2 push)
    {
        float strength = push.Length() / 500f;

        _speed += push;

        if (strength > 0.2f)
            pad.Rumble(strength, strength, TimeSpan.FromSeconds(0.2));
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

        for (int seat = 0; seat < Gamepads.Count; seat++)
        {
            Point start = _leaf.Center + Vector2.FromAngle(Angle.FromDegrees(180f + (seat * 90f)), 150f);

            Duck duck = new(kosmos, Gamepads[seat], start, _colors[seat]);
            duck.Return();

            _ducks.Add(duck);
            Gamepads[seat].SetLight(_colors[seat]);
        }
    }

    protected override void FixedUpdate(GameTime time)
    {
        for (int i = 0; i < _ducks.Count; i++)
        {
            Duck duck = _ducks[i];

            if (!duck.Playing)
                continue;

            duck.Swim(time.Delta);

            for (int j = i + 1; j < _ducks.Count; j++)
            {
                if (_ducks[j].Playing)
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
            if (duck.Playing)
                canvas.Draw(duck);
        }
    }
}
```

</details>

## Advanced

You can make a whole game without this part. Come back when you need it.

### Change it for every gamepad

`appsettings.json` has the same settings for all the seats.

```json
{
  "input": {
    "gamepads": {
      "deadZone": 0.2,
      "rumbleStrength": 0.5
    }
  }
}
```

Make the dead zone larger for an old gamepad whose stick moves by itself. `pad.DeadZone` changes it for one player.

### Shake the triggers

A few gamepads, such as those of the Xbox One, have a motor in each trigger.

```csharp
pad.RumbleTriggers(0f, 1f, TimeSpan.FromSeconds(0.1));
```

It is good for a weapon or for the brake of a car. The others do nothing.

### A gamepad that Khaos does not know

Khaos knows the common ones. For a rare one, the players of the world share a [list](https://github.com/mdqinc/SDL_GameControllerDB) that says which
button is where. Save `gamecontrollerdb.txt` in your `assets` folder, and give its path.

```json
{
  "input": {
    "gamepads": {
      "mappingsPath": "assets/gamecontrollerdb.txt"
    }
  }
}
```

No code uses this file, so [keep it](assets.md#files-that-nothing-uses) with `[KeepAsset("assets/gamecontrollerdb.txt")]` in `Assets.cs`.
