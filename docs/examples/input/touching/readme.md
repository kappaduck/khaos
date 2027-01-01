# When two things touch

Hold the left button on the pond, and Kosmos swims there. It eats the berries, and stops at the log.

> [!NOTE]
> This one needs a mouse, or a finger on a phone.

<iframe src="/examples/input/touching/play/?click" title="When two things touch, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](touching.cs#touching)]

- **`Body`** is a circle around Kosmos, a little smaller than the picture. The game compares circles and rectangles, and never the pixels.
- **`Intersects`** says whether two shapes touch.
- **`Swim` is called twice**, once for each direction, so Kosmos slides along the log and does not stick to it.

## Try this

- Show the shape, with `canvas.Draw(Body, Color.White, 2f);` at the end of `Draw`.
- Call `Swim(move)` only once, and push against the log.
- Make Kosmos a little larger with each berry, with its `Scale`.

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](touching.cs#game)]

[When two things touch](../../../guides/touching.md) goes further, with a frog that bites.
