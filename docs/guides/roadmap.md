# Roadmap

What you can make with Khaos today, and what comes next.

The goal is a complete 2D game for [Ludum Dare](https://ludumdare.com/), a game jam, in April 2027. Each version adds a part of
it, and works on Windows, on Linux and in the browser.

| Version | Expected | What you can make with it |
| :--- | :--- | :--- |
| [0.1.0](#010-the-foundations) | January 2027 | A game with shapes and images, played with a keyboard, a mouse or a gamepad |
| [0.2.0](#020-sound-and-text) | Early February 2027 | A small complete game, with a score and music |
| [0.3.0](#030-scenes) | Late February 2027 | A title, levels, a pause and an ending |
| [0.4.0](#040-the-world) | Mid March 2027 | A level larger than the screen, with walls and animated characters |
| [0.5.0](#050-the-finish) | March 30, 2027 | A game that looks finished |

Dates can move, and so can a feature. The jam comes first.

## 0.1.0, the foundations

- A window, and a game loop that moves at the same speed on every computer
- Shapes, images and a camera
- The keyboard, the mouse, up to four gamepads, and actions such as "jump" that work on all of them
- Names for your images, so a missing file is an error before the game runs
- A template that creates a game, and a command that makes the zip for a game jam

## 0.2.0, sound and text

- Text, with a font ready to use or your own
- Sounds and music, with a volume for each group
- Motion that is smooth without any code
- A few numbers in a corner while you work, such as the frames per second
- Files that load while the game keeps running

## 0.3.0, scenes

- Scenes, for a title, a level or a pause, with a fade between them
- Timers, and values that move over time, such as a menu that slides in
- The triggers and the sticks of a gamepad as buttons
- The "Made with Khaos" splash, which a game can turn off

## 0.4.0, the world

- Animations, from code or from Aseprite
- A camera that follows the player, and shakes
- Collisions with walls, floors and platforms
- Levels made of tiles

## 0.5.0, the finish

- Menus and buttons, for the mouse, the keyboard and gamepads
- Particles, such as sparks and smoke

These come too if there is time. Otherwise, they wait until after the jam.

- Shapes with gradients, round corners and a glow
- Hints that show the right button, "A to jump" or "Space to jump"
- One image for the icon of the game on every platform
- Levels drawn in [LDtk](https://ldtk.io/)

From March 30 to the end of the jam, Khaos only gets fixes, so nothing changes under your game.

## After the jam

These are plans, and the order is not decided.

- 3D games
- Android
- Shader effects
- Physics, for a game that needs more than collisions
- Games played online with friends
- Controls that players change, and that the game remembers
- Loading screens, minimaps, and more of the world on a wide screen
- .NET 12

No app for macOS or iOS is planned.

## 1.0.0

Khaos 1.0.0 is planned for the end of 2027. From there, the names in your code stay the same until 2.0, so an update does not
break your game. Until then, they can change from one version to the next.

What changed in each version is in the [changelog](https://github.com/kappaduck/khaos/blob/main/changelog.md).
