# One name for every key

Kosmos swims with the letters, the arrows or a gamepad, and the game never knows which one. <kbd>Space</kbd> or the bottom button makes a ripple.

> [!NOTE]
> This one needs a keyboard or a gamepad. On a phone, you can only read its code.

<iframe src="/examples/input/actions/play/?click" title="One name for every key, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](actions.cs#actions)]

[!code-csharp[](actions.cs#swim)]

- **The list names what the player does**, with the keys and the buttons of each one. The keys of a `[Stick]` are left, right, up and down.
- **`Actions.Swim.Value`** is the direction, whatever the player uses. Its length is never more than 1, so Kosmos does not swim faster on a diagonal.
- **`Actions.Ripple.WasPressed`** answers the same question as a key does.

## Try this

- Add the left button of the mouse to `Ripple`, with `[Button(MouseButton.Left)]`.
- Add an action of your own, such as `Dive`, and type `Actions.` to find it.
- Give a friend a duck that follows `Players[1].Actions.Swim.Value`.

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](actions.cs#game)]

[One name for every key](../../../guides/actions.md) goes further, and lets the player change a key.
