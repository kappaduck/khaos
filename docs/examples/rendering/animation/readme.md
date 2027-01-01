# Animate an image

Kosmos swims across the pond, turns around and comes back. Its four pictures are in a single image.

<iframe src="/examples/rendering/animation/play/" title="Animate an image, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](animation.cs#animate)]

- **`Region`** chooses the part of the image to show. Each picture is 16 by 16, so they start at 0, 16, 32 and 48.
- **`time.Total * 6.0`** changes the picture 6 times per second, and `% 4` goes back to the first one after the fourth.
- **A negative `Scale`** turns Kosmos around, so one image is enough for both directions.

## Try this

- Change the picture 12 times per second, then 2.
- Make Kosmos swim faster, and change its pictures faster too.
- Stop on the first picture when Kosmos does not move.

## The whole game

Save this picture in the `assets` folder of your game, under the name `kosmos-swim.png`. It is shown larger here.

<p><img src="../../../images/guides/kosmos-swim.png" alt="Four small pictures of Kosmos, side by side" width="256" height="64" style="image-rendering: pixelated; margin-left: 0"></p>

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](animation.cs#game)]

[Show an image](../../../guides/sprites.md#animate-it) explains the sheet.
