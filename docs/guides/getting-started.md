# Your first game

By the end of this page, you have a small game that you made yourself. Ducks swim in a pond, you catch them with a click, and more
of them come back each time. It runs on your computer and in your browser, and you can send it to a friend.

![Ducks swim in a pond. Each one disappears with a click, and ten more come when the pond is empty](../images/guides/pond-catch.webp)

You need no experience with games. If you have not installed Khaos yet, [do it first](installation.md).

## Create the game

There are two ways, and they give you the same game. Take the terminal with any editor, or stay in Visual Studio if you use it.

### With the terminal

Open a terminal in the folder where you keep your projects, and run these three lines.

```bash
dotnet new khaos -o Pond
cd Pond
dotnet run --project Pond.Desktop
```

The first line creates a game named Pond, the second goes into its folder, and the third runs it.

### With Visual Studio

1. On the first screen, choose **Create a new project**. When a project is already open, it is in **File**, **New**, **Project**.
2. Search for `Khaos`, select **Khaos game**, and choose **Next**.

   ![The window Create a new project. Khaos is in the search box, and Khaos game is selected, with a small duck](../images/guides/vs-search.webp)

3. Write `Pond` as the name and choose a folder. Check **Place solution and project in the same directory**, and choose **Next**.

   ![The window Configure your new project, with the name Pond, the folder C:\Games, and the box checked](../images/guides/vs-name.webp)

4. Keep the options as they are, and choose **Create**.

   ![The window Additional information, with Platform on both, Empty game not checked, and the title Pond](../images/guides/vs-options.webp)

5. Press <kbd>F5</kbd> to run the game.

You can change the three options of the last window for your next game.

| Option | What it does |
| :--- | :--- |
| **Platform** | Where people play your game. It is `desktop` for Windows and Linux, `browser`, or `both` |
| **Empty game** | Starts with an empty window, without the ducks |
| **Game title** | The name that players see |

If you do not find **Khaos game**, choose **Clear all** beside the search, and search again. If it is still not there,
[install the template](installation.md#3-the-khaos-template), then close Visual Studio and open it again.

### Meet Kosmos

A window opens, with a duck in its pond. This is Kosmos. Click anywhere to add another duck, and press <kbd>Esc</kbd> when you have
enough of them.

## Look inside

Open `Pond.slnx` in your editor, then the file `Game.cs` in the project `Pond`. This is your game. Khaos calls each of its methods
at the right time.

| Method | When it runs | What it does here |
| :--- | :--- | :--- |
| `Initialize` | Once, at the start | Paints the pond, loads the image of the duck and adds the first one |
| `FixedUpdate` | 60 times per second, on every computer | Adds a duck when you click, and makes them all swim |
| `Update` | Once per frame | Closes the game with <kbd>Esc</kbd> |
| `Draw` | Once per frame, last | Draws every duck |

A *frame* is one picture on the screen. The rules of your game go in `FixedUpdate`, because it runs at the same speed
everywhere. A faster computer then shows a smoother game, not a faster one.

The other file, `Duck.cs`, is one duck. It knows where it is, how it swims, and how to turn back at the edge.

> [!TIP]
> In Visual Studio and Rider, choose `Pond.Desktop` next to the Run button. You can then press <kbd>F5</kbd> instead of using the
> terminal.

## Change something

In `Game.cs`, this line gives the pond its color.

```csharp
Background = new Color(0x12, 0x43, 0x3D);
```

Write a color by its name instead, and run the game again.

```csharp
Background = Color.MidnightBlue;
```

Now make the ducks faster. In `Duck.cs`, change `300f` to `600f`.

```csharp
private const float Speed = 600f;
```

A duck now swims 600 units per second. Your game is 1280 units wide, so a duck that goes straight crosses it in about two
seconds. The `f` says that the number can have decimals, as in `600.5f`.

> [!TIP]
> Run the game, then open `Pond/assets/kosmos.png` in a program that edits images. Paint a hat on the duck and save. The duck in
> your pond gets its hat while it swims.

## Catch a duck

So far you can only add ducks. Turn the pond into a game, where a click catches them.

First, a duck must know whether the mouse is on it. In `Duck.cs`, add this method above `Swim`.

```csharp
public bool IsUnder(Point point) => new Circle(_position, Half).Contains(point);
```

It puts an invisible circle around the duck, and checks whether the point is inside.

Then, in the `FixedUpdate` of `Game.cs`, find these two lines.

```csharp
if (Mouse.WasPressed(MouseButton.Left, out Point click))
    AddDuck(click);
```

Replace the second one.

```csharp
if (Mouse.WasPressed(MouseButton.Left, out Point click))
    _ducks.RemoveAll(duck => duck.IsUnder(click));
```

It removes every duck that is under the click. The part with the arrow, `=>`, is a small function that answers yes or no for one
duck. C# calls it a [lambda expression](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/lambda-expressions).

Run the game and catch Kosmos. The pond is now empty, which is a little sad.

## Bring more ducks

When the pond is empty, a new wave of ducks comes, larger than the last one. Your game has to remember which wave it is, so add
this line below `_kosmos`, at the top of `Game.cs`.

```csharp
private int _wave;
```

Then add this method at the end, below `AddDuck`.

```csharp
private void StartWave()
{
    _wave++;

    for (int i = 0; i < _wave * 5; i++)
        AddDuck(Bounds.Center);
}
```

The first wave has 5 ducks, the second has 10, the third has 15. They all start in the middle of the pond, and each one leaves in
its own direction.

It must run at two moments. In `Initialize`, replace `AddDuck(Bounds.Center);` with this line, for the first wave.

```csharp
StartWave();
```

In `FixedUpdate`, add these lines below the click, for the next ones.

```csharp
if (_ducks.Count == 0)
    StartWave();
```

Run it. You made a game!

<details>
<summary>The whole <code>Game.cs</code>, if something does not work</summary>

```csharp
namespace Pond;

// Click a duck to catch it. When the pond is empty, more ducks come.
public sealed class Game() : Game2D(1280, 720)
{
    private readonly List<Duck> _ducks = [];
    private Texture _kosmos;
    private int _wave;

    protected override void Initialize()
    {
        Background = Color.MidnightBlue;

        _kosmos = Assets.Load(Assets.Kosmos);
        _kosmos.PixelArt = true;

        StartWave();
    }

    protected override void FixedUpdate(GameTime time)
    {
        if (Mouse.WasPressed(MouseButton.Left, out Point click))
            _ducks.RemoveAll(duck => duck.IsUnder(click));

        if (_ducks.Count == 0)
            StartWave();

        if (Keyboard.WasPressed(Scancode.Space))
            AddDuck(Bounds.Center);

        foreach (Duck duck in _ducks)
            duck.Swim(Bounds, time.Delta);
    }

    protected override void Update(GameTime time)
    {
        if (Keyboard.WasPressed(Scancode.Escape))
            Exit();
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Duck duck in _ducks)
        {
            duck.Glide(frame.Alpha);
            canvas.Draw(duck);
        }
    }

    private void AddDuck(Point place) => _ducks.Add(new Duck(_kosmos, place));

    private void StartWave()
    {
        _wave++;

        for (int i = 0; i < _wave * 5; i++)
            AddDuck(Bounds.Center);
    }
}
```

</details>

## Play it in your browser

The same game runs in a browser, without any change. It needs the [tools for the browser](installation.md#4-the-tools-for-the-browser).

```bash
dotnet run --project Pond.Web
```

> [!NOTE]
> The first time can take a few minutes, because .NET prepares a version of itself for the browser. The next ones are much faster.

The terminal then prints an address that starts with `http://localhost`. Open it, and press **Play**. To stop, press
<kbd>Ctrl</kbd>+<kbd>C</kbd> in the terminal.

## Send it to a friend

This command makes the version that you share.

```bash
dotnet publish Pond.Web -c Release
```

Your game is the file `Pond.zip`, in `Pond.Web/bin/Release/net11.0/publish/`. On [itch.io](https://itch.io), create a project, choose
**HTML Game** as its kind, and upload the zip. Your friend opens the page and plays, on any computer.

[Publish your game](publishing.md) goes further, with a name, an icon, and a version to [download on Windows and Linux](desktop.md).

## Make it yours

Try one of these. Each one takes a few lines.

- Make each wave faster than the last one.
- Give every duck its own speed.
- Make the ducks smaller, so that they are harder to catch. The last line of `Swim`, in `Duck.cs`, sets their scale.
- Change the color of the pond at each wave.

Then, the [examples](../examples/readme.md) show one thing at a time, such as the keyboard, a gamepad or an image, with code to copy.
