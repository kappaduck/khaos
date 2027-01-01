# Keep your game smooth

Here is the same rain, twice. At the top, the game takes 280 milliseconds to make one picture, and you could count them. At the bottom, it takes 5. The
code differs by one line.

![Rain falls on lily pads, twice. At the top, it jumps and the graph is a wall of red bars. At the bottom, it flows and the bars are small and green](../images/guides/smooth.webp)

On this page, you put that graph in your own game, and you learn what makes it red.

## Sixteen milliseconds

At 60 pictures per second, your game has 16 milliseconds for each one. That is the white line in the graph. Under it, nobody sees anything. Over it,
the player feels that the game sticks.

It gets worse by itself. `FixedUpdate` must run 60 times per second, so when a picture is late, Khaos runs it again to catch up. If `FixedUpdate` is
what is slow, each picture then waits for several of them. This is how 20 milliseconds become 280.

## Measure first

What is slow is almost never what you think. Copy this class into your game.

```csharp
using System.Diagnostics;

public sealed class FrameGraph : IDrawable
{
    private readonly float[] _frames = new float[120];
    private readonly Stopwatch _watch = new();

    private int _next;

    public void Start() => _watch.Start();

    public void Stop() => _watch.Stop();

    public void EndFrame()
    {
        _frames[_next] = (float)_watch.Elapsed.TotalMilliseconds;
        _next = (_next + 1) % _frames.Length;

        _watch.Reset();
    }

    public void Draw(Canvas canvas)
    {
        canvas.Fill(new Rect(20f, 20f, 480f, 150f), Color.Black.WithOpacity(0.7f));

        for (int i = 0; i < _frames.Length; i++)
        {
            float time = _frames[(_next + i) % _frames.Length];
            float height = MathF.Min(time * 5f, 150f);

            canvas.Fill(new Rect(20f + (i * 4f), 170f - height, 3f, height), time > 16f ? Color.Tomato : Color.MediumSeaGreen);
        }

        // 16 milliseconds
        canvas.DrawLine(new Point(20f, 90f), new Point(500f, 90f), Color.White, 2f);
    }
}
```

Tell it when your code works, and draw it last.

```csharp
protected override void FixedUpdate(GameTime time)
{
    _graph.Start();
    // What your game does
    _graph.Stop();
}

protected override void Draw(Canvas canvas, Frame frame)
{
    _graph.Start();
    // What your game draws

    _graph.EndFrame();
    canvas.Draw(_graph);
}
```

Play until the graph turns red, and look at what has changed on the screen. Then remove half of your code, and see whether it is still red. In a few
tries, you have the line.

> [!IMPORTANT]
> Look at it **in the browser**, and in the game that you [publish](publishing.md). In the browser, the same code can take twenty times longer than on
> your computer.

## Ask fewer questions

In the rain, 2500 drops fall on 60 lily pads. To know which ones are wet, the first version asks each drop about each lily.

```csharp
foreach (Drop drop in _drops)
{
    foreach (Circle lily in _lilies)
    {
        if (lily.Contains(drop.Place))
            _splashes.Add(drop.Place);
    }
}
```

That is 2500 times 60, so 150,000 questions, 60 times per second. Each one is fast, and there are too many. A loop inside another is the first
thing to look for.

But a drop on the left can never touch a lily on the right. So cut the pond into 16 columns, and give each lily to its own.

```csharp
// In Initialize
for (int column = ColumnOf(lily.Bounds.Left); column <= ColumnOf(lily.Bounds.Right); column++)
    _columns[column].Add(lily);
```

Each drop now asks only the few lilies of its column.

```csharp
foreach (Circle lily in _columns[ColumnOf(drop.Place.X)])
```

This is the line that differs. The splashes are the same, and the graph is green.

With ten enemies, do not do any of this. Two loops are easier to read, and ten times ten is nothing.

## Use the same objects again

When you write `new` on a class or a list, .NET finds some memory for it. When you no longer use it, .NET has to clean up, and the game waits. In
a menu, nobody notices. In each picture, it adds up.

| In each picture | Do this |
| :--- | :--- |
| `new List<Drop>()` | Keep one list in a field, and call `Clear()` |
| `.Where(...)`, `.Select(...)`, `.ToList()` | A `foreach` with an `if` |
| `$"Score {score}"` | Make the text only when the score changes |
| `new Enemy()` for each enemy that comes back | Keep the dead ones in a list, and wake one up |

`Point`, `Vector2`, `Rect`, `Color` and the other small values of Khaos are not concerned. Create as many as you like. Khaos itself creates nothing in
each picture, and its tests check it.

## Do the slow things early

- **Load your images in `Initialize`.** An image that you load when the boss comes makes the boss come late.
- **Never make the game wait**, with `Thread.Sleep` or `.Wait()`. To wait for something slow, [send yourself an event](events.md#wait-for-something-slow).
- **Draw [only what shows](camera.md#draw-only-what-shows)** in a large level.

## What it costs

These are the times of one picture, with 4000 drops, measured on one computer. Yours are different, but the order stays.

| | On the computer | In the browser |
| :--- | ---: | ---: |
| Move the drops | 0.7 ms | 3 ms |
| Make all of them again, and sort them | 1 ms | 7.3 ms |
| Ask each one about 40 lilies | 0.9 ms | 20 ms |

## The whole rain

<details>
<summary>The whole <code>Drop.cs</code></summary>

```csharp
public sealed class Drop(Point place, float speed)
{
    public Point Place { get; private set; } = place;

    public void Fall(float seconds)
    {
        Point next = Place + new Vector2(0f, speed * seconds);
        Place = next.Y > 720f ? new Point(next.X, 0f) : next;
    }
}
```

</details>

<details>
<summary>The whole <code>Game.cs</code></summary>

```csharp
public sealed class Game() : Game2D(1280, 720)
{
    private readonly List<Circle>[] _columns = new List<Circle>[16];
    private readonly List<Drop> _drops = [];
    private readonly FrameGraph _graph = new();
    private readonly List<Circle> _lilies = [];
    private readonly List<Point> _splashes = [];

    protected override void Initialize()
    {
        Background = Color.MidnightBlue;

        for (int i = 0; i < _columns.Length; i++)
            _columns[i] = [];

        for (int i = 0; i < 2500; i++)
            _drops.Add(new Drop(new Point(Random.Shared.Next(1280), Random.Shared.Next(720)), Random.Shared.Next(300, 900)));

        for (int i = 0; i < 60; i++)
        {
            Circle lily = new(new Point(Random.Shared.Next(40, 1240), Random.Shared.Next(220, 680)), 30f);
            _lilies.Add(lily);

            for (int column = ColumnOf(lily.Bounds.Left); column <= ColumnOf(lily.Bounds.Right); column++)
                _columns[column].Add(lily);
        }
    }

    protected override void FixedUpdate(GameTime time)
    {
        _graph.Start();
        _splashes.Clear();

        foreach (Drop drop in _drops)
        {
            drop.Fall(time.Delta);

            foreach (Circle lily in _columns[ColumnOf(drop.Place.X)])
            {
                if (lily.Contains(drop.Place))
                    _splashes.Add(drop.Place);
            }
        }

        _graph.Stop();
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        _graph.Start();

        foreach (Circle lily in _lilies)
            canvas.Fill(lily, Color.SeaGreen);

        foreach (Drop drop in _drops)
            canvas.DrawLine(drop.Place, drop.Place + new Vector2(0f, 8f), Color.LightSkyBlue.WithOpacity(0.5f));

        foreach (Point splash in _splashes)
            canvas.Draw(new Circle(splash, 4f), Color.White);

        _graph.EndFrame();
        canvas.Draw(_graph);
    }

    private static int ColumnOf(float x) => Math.Clamp((int)(x / 80f), 0, 15);
}
```

</details>

## Advanced

You can make a whole game without this part. Come back when you need it.

### Make the browser faster with one line

In a browser, .NET reads your code while it runs, which is why it is slow. It can also translate it when you publish. Add this line to `Pond.Web.csproj`.

```xml
<PropertyGroup>
  <RunAOTCompilation>true</RunAOTCompilation>
</PropertyGroup>
```

In the rain, the 20 milliseconds became 2.3, and the 3 became 0.5. In return, the zip went from 3.6 MB to 7.2 MB, and it took 72 seconds to
publish. Do it only when your graph is still red. Microsoft explains
[what it changes](https://learn.microsoft.com/aspnet/core/blazor/webassembly-build-tools-and-aot).

### Know when .NET cleans up

`GC.CollectionCount(0)` counts how many times it happened. Write it [in the logs](logs.md) when it changes. If it changes while you play, something in
your pictures is thrown away.

```csharp
int cleanups = GC.CollectionCount(0);

if (cleanups != _cleanups)
    logger.LogDebug("Cleanup {Count}", cleanups);

_cleanups = cleanups;
```

### Find the slow line

When half of the code is not precise enough, a *profiler* tells you how long each method takes.
[Visual Studio](https://learn.microsoft.com/visualstudio/profiling/beginners-guide-to-performance-profiling) has one in the **Debug** menu, under
**Performance Profiler**. In a browser, press <kbd>F12</kbd> and open **Performance**.
