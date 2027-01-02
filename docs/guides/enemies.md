# Enemies that think

[When two things touch](touching.md#chase-the-player) has a frog that goes straight to Kosmos. It never rests and never gets lost, so it feels like a machine. On
this page, you make a heron that guards a pond. It walks, it sees you, it runs after you, it looks for you, and it gives up.

![Kosmos leaves its nest and swims behind a heron, which turns around and sees it. The heron turns red and runs after Kosmos, which hides in the reeds. The heron turns gold, looks around, then goes back to its walk](../images/guides/heron.webp)

The light in front of a heron is what it sees. Its color says what it thinks.

## Three states

A heron always does one thing, and this is its *state*. Each state has a few ways out.

![Walk goes to chase when it sees Kosmos. Chase goes to search when it loses Kosmos. Search goes back to chase when it sees Kosmos again, and to walk after 4 seconds](../images/guides/heron-states.svg)

Draw this on paper first. It takes two minutes, and the code then follows the arrows. Name the states with an
[`enum`](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/enum).

```csharp
public enum HeronState
{
    Walk,
    Chase,
    Search
}
```

```csharp
public HeronState State { get; private set; }
```

Now there are only two questions to answer, 60 times per second. What does it do, and when does it change its mind?

```csharp
public void Step(Point kosmos, bool hidden, float seconds)
{
    Think(kosmos, !hidden && Sees(kosmos), seconds);
    Act(seconds);
}
```

## What it does

Each state is a few lines in a [`switch`](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/selection-statements#the-switch-statement).

```csharp
private void Act(float seconds)
{
    switch (State)
    {
        case HeronState.Walk:
            MoveTo(_path[_next], 80f, seconds);

            if (Point.Distance(Position, _path[_next]) < 5f)
                _next = (_next + 1) % _path.Length;

            break;

        case HeronState.Chase:
            MoveTo(_lastSeen, 150f, seconds);
            break;

        case HeronState.Search:
            if (Point.Distance(Position, _lastSeen) < 5f)
                Rotation += Angle.FromDegrees(120f) * seconds;
            else
                MoveTo(_lastSeen, 110f, seconds);

            break;
    }
}
```

`_path` holds the places of its walk. When the heron is at one of them, `_next` goes to the next one, and the `%` brings it back to the first one after the last.

It runs to `_lastSeen`, the place where it saw Kosmos, and not to Kosmos. This is why you can trick it. When it gets there and finds nobody, it turns around and
looks.

`MoveTo` turns the heron little by little, so it takes a moment to look behind.

```csharp
private void MoveTo(Point target, float speed, float seconds)
{
    Angle wanted = (target - Position).Angle;

    Rotation = Rotation.MoveTowards(wanted, Angle.FromDegrees(240f) * seconds);
    Position = Position.MoveTowards(target, speed * seconds);
}
```

## What it sees

A heron does not see behind it. Kosmos must be near enough, and in front.

```csharp
private bool Sees(Point kosmos)
{
    Vector2 way = kosmos - Position;
    Angle turn = (way.Angle - Rotation).NormalizeSigned();

    return way.Length() < Sight && MathF.Abs(turn.Degrees) < 35f;
}
```

`way` goes from the heron to Kosmos. `turn` is how far the heron would have to turn to look at it, and `NormalizeSigned` gives the shorter side, such as -10 in
place of 350.

The game adds the reeds. Kosmos is hidden when it is in them, and the heron then sees nothing.

```csharp
private bool IsHidden()
{
    foreach (Circle reeds in _reeds)
    {
        if (reeds.Contains(_kosmos.Position))
            return true;
    }

    return false;
}
```

## When it changes its mind

These are the arrows of the drawing.

```csharp
private void Think(Point kosmos, bool seen, float seconds)
{
    if (seen)
    {
        State = HeronState.Chase;
        _lastSeen = kosmos;
        return;
    }

    switch (State)
    {
        case HeronState.Chase:
            State = HeronState.Search;
            _patience = 4f;
            break;

        case HeronState.Search:
            _patience -= seconds;

            if (_patience <= 0f)
                State = HeronState.Walk;

            break;
    }
}
```

Seeing Kosmos wins over everything, so it comes first. `_patience` is the time that is left before it gives up.

Without the search, the heron would forget Kosmos at once, and go back to its walk like a toy. Those 4 seconds make it look alive, and they make you hold your
breath in the reeds.

## Show what it thinks

```csharp
private Color Mood => State switch
{
    HeronState.Chase => Color.OrangeRed,
    HeronState.Search => Color.Gold,
    _ => Color.White
};
```

This color goes in its light, and in the dot above its head. The player knows when to run and when to wait, and a chase that they see coming is fair. It helps you
too. When a heron does something strange, its color tells you which part of the code to read.

## Several of them

Two herons that run after the same duck end up one on top of the other, and look like one. Ask each of them to keep away from the others.

```csharp
public void KeepAwayFrom(Heron other, float seconds)
{
    Vector2 away = Position - other.Position;

    if (away.Length() < 90f)
        Position += away.NormalizeOrZero() * 120f * seconds;
}
```

```csharp
// In FixedUpdate, after the step of each heron
foreach (Heron other in _herons)
{
    if (other != heron)
        heron.KeepAwayFrom(other, time.Delta);
}
```

They now come side by side, like a team. Nobody told them to be one.

## Make it fair

The same code makes an enemy that sleeps or one that terrifies. Only the numbers change, so play and try others.

| The number | Here | Larger, the player |
| :--- | :--- | :--- |
| How far it sees | 240 | Plans the way before moving |
| How wide it sees | 35 degrees on each side | Cannot pass beside it |
| How fast it runs | 150, and Kosmos 180 | Has no way out, if it is faster than Kosmos |
| How fast it turns | 240 degrees per second | Cannot go around it |
| How long it searches | 4 seconds | Waits longer in the reeds |

Keep it slower than the player, or give a place to hide. The best moment is when they escape by a feather.

## When there are more states

Add one when your enemy needs it, such as `Sleep`, `Eat` or `Flee`. A line in the `enum`, a `case` that says what it does, and the arrows that go in and out.

Around six states, or when each one has its own fields, the two `switch` get long. Give each state [its own class](growing.md#one-thing-one-class) then, with what
it does and when it ends. Before that, one file that you read from top to bottom is easier.

A heron has no image and never asks for the keyboard, so [a test](testing.md) can check that it gives up after 4 seconds.

## The whole pond

Swim with the arrows, take the berries, and hide in the reeds. It uses the image of [Kosmos](sprites.md#put-an-image-in-your-game), and `HeronState` from above.

<details>
<summary>The whole <code>Heron.cs</code></summary>

```csharp
public sealed class Heron : Transformable, IDrawable
{
    private const float Sight = 240f;

    private readonly Point[] _path;

    private Point _lastSeen;
    private int _next;
    private float _patience;

    public Heron(params Point[] path)
    {
        _path = path;
        Position = path[0];
    }

    public Circle Body => new(Position, 24f);

    public HeronState State { get; private set; }

    private Color Mood => State switch
    {
        HeronState.Chase => Color.OrangeRed,
        HeronState.Search => Color.Gold,
        _ => Color.White
    };

    public void Calm() => State = HeronState.Walk;

    public void Draw(Canvas canvas)
    {
        using (canvas.Push(Transform))
        {
            DrawSight(canvas);

            canvas.DrawLine(new Point(0f, 0f), new Point(38f, 0f), Color.LightSlateGray, 9f);
            canvas.DrawLine(new Point(38f, 0f), new Point(60f, 0f), Color.Orange, 5f);
            canvas.Fill(new Circle(new Point(0f, 0f), 22f), Color.LightSlateGray);
            canvas.Fill(new Circle(new Point(-10f, 0f), 14f), Color.DarkSlateGray);
            canvas.Fill(new Circle(new Point(38f, 0f), 9f), Color.WhiteSmoke);
        }

        canvas.Fill(new Circle(Position + new Vector2(0f, -46f), 8f), Mood);
    }

    public void KeepAwayFrom(Heron other, float seconds)
    {
        Vector2 away = Position - other.Position;

        if (away.Length() < 90f)
            Position += away.NormalizeOrZero() * 120f * seconds;
    }

    public void Step(Point kosmos, bool hidden, float seconds)
    {
        Think(kosmos, !hidden && Sees(kosmos), seconds);
        Act(seconds);
    }

    private void Act(float seconds)
    {
        switch (State)
        {
            case HeronState.Walk:
                MoveTo(_path[_next], 80f, seconds);

                if (Point.Distance(Position, _path[_next]) < 5f)
                    _next = (_next + 1) % _path.Length;

                break;

            case HeronState.Chase:
                MoveTo(_lastSeen, 150f, seconds);
                break;

            case HeronState.Search:
                if (Point.Distance(Position, _lastSeen) < 5f)
                    Rotation += Angle.FromDegrees(120f) * seconds;
                else
                    MoveTo(_lastSeen, 110f, seconds);

                break;
        }
    }

    private void DrawSight(Canvas canvas)
    {
        Color near = Mood.WithOpacity(0.4f);
        Color far = Mood.WithOpacity(0f);

        Vertex eye = new(new Point(0f, 0f), near);
        Vertex left = new(new Point(0f, 0f) + Vector2.FromAngle(Angle.FromDegrees(-35f), Sight), far);
        Vertex middle = new(new Point(Sight, 0f), far);
        Vertex right = new(new Point(0f, 0f) + Vector2.FromAngle(Angle.FromDegrees(35f), Sight), far);

        canvas.DrawTriangles(eye, left, middle, eye, middle, right);
    }

    private void MoveTo(Point target, float speed, float seconds)
    {
        Angle wanted = (target - Position).Angle;

        Rotation = Rotation.MoveTowards(wanted, Angle.FromDegrees(240f) * seconds);
        Position = Position.MoveTowards(target, speed * seconds);
    }

    private bool Sees(Point kosmos)
    {
        Vector2 way = kosmos - Position;
        Angle turn = (way.Angle - Rotation).NormalizeSigned();

        return way.Length() < Sight && MathF.Abs(turn.Degrees) < 35f;
    }

    private void Think(Point kosmos, bool seen, float seconds)
    {
        if (seen)
        {
            State = HeronState.Chase;
            _lastSeen = kosmos;
            return;
        }

        switch (State)
        {
            case HeronState.Chase:
                State = HeronState.Search;
                _patience = 4f;
                break;

            case HeronState.Search:
                _patience -= seconds;

                if (_patience <= 0f)
                    State = HeronState.Walk;

                break;
        }
    }
}
```

</details>

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(960, 540)
{
    private static readonly Point _nest = new(70f, 270f);

    private readonly List<Circle> _berries = [];

    private readonly Heron[] _herons =
    [
        new(new Point(330f, 90f), new Point(330f, 450f)),
        new(new Point(840f, 440f), new Point(560f, 440f), new Point(560f, 110f), new Point(840f, 110f))
    ];

    private readonly Circle[] _reeds = [new(new Point(210f, 400f), 52f), new(new Point(450f, 270f), 58f), new(new Point(700f, 270f), 52f)];

    private bool _hidden;
    private Sprite _kosmos;

    private Circle Body => new(_kosmos.Position, 24f);

    protected override void Initialize()
    {
        Background = Color.SteelBlue;

        Texture sheet = Assets.Load(Assets.KosmosSwim);
        sheet.PixelArt = true;

        _kosmos = new Sprite(sheet, _nest, new RectI(0, 0, 16, 16))
        {
            Origin = new Point(8f, 8f),
            Scale = new Vector2(4f, 4f)
        };

        foreach (Point place in (ReadOnlySpan<Point>)[new(450f, 90f), new(450f, 460f), new(700f, 90f), new(700f, 460f), new(900f, 270f)])
            _berries.Add(new Circle(place, 12f));
    }

    protected override void FixedUpdate(GameTime time)
    {
        Swim(time.Delta);
        _hidden = IsHidden();

        foreach (Heron heron in _herons)
        {
            heron.Step(_kosmos.Position, _hidden, time.Delta);

            foreach (Heron other in _herons)
            {
                if (other != heron)
                    heron.KeepAwayFrom(other, time.Delta);
            }

            if (heron.Body.Intersects(Body))
                GoHome();
        }

        _berries.RemoveAll(berry => berry.Intersects(Body));
    }

    protected override void Update(GameTime time)
    {
        int picture = (int)(time.Total * 6.0) % 4;
        _kosmos.Region = new RectI(picture * 16, 0, 16, 16);
        _kosmos.Color = Color.White.WithOpacity(_hidden ? 0.5f : 1f);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        canvas.Fill(new Circle(_nest, 44f), Color.SaddleBrown);
        canvas.Fill(new Circle(_nest, 32f), Color.Peru);

        foreach (Circle reeds in _reeds)
            canvas.Fill(reeds, Color.DarkOliveGreen);

        foreach (Circle berry in _berries)
            canvas.Fill(berry, Color.Crimson);

        canvas.Draw(_kosmos);

        foreach (Heron heron in _herons)
            canvas.Draw(heron);
    }

    private void GoHome()
    {
        _kosmos.Position = _nest;

        foreach (Heron heron in _herons)
            heron.Calm();
    }

    private bool IsHidden()
    {
        foreach (Circle reeds in _reeds)
        {
            if (reeds.Contains(_kosmos.Position))
                return true;
        }

        return false;
    }

    private void Swim(float seconds)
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

        _kosmos.Position = (_kosmos.Position + (direction.NormalizeOrZero() * 180f * seconds)).Clamp(Bounds.Grow(-30f));

        if (direction.X != 0f)
            _kosmos.Scale = new Vector2(direction.X * 4f, 4f);
    }
}
```

</details>
