# Follow with a camera

Kosmos swims around a pond that is much larger than the picture. The camera follows, and the small map stays in its corner.

<iframe src="/examples/rendering/camera/play/" title="Follow with a camera, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](camera.cs#camera)]

- **`canvas.Push(_camera)`** draws what is between the braces with the places of the pond, and not those of the picture.
- **What comes after the brace** does not move. A map, a score or a menu goes there.
- **`_camera.Center`** is the place to look at, here the one of Kosmos. With `Bounds`, the camera stops at the edge of the pond.

## Try this

- Set `_camera.Zoom` to `0.5f`, then to `2f`.
- Remove `Bounds = _pond`, and wait until Kosmos is near an edge.
- Move `DrawMap(canvas);` inside the braces.

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](camera.cs#game)]

[Follow the player](../../../guides/camera.md) goes further, up to two players on one screen.
