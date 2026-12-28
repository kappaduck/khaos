# Mouse

Move the mouse to move the brush. Click to leave a stamp, turn the wheel to change the size of the brush, and hold
the right button to fill it. A click on the wheel wipes the stamps.

<iframe src="/examples/input/mouse/play/?click" title="Mouse, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

What to look at: everything comes from `Mouse`, read where it is needed.

- `Mouse.Position` is where the mouse is, in the size of the game. The game is 960 × 540, so the middle is
  (480, 270) in a small window, in fullscreen and on this page alike.
- `Mouse.WasPressed` is true once per click, so one click leaves one stamp. It also gives where the mouse was at that moment,
  so the stamp is under the click even when the hand goes on moving.
- `Mouse.IsDown` is true for as long as a button is held, which fills the brush.
- `Mouse.Wheel` is how far the wheel turned since the last frame. `Wheel.Y` is positive when you roll it away from
  you.
- `Mouse.CursorVisible = false` in `Initialize` hides the cursor, so the brush takes its place.
- `Mouse.InWindow` is false when the mouse is away, and the brush goes with it.

See [Keyboard and mouse](../../../guides/input.md) for the whole picture, and
[Scaling to any window](../../../guides/scaling.md) for the size of the game.

[!code-csharp[](mouse.cs)]
