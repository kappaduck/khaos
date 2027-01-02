# Wait between two shots

Hold the left button, and Kosmos shoots bubbles at the mouse, four per second and no more. The bar says when the next one is ready.

> [!NOTE]
> This one needs a mouse, or a finger on a phone.

<iframe src="/examples/time/reload/play/?click" title="Wait between two shots, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](reload.cs#shoot)]

- **`_reload`** is how many seconds are left before the next shot. It goes down with the time, and a shot puts it back up.
- **`time.Delta`** is the time of one step, so the wait is the same on every computer. It also follows a pause or a slow motion.
- **`RemoveAll`** forgets the bubbles that left. Without it, the list grows until the game is slow.

## Try this

- Shoot ten times per second, then once every two seconds.
- Shoot three bubbles at once, with `direction.Rotate(...)` for two of them.
- Push Kosmos back a little at each shot.

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](reload.cs#game)]

[Play with time](../../../guides/time.md#wait-between-two-shots) goes further, with a round that counts down.
