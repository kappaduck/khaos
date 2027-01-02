# Draw shapes

A moon that breathes, a star that turns and a boat on the water. There is no image here.

<iframe src="/examples/rendering/shapes/play/" title="Draw shapes, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](shapes.cs#shapes)]

- **`PolygonShape`** takes its corners, one after the other, around the point that you put at (0, 0). It is also the point that it turns around.
- **The shapes are kept in fields.** Khaos prepares them once, and moving them costs almost nothing.
- **The hull and the sail** have the same (0, 0), so the same place and the same rotation keep them together.

## Try this

- Give the star seven branches.
- Add a flag at the top of the sail, with three corners.
- Put an image in the moon, with its `Texture`.

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](shapes.cs#game)]

[Make your own shapes](../../../guides/shapes.md) goes further.
