# Move with the keyboard

Kosmos swims with the arrows, or with <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd>. Hold <kbd>Shift</kbd> to go faster, and press <kbd>Space</kbd> to
make a ripple.

> [!NOTE]
> This one needs a keyboard. On a phone, you can only read its code.

<iframe src="/examples/input/keyboard/play/?click" title="Move with the keyboard, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](keyboard.cs#swim)]

- **`IsDown`** is true as long as the key is down, so Kosmos swims while you hold it. `WasPressed` is true once, so a ripple does not become a hundred.
- **`NormalizeOrZero`** keeps the same speed in every direction. Without it, Kosmos swims faster on a diagonal.
- **`Clamp`** keeps Kosmos in the picture.

## Try this

- Change the two speeds, and find the one that feels right.
- Remove `NormalizeOrZero()`, and hold two arrows.
- Let Kosmos leave on the right and come back on the left.

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](keyboard.cs#game)]

[Keyboard and mouse](../../../guides/input.md) explains all of it, and goes further.
