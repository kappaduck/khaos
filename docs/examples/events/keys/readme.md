# Keys

Hold R, G or B to light the lamp red, green or blue. Hold two or three together and their lights mix, so R and G make
yellow, and all three make white. Escape closes the game.

<iframe src="/examples/events/keys/play/?click" title="Keys, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

What to look at: Khaos calls `OnEvent` once for each key the player presses or releases, before the frame is drawn.
The `switch` checks which event it is with a [property pattern], such as `KeyPressed { Code: Scancode.R }`.
`KeyPressed` comes once per press, even when the key is held, so a key held down never repeats the action.

Each key turns on its own part of the light when it goes down, and turns it off when it goes up. `_light with { R = 255 }`
is a copy of the color where only the red changes (the [`with` expression] of C#), so letting go of R leaves the green of a
G that is still held. `Draw` then fills the lamp with that color.

`Scancode` names a key by its place on the keyboard, not by the letter printed on it. On a French AZERTY keyboard,
`Scancode.A` is the key labeled Q, which keeps the controls of a game in the same place for every player. See
[Events](../../../guides/events.md) for every event and how to send your own.

[!code-csharp[](keys.cs)]

[property pattern]: https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns#property-pattern
[`with` expression]: https://learn.microsoft.com/dotnet/csharp/language-reference/operators/with-expression
