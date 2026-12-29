# Gamepad

Plug in a gamepad and press a button. Move the comet with the left stick, and aim its moon with the right one.
Squeeze the right trigger to make the comet grow, and hold the left face button to turn it orange. The bottom face
button knocks three times, and the right one starts an engine that dies out. Pull the gamepad out and the sky turns
gray until it comes back. Escape closes the game.

<iframe src="/examples/input/gamepad/play/?click" title="Gamepad, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

The game never checks whether a gamepad is there before it reads it. What to look at:

- `Gamepads.FirstConnected` is the gamepad of the first seat that has one. While there is none, its sticks read as at
  rest and no button is held, so the comet simply stops. `Pad` asks for it each time, since another gamepad can take
  another seat.
- `OnEvent` changes the sky only when a gamepad comes or leaves. A gamepad that is already plugged in when the game
  starts sends `GamepadConnected` too. `ConnectedCount` keeps the sky blue while another one is still there.
- `LeftStick` is already clean. The dead zone is removed, and Y points down as on the screen, so the stick goes
  straight into the position, with nothing to flip and no drift to filter.
- `WasPressed` is read in `FixedUpdate`, where it is true in one step only, so one press plays the effect once.
- The two rumbles are made once, as `RumbleEffect` values, and played with `Rumble`.
- A new rumble replaces the one that plays. Start the engine, then knock, and the knocks cut the engine.

In the browser, a gamepad shows up after its first button press, so press one to wake the comet. Rumble depends on
the browser.

See [Gamepads](../../../guides/gamepads.md) for the whole picture, with the four seats, the buttons and their labels,
the dead zone, rumble, and what happens when a gamepad comes or leaves.

[!code-csharp[](gamepad.cs)]
