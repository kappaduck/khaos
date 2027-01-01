# Fit every window

Your game runs in a small window, on a large screen or in a web page on a phone. You draw it once, for one size, and Khaos makes it fit.

Your game has one size, and its window has another. [Your game and its window](window.md) explains both. This page is about what happens between them.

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

## The mouse follows

`Mouse.Position` is in the units of your game, whatever the window does. In a game of 320 by 180, a click in the
middle is at (160, 90), in a small window and in fullscreen. On a bar, the position is outside the game, so it can be negative.
