# Slow down and pause

Hold the left button, and everything slows down. <kbd>P</kbd> or the right button pauses, and the two white bars go on blinking.

> [!NOTE]
> This one needs a mouse. On a phone, hold a finger to slow down. There is no pause there.

<iframe src="/examples/time/slow-motion/play/?click" title="Slow down and pause, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## The lines to remember

[!code-csharp[](slow-motion.cs#clock)]

- **`Clock.Speed`** is the speed of the whole game. The balls do not know about it, and slow down all the same.
- **A pause is a speed of 0.** It is in `Update`, since `FixedUpdate` is not called while the clock is stopped.
- **`frame.Time.Real`** is the time that the clock does not touch, so the two bars still blink.

## Try this

- Play at twice the speed, with `2f`.
- Stop the game for an instant when a ball hits the floor, with `Clock.Freeze`.
- Slow down little by little, with `float.Lerp` and `time.Real.Delta`.

## The whole game

Create a game with `dotnet new khaos -o Pond`. In its `Game.cs`, keep the first line, `namespace Pond;`, and put this below.

[!code-csharp[](slow-motion.cs#game)]

[Play with time](../../../guides/time.md) goes further.
