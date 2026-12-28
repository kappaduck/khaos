# Keyboard

Move the lantern with W, A, S and D or with the arrow keys. Press Space to make it flash, and hold the left Shift to
turn it orange. Escape closes the game.

<iframe src="/examples/input/keyboard/play/?click" title="Keyboard, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

What to look at: the game never receives an event. It asks the keyboard what it needs, where it needs it.

- `Keyboard.IsDown` is true for as long as a key is held. `FixedUpdate` reads it on every step to move the lantern,
  and `Draw` reads it to choose the color.
- `Keyboard.WasPressed` is true once per press. Holding Space flashes the lantern one time, and a tap too short to
  see is never missed.

Two keys held together give a longer direction, so the lantern would go faster on a diagonal. `NormalizeOrZero` gives it a
length of one, or zero when no key is held.

`Bounds` is the rectangle of the whole game. The lantern starts at its center, and `Clamp` keeps it inside.

In `FixedUpdate`, `WasPressed` is true in one step only, even when a frame runs two steps or none. In `Update` it is
true during one frame. So the flash, which belongs to the gameplay, is read in `FixedUpdate`, and Escape, which is not
tied to the steps, is read in `Update`.

See [Keyboard and mouse](../../../guides/input.md) for the whole picture, and [Keys](../../events/keys/readme.md) for
the same keyboard read through events.

[!code-csharp[](keyboard.cs)]
