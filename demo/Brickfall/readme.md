# Brickfall

Break the wall before it reaches you. Every five bounces on your paddle, it comes down one row.

> [!NOTE]
> Play with a mouse, a finger, a keyboard or a gamepad.

<iframe src="/demo/Brickfall/play/" title="Brickfall, running in the browser" width="960" height="540" style="width: 100%; height: auto; aspect-ratio: 16 / 9; border: 0;" allow="fullscreen; gamepad; autoplay"></iframe>

## How to play

| | Mouse or finger | Keyboard | Gamepad |
| :--- | :--- | :--- | :--- |
| Move the paddle | Move it | Arrows, or <kbd>A</kbd> and <kbd>D</kbd> | Left stick or D-pad |
| Launch the ball | Click or tap | <kbd>Space</kbd> | Bottom button |

- **Aim with the side of the paddle.** In the middle, the ball goes straight up. Near an end, it leaves on that side.
- **Break several bricks before the ball comes back.** Each one hits harder than the one before.
- **Watch the sky.** It turns red when the wall is near.

You have three balls, at the top left. Clear the wall, and the next one is a row taller, up to eight.

## What makes a hit feel good

There is no image in this game. A brick is a rectangle, and breaking it is one line, since it only has to go away. Everything else is there for the player to
feel it.

| On each brick | In the code | Learn it |
| :--- | :--- | :--- |
| The game stops for 30 to 60 thousandths of a second | `Clock.Freeze` | [Play with time](https://khaos.kappaduck.com/guides/time.html#stop-on-a-hit) |
| Eight pieces fly away | [`Shards.cs`](https://github.com/kappaduck/khaos/blob/main/demo/Brickfall/Brickfall/Effects/Shards.cs) | [Move several parts as one](https://khaos.kappaduck.com/guides/transforms.html) |
| The picture shakes | [`Shake.cs`](https://github.com/kappaduck/khaos/blob/main/demo/Brickfall/Brickfall/Effects/Shake.cs) | [Follow the player](https://khaos.kappaduck.com/guides/camera.html) |
| The gamepad shakes, and takes the color of the brick | `Rumble` and `SetLight` | [Gamepads](https://khaos.kappaduck.com/guides/gamepads.html#make-it-shake) |
| The ball goes a little faster, and gets warmer | [`Ball.cs`](https://github.com/kappaduck/khaos/blob/main/demo/Brickfall/Brickfall/Play/Ball.cs) | [Draw](https://khaos.kappaduck.com/guides/drawing.html) |

Then there is the paddle that flattens when it is hit, the trail of the ball, and the slow motion when the last brick breaks. Each
one is a few lines, or a class of less than a hundred.

To see what each one brings, open [`BrickfallGame.cs`](https://github.com/kappaduck/khaos/blob/main/demo/Brickfall/Brickfall/BrickfallGame.cs), put `//` in front of a line of `React`, and play again. Without all of them, it
is the same game, and nobody wants to play it. [Make a hit feel good](https://khaos.kappaduck.com/guides/hit.html) adds them one at a time to a smaller game.

## How it is cut

```text
Brickfall/
├─ BrickfallGame.cs    joins the parts, and decides what the player feels
├─ Controls.cs         the keys, the buttons and the sticks
├─ Play/               the rules, such as the ball, the paddle and the wall
├─ Effects/            the pieces, the shake and the sky
└─ Hud/                the balls that are left
```

[`Match.cs`](https://github.com/kappaduck/khaos/blob/main/demo/Brickfall/Brickfall/Play/Match.cs) has the rules, and knows nothing of the effects. It only says what happened.

```csharp
EventQueue.TryPush(new BrickBroken(bounds, brick.Color, _combo));
```

The game hears it in `OnEvent`, and answers.

```csharp
case CustomEvent { MatchEvents: BrickBroken brick }:
    React(brick);
    break;
```

So a new effect never touches the rules. [When your game grows](https://khaos.kappaduck.com/guides/growing.html) cuts a smaller game the same way, one step at a time.

## Make it yours

Get [the code of Khaos](https://github.com/kappaduck/khaos), and run the game from its folder.

```bash
dotnet run --project demo/Brickfall/Brickfall.Desktop
dotnet run --project demo/Brickfall/Brickfall.Web
```

Here are three ideas, from the shortest to the longest.

- Change `BouncesPerFall` in `Match.cs`, and see how hard two bounces are.
- Choose your own colors, in `Palette.cs`.
- Add a brick that needs two hits. It cracks at the first one.
