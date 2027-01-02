# Fill the background

The sun comes up, the sky gets lighter, and the night comes back. It takes eight seconds.

<iframe src="/examples/rendering/background/play/" title="Fill the background, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](background.cs#day)]

- **`Background`** is the color behind all that you draw. Set it once in `Initialize`, or in each picture as here.
- **`Color.Lerp`** gives a color between two others. At 0 it is the first one, at 1 the second, and at 0.5 the middle.
- **`MathF.Sin`** goes up and down by itself. `MathF.Tau / 8f` makes one turn in eight seconds.

## Try this

- Make a day of three seconds.
- Give the sun another color when it is low, with a second `Color.Lerp`.
- Draw the pond before the sun, and see what changes.

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](background.cs#game)]

[Draw](../../../guides/drawing.md) explains the canvas and the colors.
