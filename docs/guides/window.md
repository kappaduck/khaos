# Your game and its window

Your game is a photo, and the window is its frame. The player can take a larger frame, and the photo grows with it. Nothing more appears in the photo.

![A player makes a window larger, and the pond grows with it. Then the window gets wide and low, and dark bars fill its two sides](../images/guides/window.webp)

So there are two sizes, and they do not do the same thing.

## Two sizes

The **size of your game** is how much of the world one sees. You write it once, in `Game.cs`.

```csharp
public sealed class Game() : Game2D(320, 180)
```

The **size of the window** is how much room it takes on the screen. Here is the same code with two sizes of each.

![The same pond four times. In a larger window, Kosmos and its four leaves are larger. With a larger game, there are fifteen leaves, and Kosmos looks small](../images/guides/window-sizes.webp)

| You change | The player sees | In your code |
| :--- | :--- | :--- |
| The window, larger | The same thing, larger | Nothing moves |
| The window, wider or taller | The same thing, with [bars around it](scaling.md) | Nothing moves |
| The game, larger | More of the world, and everything looks smaller | The middle and the edges are at other places |

The window never changes the places of your game. With `Game2D(320, 180)`, the middle is at (160, 90) in a small window, in a large one and in fullscreen.
The mouse follows too, so `Mouse.Position` is (160, 90) when it points there.

## Choose the size of your game

Choose it early, since all your places depend on it.

- **1280 by 720** is a good start, and it has the shape of most screens.
- **320 by 180** is for [pixel art](scaling.md#sharp-pixel-art), with large pixels.

Write `Bounds` rather than the numbers, and your code still works if you change your mind.

```csharp
_kosmos.Position = Bounds.Center;
```

Kosmos is then right in the middle, as long as [its `Origin`](sprites.md#keep-it-as-a-sprite) is in the middle of its image.

The size stays the same while the game runs. To see more of the world for a moment, or to come closer, [move the camera back](camera.md).

## Choose the size of the window

When you say nothing, the window has the size of your game. 320 by 180 is tiny on a screen, so give it its own size in `appsettings.json`.

```json
{
  "window": {
    "width": 1280,
    "height": 720,
    "resizable": true
  }
}
```

Each unit of the game now takes four units of the window. With `resizable`, the player can also drag its edges.

Your game can change it too. Here, <kbd>F2</kbd> goes from 2 to 5 times the size of the game, then starts again.

```csharp
private int _times = 4;
```

```csharp
// In Update
if (Keyboard.WasPressed(Scancode.F2))
{
    _times = _times == 5 ? 2 : _times + 1;
    Window.Size = new SizeI(320 * _times, 180 * _times);
}
```

The system can make the window a little smaller than you ask, so that it fits the screen.

## Fullscreen

```csharp
// In Update
if (Keyboard.WasPressed(Scancode.F11))
    Window.Fullscreen = !Window.Fullscreen;
```

To open your game in fullscreen from the start, write `"fullscreen": true` under `window`.

## Change the rest

| Member | What it does |
| :--- | :--- |
| `Window.Title` | The text in the title bar |
| `Window.MinimumSize`, `MaximumSize` | How small and how large the player can make it |
| `Window.Resizable` | Whether the player can drag its edges |
| `Window.Borderless` | Takes away the title bar and the borders |
| `Window.Position` | Where it is on the screen |
| `Window.Maximize()`, `Minimize()`, `Restore()` | The same as the buttons of the title bar |

<xref:KappaDuck.Khaos.Windowing.Window> has the others. Use `Window` from `Initialize` on, since it is not open before.

For a score or a speed that changes all the time, write `Window.SetTitle($"Score {_score}")`. It makes no new text in memory.

To know when the player changes the window, [listen to its events](events.md). You rarely need to, since your game does not move.

## In the browser

There, the window is the page. The page decides how large it is, so `Window.Size`, its limits and its place do nothing. It also has its own fullscreen
button.

## Advanced

You can make a whole game without this part. Come back when you need it.

### Choose the screen

Some players have two screens. This key sends the game to the next one.

```csharp
private int _screen;
```

```csharp
// In Update
if (Keyboard.WasPressed(Scancode.F10))
{
    IReadOnlyList<Display> screens = Display.GetAll();

    _screen = (_screen + 1) % screens.Count;
    Window.Display = screens[_screen];
}
```

A `Display` is a screen, and it tells you about itself.

| Member | What it says | For example |
| :--- | :--- | :--- |
| `Name` | The model of the screen | `U28E590` |
| `Key` | The same, but never twice | `U28E590 #2` |
| `Size` | How large it is, in the units of the window | 1707 × 960 |
| `SizeInPixels` | How many pixels it has | 2560 × 1440 |
| `RefreshRate` | How many pictures per second | 144 |
| `UsableArea` | What the taskbar leaves free | |

`Window.Display` is the one where the game is now, and `Display.Primary` is the main one.

### Come back to the same screen

Someone who has two screens always plays on the same one. Next time, open the game there.

You cannot keep the number of the screen in the list, since the order changes when a screen is unplugged. `Name` is not enough either, because two screens of
the same model have the same name. This is why `Key` exists. Each screen has its own, and it is the same every day.

![Two screens of the same model. Both are named U28E590. The key of the left one is U28E590, and the key of the right one is U28E590 #2](../images/guides/display-key.svg)

Keep the key when the game closes, in [the place where you keep the high score](startup.md#keep-the-high-score-everywhere) for example. Then look for it when the
game starts.

```csharp
protected override void Initialize() => Window.Display = Display.Find(storage.ReadScreen()) ?? Display.Primary;

protected override void Shutdown() => storage.WriteScreen(Window.Display.Key);
```

Here, `storage` is a class of your own, which reads and writes a text. When that screen is not there today, `Display.Find` gives nothing, and
[`??`](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/null-coalescing-operator) takes the main one in its place.

A player can also choose it in `appsettings.json`, without any code. The game then opens there at once, and does not move after.

```json
{
  "window": {
    "display": "U28E590 #2"
  }
}
```

> [!NOTE]
> In the browser, and on Linux with Wayland, a game cannot move its own window, and `Window.CanMove` is `false`. On Wayland, a fullscreen game still opens on the
> screen that you ask for.

### Sharp screens

On some screens the pixels are so small that the system makes everything larger, to 150% or 200%. You have nothing to do. Your game keeps its
size on the screen, and Khaos uses the small pixels to draw it sharper.

`Window.SizeInPixels` gives the real pixels, if you ever need them.
