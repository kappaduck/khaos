# Play with a gamepad

Kosmos swims with the left stick and grows with the right trigger. The bottom button makes a ripple, and the gamepad shakes.

> [!NOTE]
> This one needs a gamepad. Plug it in, then press one of its buttons, since a browser hides it until then. Kosmos is pale while there is none.

<iframe src="/examples/input/gamepad/play/?click" title="Play with a gamepad, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](gamepad.cs#gamepad)]

- **`FirstConnected`** is the gamepad of a game for one. Without any, its sticks stay in the middle and no button is down, so you have nothing to check.
- **`LeftStick`** is a direction, from -1 to 1. Pushed halfway, Kosmos swims at half the speed.
- **`South`** is the button at the bottom, whatever is printed on it.

## Try this

- Make a longer shake, then one with only the second number.
- Turn Kosmos with the right stick, with `pad.RightStick.Angle`.
- Show a second duck, for the gamepad of `Gamepads[1]`.

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](gamepad.cs#game)]

[Gamepads](../../../guides/gamepads.md) goes further, up to four players who fight.
