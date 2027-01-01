# Fit every window

Your game runs in a small window, on a large screen or in a web page on a phone. You draw it once, for one size, and Khaos makes it fit.

## Two sizes

```csharp
public sealed class Game() : Game2D(320, 180)
```

This is the **size of your game**. It never changes. The middle is always at (160, 90), and everything that you draw uses these units.

The **size of the window** is how large the player sees it. It can change at any time, and your code does not have to know.

The window opens at the size of your game. 320 by 180 is tiny on a screen, so give the window its own size, in `appsettings.json`.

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

## When the shape is different

A phone is taller than your game, and some screens are much wider. Khaos can do several things with the space that is left.

![The same game in a window that is too tall, with each of the five ways to fit it](../images/guides/scaling.webp)

| `scaling` | What the player sees | Take it for |
| :--- | :--- | :--- |
| `letterbox` | The whole game, as large as it can be, with bars around it | Most games. It is the default |
| `integerScale` | The whole game, exactly 2, 3 or 4 times larger, with bars around it | Pixel art |
| `overscan` | No bars, but two sides of the game are cut | A game where nothing important is near the edges |
| `stretch` | No bars, but the game looks too tall or too wide | Almost nothing |
| `disabled` | The game at its own size, with more space beside it in a larger window | A tool, such as a level editor |

Choose one in `appsettings.json`, with the color of the bars.

```json
{
  "graphics": {
    "scaling": "letterbox",
    "letterboxColor": "#0b2321"
  }
}
```

`Background` is the color behind your game, and `letterboxColor` is the one of the bars. Nothing that you draw can go on them.

## Sharp pixel art

For a game with large pixels, like the old ones, use these three together.

- **A small game**, such as `Game2D(320, 180)`.
- **`"scaling": "integerScale"`**, so that every pixel has the same size.
- **`"pixelArt": true`**, so that every pixel has a sharp edge.

```json
{
  "window": {
    "width": 1280,
    "height": 720
  },
  "graphics": {
    "scaling": "integerScale",
    "pixelArt": true
  }
}
```

## Fullscreen

```csharp
protected override void Update(GameTime time)
{
    if (Keyboard.WasPressed(Scancode.F11))
        Window.Fullscreen = !Window.Fullscreen;
}
```

To open your game in fullscreen from the start, write `"fullscreen": true` under `window`. In the browser, the page already has a fullscreen
button.

## The mouse follows

`Mouse.Position` is in the units of your game, whatever the window does. A click in the middle is at (160, 90), in a small window and in
fullscreen. On a bar, the position is outside the game, so it can be negative.

## Change the window while the game runs

| Member | What it does |
| :--- | :--- |
| `Window.Title` | The text in the title bar |
| `Window.Size` | How large it is |
| `Window.MinimumSize` | How small the player can make it |
| `Window.Resizable` | Whether the player can drag its edges |
| `Window.Maximize()`, `Minimize()`, `Restore()` | The same as the buttons of the title bar |
| `Window.Display` | The screen that it is on. Set it to move the window there |

<xref:KappaDuck.Khaos.Windowing.Window> has the rest. In the browser, the page decides the size of the game and its place, so most of these do
nothing there.

Use `Window` from `Initialize` on. Before that, the window is not open yet.

## Advanced

You can make a whole game without this part.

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

A `Display` is a screen, with its `Name`, its `Size` and its `RefreshRate`. To open the game on the same one each time, give its `Key` to
`display`, under `window`.

```json
{
  "window": {
    "display": "U28E590"
  }
}
```

If that screen is not there, the game opens on the main one. In the browser, and on Linux with Wayland, a game cannot move its own window, and
`Window.CanMove` is `false`.

### Sharp screens

On some screens the pixels are so small that the system makes everything larger, to 150% or 200%. You have nothing to do. Your game keeps its
size on the screen, and Khaos uses the small pixels to draw it sharper.

`Window.SizeInPixels` gives the real pixels, if you ever need them.
