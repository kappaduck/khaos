# Send your own event

Rain falls on the pond. Each drop says where it fell, and the game answers with a ripple. Kosmos hops when one is near.

<iframe src="/examples/events/custom-events/play/" title="Send your own event, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

One part says what happened.

[!code-csharp[](custom-events.cs#fall)]

Another one answers.

[!code-csharp[](custom-events.cs#event)]

- **`DropFell`** is the event, with what it carries. `PondEvents` is the list of all those of your game.
- **The drop only says what happened.** It knows nothing of the ripples, of Kosmos, or of the sound that you add tomorrow.
- **The game decides**, in one place, what the player sees.

## Try this

- Count the drops, and show the number in the title of the window.
- Add the color of the drop to the event, and give it to the ripple.
- Add a second event for a big drop, with its `typeof` after a comma.

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](custom-events.cs#game)]

[React to events](../../../guides/events.md#send-your-own-event) explains all of it.
