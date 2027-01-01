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

`FixedUpdate` and `Update` look alike. Think of two people who work for your game.

- **`FixedUpdate` is a metronome.** It beats 60 times per second on every computer, and your game takes one step on each beat.
- **`Update` and `Draw` are a photographer.** They take as many pictures as the screen can show. It is 30 on an old laptop, and 144 on a screen made for
  games.

Here is the same race on three computers, at 30, 60 and 144 pictures per second. On the left, Kosmos takes one step in `Update`. On the right, it takes one
in `FixedUpdate`.

![On the left, three Kosmos take one step per picture, and the one at 144 is gone long before the others. On the right, they take one step per beat and arrive together](../images/guides/metronome.webp)

On the left, more pictures make more steps, so Kosmos flees on the fast computer. On the right, the beat is the same everywhere, and so is the race. The
fast computer only shows it more smoothly.

| In one second | Steps, in `FixedUpdate` | Pictures, in `Update` and `Draw` |
| :--- | ---: | ---: |
| An old laptop | 60 | 30 |
| Most screens | 60 | 60 |
| A screen made for games | 60 | 144 |

So the old laptop takes two steps for each picture, and the fast screen takes several pictures of the same step. Khaos counts for you.

**What goes where?** Imagine that you delete your `Update`. If the game still plays the same, only less pretty, everything is in the right place. If a
player could now win or lose because of it, move that part to `FixedUpdate`.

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

`Clock` changes the speed of the metronome, so the whole game slows down, stops or runs.

```csharp
Clock.Speed = 0.3f;
```

[Play with time](time.md) makes slow motion, a pause and a hit that feels strong with it.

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

## 30, 60 or 144 pictures per second

Your game takes as many pictures as the screen can show. You can ask for fewer, in `appsettings.json`.

```json
{
  "graphics": {
    "maxFrameRate": 30
  }
}
```

Kosmos still swims at the same speed, since the metronome does not change. There are good reasons to choose 30.

- **More time for each picture.** At 30, the game has 33 milliseconds for each one, rather than 16. Large games choose it to show more.
- **A regular rhythm.** A steady 30 is nicer to look at than a 60 that falls to 40 in each fight.
- **The battery**, and the noise of the fan, on a laptop.

To compare them without changing the file, write it after the command.

```bash
dotnet run --project Pond.Desktop -- --graphics:maxFrameRate 30
```

Khaos reads this number when the game starts. A player can change it in the `appsettings.json` beside your game, then start it again. In a browser, the
limit is only approximate.

These settings are about the loop too.

| Setting | What it does | When you say nothing |
| :--- | :--- | :--- |
| `graphics:vsync` | Waits for the screen before each picture, so it never shows half of two pictures | `true` |
| `graphics:maxFrameRate` | Takes at most this many pictures per second | `0`, no limit |
| `loop:pauseWhenMinimized` | Pauses the game when nobody can see it | `true` |
| `loop:maxFrameTime` | The most time that one slow picture can count, in seconds. The game then does not rush to catch up | `0.25` |

## Advanced

You can make a whole game without this part. Come back when you need it.

### Change the metronome

A game that moves very fast can ask for more than 60 steps per second. It changes how your game plays, and the player must not touch it, so it goes in the
code, in each `Program.cs`.

```csharp
return KhaosApplication.CreateBuilder(args)
                       .ConfigureLoop(loop => loop.FixedRate = 120)
                       .Build<Game>()
                       .Run();
```

Each step is then shorter, and `time.Delta` with it. All that you multiply by `time.Delta` keeps its speed.

## Where to go next

[Play with time](time.md) slows your game down and pauses it. [Draw](drawing.md) fills the picture, one shape at a time.
