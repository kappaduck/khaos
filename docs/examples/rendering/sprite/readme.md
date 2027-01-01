# Show an image

Kosmos rocks from side to side, and gets a little golden.

<iframe src="/examples/rendering/sprite/play/" title="Show an image, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](sprite.cs#load)]

- **`Assets.Load`** reads the image once, in `Initialize`. `Assets.Kosmos` is the file `assets/kosmos.png`.
- **`PixelArt`** keeps the pixels sharp when the image is drawn larger.
- **`Origin`** is the point of the image that goes on its place, and that it turns around. The image is 96 by 96, so this is its middle.

## Try this

- Remove `image.PixelArt = true;`, and look at the edges.
- Remove the `Origin`, and see what Kosmos turns around.
- Put your own image in `assets`, and show it. Your editor already knows its name.

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](sprite.cs#game)]

[Show an image](../../../guides/sprites.md) goes further.
