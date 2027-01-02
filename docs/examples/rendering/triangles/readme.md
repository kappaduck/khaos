# Blend colors with triangles

The sky goes from one color to another, and the water waves. Both are made of triangles.

<iframe src="/examples/rendering/triangles/play/" title="Blend colors with triangles, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](triangles.cs#rectangle)]

- **A `Vertex`** is a corner, with its place and its color. Between the corners, the colors blend by themselves.
- **Two triangles make a rectangle**, so each one takes six corners.
- **The water is 48 thin rectangles**, side by side. The top of each one goes up and down a little later than the one before.

## Try this

- Make a storm, with waves of 40 in place of 14.
- Write `Strips = 6`, and look at the water.
- Change the two colors of the sky while the time goes, as in [the background](../background/readme.md).

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](triangles.cs#game)]

[Bend an image, light the night](../../../guides/triangles.md) makes a flag, a reflection and a lantern the same way.
