# Roadmap

Khaos is growing toward one goal: making a complete 2D game, playable in the browser, for
[Ludum Dare](https://ludumdare.com/) in April 2027. Each version below adds what that takes, and each one runs on
Windows, Linux and in the browser.

| Version | Expected        | What you can do with it                                                                                                                                                                                                                                                            |
| :-----: | :-------------- | :--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `0.1.0` | Late Dec. 2026  | **The foundations**: a window, the game loop with steady timing, events, settings and the `dotnet new khaos` template, then fast 2D drawing, shapes, sprites, a 2D camera, images checked by the compiler, scaling to any window size, keyboard, mouse, gamepads and input actions |
| `0.2.0` | Mid Jan. 2027   | **A whole game**: music and sound effects with volume groups, text, sounds and fonts checked by the compiler, every asset loaded without freezing the game, scenes and transitions, a first debug overlay                                                                          |
| `0.3.0` | Early Feb. 2027 | **Bigger worlds**: a camera that follows the player and shakes, sprite sheets and animations, collisions, tilemaps, timers and tweens                                                                                                                                              |
| `0.4.0` | Late Feb. 2027  | **Polish for jams**: splash and loading screens, the full debug overlay, particles, simple menus and buttons, render targets                                                                                                                                                       |
| `0.5.0` | Mar. 31, 2027   | **Ready for the jam**: fixes only, then the engine stays stable through the jam                                                                                                                                                                                                    |

All of it comes in one package, `KappaDuck.Khaos`. You use what your game needs, and you can write your own
instead.

A feature is finished when its [example](../examples/readme.md) runs in the browser, so the examples are the best
place to see what is ready.

## After the jam

- 3D with `Game3D`, next to `Game2D` and with the same loop and tools: on Windows and Linux first, then in the browser
- .NET 12, next to .NET 11
- Shader effects for 2D games
- Android
- A screen where players change their controls, kept for the next launch
- Playing online, in the summer of 2027: rooms that friends join with a code, over the Internet or on one local network
- Physics, in a package of its own, and more

## 1.0.0

Khaos 1.0.0 is planned for the end of 2027. Its content takes shape after the jam, with what the jam teaches. What it
already promises:

- names that stay stable until 2.0, so updating Khaos does not break your game
- .NET 12 alone, a version with long-term support
- Windows, Linux and the browser
- complete 2D, and a first version of `Game3D`

Dates can move: the jam comes first. What changed in each version is in the
[changelog](https://github.com/kappaduck/khaos/blob/main/changelog.md).
