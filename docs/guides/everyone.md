# Let everyone play

Kosmos eats the red berries and avoids the green ones. Here are the same berries twice, as most people see them, and as someone who confuses red and green sees
them.

![Four pictures of falling berries. At the top, red and green ones, then the same picture where all of them are brown. At the bottom, the red ones have a white dot and the green ones a black cross, and one tells them apart in both pictures](../images/guides/everyone.webp)

At the top right, nobody can play this game. At the bottom, everybody can, and it took a few lines. About
[1 man in 12](https://www.nei.nih.gov/learn-about-eye-health/eye-conditions-and-diseases/color-blindness) sees some colors differently, so one of your friends may be
among them.

On this page, you open a small game to more people. Most of it also helps those who play on an old screen, in the sun, or tired after a long day.

## Never count on a color alone

Add something else that says the same thing, such as a shape, a drawing or a place.

```csharp
// In Draw of the berry
if (ripe)
{
    canvas.Fill(new Circle(middle + new Vector2(-7f, -7f), 6f), Color.White);
    return;
}

canvas.DrawLine(middle + new Vector2(-10f, -10f), middle + new Vector2(10f, 10f), Color.Black, 6f);
canvas.DrawLine(middle + new Vector2(10f, -10f), middle + new Vector2(-10f, 10f), Color.Black, 6f);
```

Do it for everyone, and not behind a switch in a menu. The player who needs it often does not know that a menu has it.

You can see your game with other eyes. Run it in Edge or Chrome, press <kbd>F12</kbd>, open the **Rendering** tab, and choose one of
[**Emulate vision deficiencies**](https://developer.chrome.com/docs/devtools/rendering/apply-effects). The pictures above were made this
way, with *deuteranopia*.

## Let them stop the shaking

When Kosmos eats a green berry, the picture shakes and turns red. [It feels good](hit.md), and it makes some players sick. Give them a switch.

![On the left, the picture is red and moved to the side, with a cross above Kosmos. On the right, nothing moves, and the cross is still there](../images/guides/calm.webp)

```csharp
_camera.Center = Bounds.Center + (_calm ? Vector2.Zero : Jolt() * _hurt);
```

```csharp
if (!_calm && _hurt > 0f)
    canvas.Fill(Bounds, Color.Crimson.WithOpacity(0.3f * _hurt));
```

Look at what stays. The cross above Kosmos is there in both, since it tells the player what happened. Take away the movement, and never the message.

> [!WARNING]
> Some flashes are dangerous, and a switch is not enough for them. Never make a large part of the picture flash more than
> [three times per second](https://www.w3.org/WAI/WCAG22/Understanding/three-flashes-or-below-threshold.html), even for an explosion.

## Let them take their time

The berries fall too fast for some hands and some eyes. `Clock` slows down the whole game with one line.

```csharp
if (Chosen(_slowButton, Scancode.Digit2))
{
    _slow = !_slow;
    Clock.Speed = _slow ? 0.6f : 1f;
}
```

It is not cheating. They play the same game, with the same berries, and they get to the end of it.

## Let them choose their keys

Someone plays with one hand, and someone else has a keyboard where your keys are far apart. Give [a name to what the player does](actions.md), and let them
[change the key](actions.md#let-the-player-change-a-key). A few choices of yours help too.

| Hard for some | Easier |
| :--- | :--- |
| Keep a key down for a long time | Press once to start, and once to stop |
| Press a key many times, quickly | Keep it down |
| Two keys at the same moment | One key, or one after the other |
| Only the keyboard | The mouse, a [finger](finger.md) or a [gamepad](gamepads.md) too |

## Put the switches where they see them

The two buttons are on the screen from the first second. The player finds them before the first shake, and not after. Each one has a drawing that changes, and a key.

```csharp
private bool Chosen(Rect button, Scancode key)
    => Keyboard.WasPressed(key) || (Mouse.WasPressed(MouseButton.Left, out Point click) && button.Contains(click));
```

Remember the choice for the next time, as you [keep the high score](high-score.md). Nobody wants to be sick once more to find the button again.

## Before you share it

| Try this | You find |
| :--- | :--- |
| Emulate a vision deficiency | What counts on a color alone |
| Move three steps away from the screen | What is too small |
| Play with one hand | The keys that are too far apart |
| Ask someone who does not play games | Everything else |

You do not have to do it all. A shape beside the color and a switch for the shaking take ten minutes, and some people can play your game only because of them.

To go further, the [Game accessibility guidelines](https://gameaccessibilityguidelines.com/basic/) are a list of short ideas, from the shortest to the longest to do, and
Microsoft has [a longer guide](https://learn.microsoft.com/gaming/accessibility/guidelines).

## The whole game

Swim with the arrows, and eat the red berries. <kbd>1</kbd> stops the shaking, and <kbd>2</kbd> slows down the game. It uses `kosmos.png`, which comes with a new game.

<details>
<summary>The whole <code>Berry.cs</code></summary>

```csharp
public sealed class Berry(Point place, bool ripe) : IDrawable
{
    public Circle Body { get; private set; } = new(place, 22f);

    public bool Ripe => ripe;

    public void Draw(Canvas canvas)
    {
        canvas.Fill(Body, ripe ? Color.Crimson : Color.ForestGreen);

        Point middle = Body.Center;

        if (ripe)
        {
            canvas.Fill(new Circle(middle + new Vector2(-7f, -7f), 6f), Color.White);
            return;
        }

        canvas.DrawLine(middle + new Vector2(-10f, -10f), middle + new Vector2(10f, 10f), Color.Black, 6f);
        canvas.DrawLine(middle + new Vector2(10f, -10f), middle + new Vector2(-10f, 10f), Color.Black, 6f);
    }

    public void Fall(float seconds) => Body = new Circle(Body.Center + new Vector2(0f, 220f * seconds), 22f);
}
```

</details>

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private static readonly Rect _calmButton = new(784f, 20f, 72f, 72f);
    private static readonly Rect _slowButton = new(868f, 20f, 72f, 72f);

    private readonly List<Berry> _berries = [];

    private bool _calm;
    private Camera2D _camera;
    private float _hurt;
    private Sprite _kosmos;
    private float _next;
    private int _score;
    private bool _slow;

    private Circle Mouth => new(_kosmos.Position, 42f);

    protected override void Initialize()
    {
        Background = Color.LightSteelBlue;

        _camera = new Camera2D(Bounds);
        _kosmos = new Sprite(Assets.Load(Assets.Kosmos), new Point(480f, 460f)) { Origin = new Point(48f, 48f) };
    }

    protected override void FixedUpdate(GameTime time)
    {
        Swim(time.Delta);
        Drop(time.Delta);

        foreach (Berry berry in _berries)
            berry.Fall(time.Delta);

        for (int i = _berries.Count - 1; i >= 0; i--)
        {
            Berry berry = _berries[i];

            if (berry.Body.Intersects(Mouth))
            {
                Eat(berry);
                _berries.RemoveAt(i);
            }
            else if (berry.Body.Center.Y > 580f)
            {
                _berries.RemoveAt(i);
            }
        }
    }

    protected override void Update(GameTime time)
    {
        if (Chosen(_calmButton, Scancode.Digit1))
            _calm = !_calm;

        if (Chosen(_slowButton, Scancode.Digit2))
        {
            _slow = !_slow;
            Clock.Speed = _slow ? 0.6f : 1f;
        }

        _hurt = MathF.Max(0f, _hurt - (2f * time.Delta));
        _camera.Center = Bounds.Center + (_calm ? Vector2.Zero : Jolt() * _hurt);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        using (canvas.Push(_camera))
        {
            canvas.Fill(new Rect(-50f, 480f, 1060f, 110f), Color.SteelBlue);

            foreach (Berry berry in _berries)
                canvas.Draw(berry);

            canvas.Draw(_kosmos);

            if (_hurt > 0f)
                DrawCross(canvas, _kosmos.Position + new Vector2(0f, -76f));
        }

        if (!_calm && _hurt > 0f)
            canvas.Fill(Bounds, Color.Crimson.WithOpacity(0.3f * _hurt));

        for (int i = 0; i < _score; i++)
            canvas.Fill(new Circle(new Point(30f + (i * 30f), 30f), 10f), Color.Crimson);

        DrawButtons(canvas);
    }

    private static void DrawCross(Canvas canvas, Point middle)
    {
        canvas.DrawLine(middle + new Vector2(-14f, -14f), middle + new Vector2(14f, 14f), Color.Black, 8f);
        canvas.DrawLine(middle + new Vector2(14f, -14f), middle + new Vector2(-14f, 14f), Color.Black, 8f);
    }

    private static Vector2 Jolt() => new((Random.Shared.NextSingle() - 0.5f) * 50f, (Random.Shared.NextSingle() - 0.5f) * 50f);

    private bool Chosen(Rect button, Scancode key)
        => Keyboard.WasPressed(key) || (Mouse.WasPressed(MouseButton.Left, out Point click) && button.Contains(click));

    private void DrawButtons(Canvas canvas)
    {
        canvas.Fill(_calmButton, Color.MidnightBlue);
        canvas.Fill(_slowButton, Color.MidnightBlue);

        // A wave that shakes, or a flat line
        float height = _calm ? 0f : 14f;

        for (int i = 0; i < 4; i++)
        {
            float side = i % 2 == 0 ? height : -height;
            canvas.DrawLine(new Point(798f + (i * 11f), 56f + side), new Point(809f + (i * 11f), 56f - side), Color.White, 5f);
        }

        // Two arrows, or one
        for (int i = 0; i < (_slow ? 1 : 2); i++)
        {
            float left = (_slow ? 894f : 882f) + (i * 22f);

            canvas.DrawTriangles(
                new Vertex(new Point(left, 40f), Color.White),
                new Vertex(new Point(left, 72f), Color.White),
                new Vertex(new Point(left + 22f, 56f), Color.White));
        }
    }

    private void Drop(float seconds)
    {
        _next -= seconds;

        if (_next > 0f)
            return;

        _berries.Add(new Berry(new Point(Random.Shared.Next(60, 900), -30f), Random.Shared.Next(2) == 0));
        _next = 0.7f;
    }

    private void Eat(Berry berry)
    {
        if (berry.Ripe)
        {
            _score++;
            return;
        }

        _score = Math.Max(0, _score - 1);
        _hurt = 1f;
    }

    private void Swim(float seconds)
    {
        float step = 0f;

        if (Keyboard.IsDown(Scancode.Left))
            step -= 420f * seconds;

        if (Keyboard.IsDown(Scancode.Right))
            step += 420f * seconds;

        _kosmos.Position = (_kosmos.Position + new Vector2(step, 0f)).Clamp(Bounds.Grow(-48f));
    }
}
```

</details>
