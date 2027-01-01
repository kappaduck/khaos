# Play with the mouse

Kosmos looks at the mouse. A click grows a lily, the right button removes it, and the wheel changes the size of the next one.

> [!NOTE]
> This one needs a mouse. On a phone, a finger is the left button, so you can only grow lilies.

<iframe src="/examples/input/mouse/play/?click" title="Play with the mouse, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](mouse.cs#mouse)]

- **`WasPressed` with `out`** gives the place of the click at that moment. The mouse can already be further.
- **`Mouse.Position`** is in the units of your game, in a small window and in fullscreen.
- **`Mouse.Wheel.Y`** is how much the wheel turned since the last picture, and 0 when it did not.

## Try this

- Let the player paint, with `IsDown` in place of `WasPressed`.
- Hide the mouse with `Mouse.CursorVisible = false;` in `Initialize`. The circle takes its place.
- Make Kosmos swim to the last lily.

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](mouse.cs#game)]

[Keyboard and mouse](../../../guides/input.md#aim-with-the-mouse) explains all of it, and goes further.
