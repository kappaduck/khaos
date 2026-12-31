# Brickfall

Break the wall before it reaches you. Every few bounces on the paddle, the whole wall comes down one row.

<iframe src="/demo/Brickfall/play/" title="Brickfall, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## How to play

| | Keyboard | Gamepad | Mouse |
| :--- | :--- | :--- | :--- |
| Move the paddle | Arrows, or `A` and `D` | Left stick, or the D-pad | Move the mouse |
| Launch the ball | `Space` | Bottom face button (A on Xbox, Cross on PlayStation) | Click |

The side of the paddle that the ball touches decides where it goes. You have three balls, shown at the top left. Clear the
wall, and the next one is a row taller.

## What to look at in the code

There is no image in this game. Everything is a shape, and most of what makes a hit feel good is a few lines long.

- `BrickfallGame.cs` is the place to start. Its methods are in the order the engine calls them, `Initialize` once, then
  `OnEvent`, `FixedUpdate`, `Update` and `Draw`. `OnEvent` is the list of all that can happen in the game, with what the player
  sees and feels each time.
- `Play/Match.cs` has the rules, and knows nothing of the effects. It only says what happened, with an
  [event of the game](https://khaos.kappaduck.com/guides/events.html).
- `React` answers when a brick breaks. It freezes the clock for 30 to 60 milliseconds, throws the shards, shakes the picture and
  makes the gamepad rumble. `Clock.Speed` slows the game down when the wall is cleared.
- `Effects/Shake.cs` moves a `Camera2D`. It counts in real time, so the picture still shakes while the game is frozen.
- Everything on the screen is an [`IDrawable`](https://khaos.kappaduck.com/guides/drawing.html#your-own-drawable), so the game
  draws each one with `canvas.Draw`. `Play/Paddle.cs` is a good one to read. It is a `Transformable` made of three shapes, and it
  flattens by changing its `Scale`.
- `Effects/Shards.cs` keeps its pieces in an array made once, so nothing is allocated while they fly. `Effects/Backdrop.cs` draws
  its gradient with two triangles.
- `Controls.cs` names what the player does, once for the keyboard, the gamepad and the mouse.
- `Ball.cs`, `Paddle.cs` and `Wall.cs` keep where they were one step before. `Glide` places them between the two, so they move
  smoothly on any screen.

## Run it

```bash
dotnet run --project demo/Brickfall/Brickfall.Desktop
dotnet run --project demo/Brickfall/Brickfall.Web
```
