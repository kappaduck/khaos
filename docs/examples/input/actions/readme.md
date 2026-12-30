# Input actions

Sail a paper boat across the pond with WASD, the arrows, the directional pad or the left stick. Space or the bottom
face button sounds the horn, and a ring spreads across the water. Plug in more gamepads and more boats join, one per
gamepad: the keyboard always sails the gold one. Press Tab, then any key, and the horn moves to that key. Escape
closes the game.

<iframe src="/examples/input/actions/play/?click" title="Input actions, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

What to look at: the game never names a key or a button where it plays.

- `Controls` lists what the player can do, one value per action. The attributes give each one its kind and its
  default keys and buttons. `Sail` is a stick with four bindings, and the one pushed furthest wins, so the keys and
  the stick never add up to a faster boat.
- `player.Actions.Sail` and `player.Actions.Horn` read one player: player 0 has the keyboard and the gamepad in seat
  0, the others have the gamepad of their seat. A game played alone reads `Actions.Horn`, which listens to every
  device.
- `WasPressed` is read in `FixedUpdate`, where it is true in one step only, so each press sounds the horn once, even
  when Space and the face button are both held.
- `Rebind` gives the horn its new key while the game runs. It lasts until the game closes. To keep a binding for the
  next launch, write it in `appsettings.json`:

  ```json
  {
    "input": {
      "actions": {
        "Horn": [ "Key.Enter", "Gamepad.South" ]
      }
    }
  }
  ```

In the browser, a gamepad shows up after its first button press.

See [Input actions](../../../guides/actions.md) for the whole picture: the three kinds of actions, how bindings
combine, players, the settings, and what an action costs.

[!code-csharp[](actions.cs)]
