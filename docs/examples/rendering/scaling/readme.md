# Fit every window

This harbor is drawn for 320 by 180, and shown much larger. The gold line is the edge of the game.

<iframe src="/examples/rendering/scaling/play/" title="Fit every window, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](scaling.cs#harbor)]

- **All the numbers are for 320 by 180**, the size of the game. The moon is at (262, 38) in a small window and on a large screen.
- **`Bounds`** is the whole game as a rectangle, so the gold line goes around it.
- **Khaos does the rest.** It makes the picture larger, and puts bars beside it when the window has another shape.

## Try this

- Drag the edges of the window, or go fullscreen.
- Write `Game2D(640, 360)`, and see how much room the harbor leaves.
- Put `"graphics": { "scaling": "stretch" }` in `appsettings.json`, then `"overscan"`.

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below. Then give it a larger window, in
`appsettings.json`.

```json
{
  "window": {
    "width": 960,
    "height": 540,
    "resizable": true
  }
}
```

[!code-csharp[](scaling.cs#game)]

[Your game and its window](../../../guides/window.md) and [Fit every window](../../../guides/scaling.md) explain both sizes.
