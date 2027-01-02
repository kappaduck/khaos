# API

Every class, method and property of Khaos, with what it does.

Come here when you know a name and want its details. To learn how to make something, start with [the guides](../guides/introduction.md). Your editor shows the
same texts when you leave the mouse on a name.

## What do you want to do?

### The game

| I want to | Look at |
| :--- | :--- |
| Write my game | [`Game2D`](xref:KappaDuck.Khaos.Game2D), [`GameTime`](xref:KappaDuck.Khaos.GameTime) |
| Slow the time down | [`GameClock`](xref:KappaDuck.Khaos.GameClock) |
| Load my files | [`AssetLibrary`](xref:KappaDuck.Khaos.Assets.AssetLibrary), [`Asset`](xref:KappaDuck.Khaos.Assets.Asset) |
| Change the window | [`Window`](xref:KappaDuck.Khaos.Windowing.Window), [`Display`](xref:KappaDuck.Khaos.Windowing.Display) |
| Start my game my way | [`KhaosApplicationBuilder`](xref:KappaDuck.Khaos.Hosting.KhaosApplicationBuilder) |
| Catch an error of Khaos | [`KhaosException`](xref:KappaDuck.Khaos.KhaosException) |

### The screen

| I want to | Look at |
| :--- | :--- |
| Draw | [`Canvas`](xref:KappaDuck.Khaos.Graphics.Canvas), [`Color`](xref:KappaDuck.Khaos.Graphics.Color) |
| Show an image | [`Sprite`](xref:KappaDuck.Khaos.Graphics.Sprite), [`Texture`](xref:KappaDuck.Khaos.Graphics.Texture) |
| Draw a shape | [`CircleShape`](xref:KappaDuck.Khaos.Graphics.CircleShape), [`RectangleShape`](xref:KappaDuck.Khaos.Graphics.RectangleShape), [`PolygonShape`](xref:KappaDuck.Khaos.Graphics.PolygonShape) |
| Draw my own thing | [`IDrawable`](xref:KappaDuck.Khaos.Graphics.IDrawable), [`Transformable`](xref:KappaDuck.Khaos.Graphics.Transformable) |
| Follow the player | [`Camera2D`](xref:KappaDuck.Khaos.Graphics.Camera2D) |
| Fit every window | [`Scaling`](xref:KappaDuck.Khaos.Graphics.Scaling) |

### The player

| I want to | Look at |
| :--- | :--- |
| Read the keyboard | [`Keyboard`](xref:KappaDuck.Khaos.Input.Keyboard), [`Scancode`](xref:KappaDuck.Khaos.Input.Scancode) |
| Read the mouse or a finger | [`Mouse`](xref:KappaDuck.Khaos.Input.Mouse), [`MouseButton`](xref:KappaDuck.Khaos.Input.MouseButton) |
| Read a gamepad | [`Gamepad`](xref:KappaDuck.Khaos.Input.Gamepad), [`RumbleEffect`](xref:KappaDuck.Khaos.Input.RumbleEffect) |
| Name what the player does | [`InputActions`](xref:KappaDuck.Khaos.Input.InputActions), [`InputActionsAttribute`](xref:KappaDuck.Khaos.Input.InputActionsAttribute) |
| Know what happened | [`Event`](xref:KappaDuck.Khaos.Events.Event), [`EventQueue`](xref:KappaDuck.Khaos.Events.EventQueue) |

### Places and sizes

| I want to | Look at |
| :--- | :--- |
| Say where something is | [`Point`](xref:KappaDuck.Khaos.Mathematics.Point), [`Size`](xref:KappaDuck.Khaos.Mathematics.Size) |
| Turn something | [`Angle`](xref:KappaDuck.Khaos.Mathematics.Angle) |
| Move something | [`Vector2Extensions`](xref:KappaDuck.Khaos.Mathematics.Vector2Extensions) |
| Know whether two things touch | [`Rect`](xref:KappaDuck.Khaos.Mathematics.Rect), [`Circle`](xref:KappaDuck.Khaos.Mathematics.Circle) |
| Use a grid | [`RectI`](xref:KappaDuck.Khaos.Mathematics.RectI), [`PointI`](xref:KappaDuck.Khaos.Mathematics.PointI) |

## How to read a page

Here is what the words of a page mean, with a `Sprite`.

| The page says | It is |
| :--- | :--- |
| **Constructors** | How to make one, as in `new Sprite(kosmos)` |
| **Properties** | What it has, and what you can change, as in `_kosmos.Scale` |
| **Methods** | What it can do |
| **Inheritance** | What it is made from. A `Sprite` is a `Transformable`, so it has everything that a `Transformable` has |
| **Inherited Members** | What it gets from there, such as its `Position` |
| **Exceptions** | What can go wrong when you use it, and why |

When the line of a method has `virtual` or `abstract`, such as `Draw` of `Game2D`, you can write your own in your class, with `override`. Khaos calls it for you.

## The namespaces

A namespace is a drawer where names are put away. Each page says which guides show how to use what is inside. You need no `using`, since all of them are open in
every file of your game.

| Namespace | What is inside |
| :--- | :--- |
| [`KappaDuck.Khaos`](xref:KappaDuck.Khaos) | Your game, its loop and its time |
| [`KappaDuck.Khaos.Assets`](xref:KappaDuck.Khaos.Assets) | The names of your files, and how to load them |
| [`KappaDuck.Khaos.Events`](xref:KappaDuck.Khaos.Events) | What happens, such as a key that goes down, and your own events |
| [`KappaDuck.Khaos.Graphics`](xref:KappaDuck.Khaos.Graphics) | The canvas, the images, the shapes, the colors and the camera |
| [`KappaDuck.Khaos.Hosting`](xref:KappaDuck.Khaos.Hosting) | How the game starts, with its services, its settings and its logs |
| [`KappaDuck.Khaos.Input`](xref:KappaDuck.Khaos.Input) | The keyboard, the mouse, the gamepads and the actions |
| [`KappaDuck.Khaos.Mathematics`](xref:KappaDuck.Khaos.Mathematics) | Places, sizes, rectangles, circles and angles |
| [`KappaDuck.Khaos.Windowing`](xref:KappaDuck.Khaos.Windowing) | The window, and the screens of the computer |

> [!NOTE]
> Until version 1.0, a name can change from one version to the next. The [changelog](https://github.com/kappaduck/khaos/blob/main/changelog.md) says which ones.
