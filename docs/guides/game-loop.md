# How a game runs

A game is a picture that changes all the time. Many times per second, it looks at what the player does, moves everything a little,
and draws again. One of these pictures is a *frame*, and what repeats is the *game loop*.

You never write that loop. Khaos runs it, and calls the methods of your game at the right time.

## The methods of your game

| Method | When Khaos calls it | What goes there |
| :--- | :--- | :--- |
| `Initialize` | Once, at the start | Load your images, and place everything |
| `OnEvent` | When something happens, such as a key that goes down | [React to it](events.md) once |
| `FixedUpdate` | 60 times per second | Move things, and apply the rules of your game |
| `Update` | Once per frame | Animate what only shows, such as a lamp that blinks |
| `Draw` | Once per frame, last | Draw the picture |
| `Shutdown` | Once, at the end | Save what you want to keep |

`Initialize` and `Shutdown` run once, and the others follow this order in each frame. Only `Draw` is required, so write the others when you need them.

## Move at the same speed everywhere

One computer shows 60 frames per second, and another shows 144. If your player moved a little in each frame, it would run twice as
fast on the second one.

So the rules of your game go in `FixedUpdate`, which always runs 60 times per second. Khaos calls it as often as it needs to.

```text
Screen        What Khaos calls
30 frames     FixedUpdate  FixedUpdate  Draw
60 frames     FixedUpdate  Draw  FixedUpdate  Draw
120 frames    FixedUpdate  Draw  Draw  FixedUpdate  Draw  Draw
```

On every line the game moves at the same speed. A faster screen only makes it smoother.

Here, a firefly crosses the night.

```csharp
public sealed class Night() : Game2D(1280, 720)
{
    private Point _firefly = new(0f, 360f);

    protected override void Initialize() => Background = Color.MidnightBlue;

    protected override void FixedUpdate(GameTime time)
        => _firefly += new Vector2(200f, 0f) * time.Delta;

    protected override void Draw(Canvas canvas, Frame frame)
        => canvas.Fill(new Circle(_firefly, 8f), Color.Gold);
}
```

`time.Delta` is how long the step lasts, in seconds. Multiply a speed by it, and the speed is in units per second. The firefly goes
200 units to the right each second.

> [!TIP]
> Not sure between `FixedUpdate` and `Update`? If it can change who wins, it goes in `FixedUpdate`.

## Make it smooth

On a screen with more than 60 frames per second, some frames are drawn between two steps. The firefly has not moved yet, so it
seems to go forward in small jumps.

Remember where it was, and draw it between the two places.

```csharp
public sealed class SmoothNight() : Game2D(1280, 720)
{
    private Point _firefly = new(0f, 360f);
    private Point _previous = new(0f, 360f);

    protected override void Initialize() => Background = Color.MidnightBlue;

    protected override void FixedUpdate(GameTime time)
    {
        _previous = _firefly;
        _firefly += new Vector2(200f, 0f) * time.Delta;
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        Point between = Point.Lerp(_previous, _firefly, frame.Alpha);
        canvas.Fill(new Circle(between, 8f), Color.Gold);
    }
}
```

`frame.Alpha` says how far the frame is between the last step, at 0, and the next one, at 1. `Point.Lerp` finds the point at that
distance. The ducks of [your first game](getting-started.md) do the same, in `Glide`.

## Animate what only shows

A light that pulses does not change who wins, so it does not need `FixedUpdate`. `frame.Time.Total` is the number of seconds
since the start, and it is enough to make the firefly glow.

```csharp
protected override void Draw(Canvas canvas, Frame frame)
{
    float glow = MathF.Sin((float)frame.Time.Total * 4f);
    canvas.Fill(new Circle(_firefly, 8f + (glow * 2f)), Color.Gold);
}
```

`MathF.Sin` goes up and down between -1 and 1, so the radius goes up and down between 6 and 10.

## Slow down time

`Clock` changes the speed of the whole game.

```csharp
Clock.Speed = 0.3f;                           // slow motion
Clock.Speed = 1f;                             // back to normal
Clock.Freeze(TimeSpan.FromSeconds(0.05));     // a sword lands
```

A short freeze makes a hit feel strong. [Brickfall](../../demo/Brickfall/readme.md) uses one when a brick breaks.

Some things must go on while the game is slow, such as a menu. Give them `time.Real`, which is the time without the clock.

```csharp
protected override void Update(GameTime time)
{
    _menu.Animate(time.Real.Delta);
}
```

## When nobody is watching

Your game pauses by itself when the player minimizes the window, or looks at another tab of the browser. When they come back, it goes
on from where it was. You have nothing to write.

## Close the game

Call `Exit`, and the game closes at the end of the frame.

```csharp
protected override void Update(GameTime time)
{
    if (Keyboard.WasPressed(Scancode.Escape))
        Exit();
}
```

When the player closes the window, Khaos calls `OnQuitRequested`, which calls `Exit`. Override it to ask a question first.

```csharp
protected override void OnQuitRequested() => _askBeforeQuitting = true;
```

The game then stays open until you call `Exit` yourself.

## Keep each frame short

At 60 frames per second, a frame has 16 milliseconds for everything. When one takes longer, the player sees a small stop.

- **Load in `Initialize`**, not while the player is playing.
- **Never make the game wait**, with `Thread.Sleep` or with `.Wait()` on a task. The window would freeze.
- **Create your objects once, and use them again.** A `new` list in each frame is thrown away right after, and .NET stops the
  game for a moment to clean up. `Point`, `Vector2`, `Color` and the other small values of Khaos are free, so create as many as you
  like.

[Keep your game smooth](smooth.md) shows how to find what is slow.

## Change the speed of the loop

You rarely need this. These settings go in `appsettings.json`.

```json
{
  "graphics": {
    "vsync": true,
    "maxFrameRate": 60
  },
  "loop": {
    "pauseWhenMinimized": false
  }
}
```

| Setting | What it does | When you say nothing |
| :--- | :--- | :--- |
| `graphics:vsync` | Shows a frame each time the screen refreshes, so the picture never tears | `true` |
| `graphics:maxFrameRate` | Draws at most this many frames per second, which saves the battery of a laptop | No limit |
| `loop:pauseWhenMinimized` | Pauses the game when nobody can see it | `true` |
| `loop:maxFrameTime` | The most time that one slow frame can count, in seconds. The game then does not rush to catch up | `0.25` |

A game that moves very fast can also ask for more than 60 steps per second. It changes how your game plays, so it goes in the code, in
each `Program.cs`.

```csharp
return KhaosApplication.CreateBuilder(args)
                       .ConfigureLoop(loop => loop.FixedRate = 120)
                       .Build<Game>()
                       .Run();
```

## Where to go next

[Draw](drawing.md) fills the picture, one shape at a time.
