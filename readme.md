<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/kappaduck/khaos/main/assets/github/khaos-lockup-dark.svg">
    <img src="https://raw.githubusercontent.com/kappaduck/khaos/main/assets/github/khaos-lockup-light.svg" alt="Khaos" width="384">
  </picture>
</p>

<p align="center"><strong>Make chaos. Khaos keeps the order.</strong></p>

<p align="center">
  <a href="https://www.nuget.org/packages/KappaDuck.Khaos/"><img src="https://img.shields.io/nuget/v/KappaDuck.Khaos?style=flat&label=NuGet" alt="The version on NuGet"></a>
  <img src="https://img.shields.io/badge/.NET-11-512BD4" alt=".NET 11">
  <a href="license.txt"><img src="https://img.shields.io/badge/license-MIT-2cc1af" alt="MIT license"></a>
</p>

<p align="center">Khaos is a .NET game engine. Write your whole game in C#, and play it on Windows, on Linux and in the browser.</p>

<p align="center">
  <a href="https://khaos.kappaduck.com/demo/Brickfall/readme.html"><img src="assets/github/brickfall.webp" alt="A ball breaks a wall of colored bricks, and the pieces fly" width="640"></a>
</p>

<p align="center">This is Brickfall, made with Khaos. <a href="https://khaos.kappaduck.com/demo/Brickfall/readme.html"><strong>Play it in your browser</strong></a>.</p>

## Start a game

Install the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), then run these three lines.

```bash
dotnet new install KappaDuck.Khaos.Templates
dotnet new khaos -o Pond
dotnet run --project Pond/Pond.Desktop
```

A window opens, with a duck in its pond. Click to add more.

The same game runs in your browser. It needs one more install, the first time only.

```bash
dotnet workload install wasm-tools
dotnet run --project Pond/Pond.Web
```

## Usage

Open `Pond.slnx` in your editor, and replace everything in `Game.cs` with this.

```csharp
// Pond/Game.cs
namespace Pond;

public sealed class Game() : Game2D(1280, 720)
{
    private readonly List<Circle> _lilies = [];
    private Texture _kosmos;

    protected override void Initialize()
    {
        Background = Color.MidnightBlue;
        _kosmos = Assets.Load(Assets.Kosmos);
    }

    protected override void FixedUpdate(GameTime time)
    {
        if (Mouse.WasPressed(MouseButton.Left, out Point click))
            _lilies.Add(new Circle(click, 40f));
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        foreach (Circle lily in _lilies)
            canvas.Fill(lily, Color.SeaGreen);

        canvas.Draw(_kosmos, Mouse.Position);
    }
}
```

Run it again. Kosmos, the duck, follows your mouse, and each click grows a lily pad.

- `Initialize` runs once, at the start. Load your images there.
- `FixedUpdate` runs 60 times per second. The rules of your game go there.
- `Draw` shows the picture, as often as the screen can.

[Your first game](https://khaos.kappaduck.com/guides/getting-started.html) goes on from here, up to a game that you can share.

## Why Khaos

- **Your code is the project.** There is no editor to learn. Open your usual one and write C#.
- **One game, every platform.** The same code runs on Windows, on Linux and in the browser. One command makes the file to share.
- **It stays smooth.** What Khaos does in each frame allocates nothing, so .NET has nothing to clean up in the middle of a jump.
- **Mistakes show while you type.** An image that is missing or a method that never runs is underlined in your editor, and
  [each message has a page](https://khaos.kappaduck.com/rules/readme.html) that explains it.
- **No pointers.** Khaos is built on [SDL3](https://www.libsdl.org/), and your game never has to know.

> [!NOTE]
> Khaos is young. It has shapes, images, a camera, the keyboard, the mouse and gamepads, but no sound and no text yet. The
> [roadmap](https://khaos.kappaduck.com/guides/roadmap.html) says when they come. Until 1.0, names can change from one version to the next.

There is no app for macOS or iOS. Players on a Mac can play the browser version.

## Learn more

| | |
| :--- | :--- |
| [Guides](https://khaos.kappaduck.com/guides/introduction.html) | From your first game to one you publish |
| [Examples](https://khaos.kappaduck.com/examples/readme.html) | One small program for each thing, to play and to copy |
| [Demos](https://khaos.kappaduck.com/demo/) | Whole games, with their code |
| [API reference](https://khaos.kappaduck.com/api/) | Every class and method |
| [Performance](https://khaos.kappaduck.com/performance/) | How fast Khaos is, measured at each version |
| [Changelog](changelog.md) | What changed in each version |

## SDL compatibility

The version of SDL inside each version of Khaos. `source` is the code of this repository.

|  Khaos   | Native  |   SDL3   | SDL_image | SDL_ttf | SDL_mixer |
| :------: | :-----: | :------: | :-------: | :-----: | :-------: |
| `source` | `1.2.3` | `3.4.22` | `3.4.10`  | `3.2.2` |  `3.2.6`  |

## Contributing

[Contributing](contributing.md) takes you from a clone to a pull request.

## How AI is used

Claude, an AI, helps with Khaos. It explores ideas with prototypes, helps to shape the API, answers questions and writes the docs.
The code of the engine is written by hand, sometimes from one of these prototypes, and everything is read before it is merged. A
commit with something written by an AI has a `Co-Authored-By` line.

## Thanks

Khaos is built on [SDL3](https://www.libsdl.org/), [SDL_image](https://github.com/libsdl-org/SDL_image),
[SDL_ttf](https://github.com/libsdl-org/SDL_ttf) and [SDL_mixer](https://github.com/libsdl-org/SDL_mixer).

It learned a lot from [SFML](https://www.sfml-dev.org/), [LazyFoo](https://lazyfoo.net/index.php),
[Sayers.SDL2.Core](https://github.com/JeremySayers/Sayers.SDL2.Core), [SDL3-CS](https://github.com/flibitijibibo/SDL3-CS),
[Godot](https://godotengine.org/), [Unity](https://unity.com/), [MonoGame](https://monogame.net/) and
[raylib](https://www.raylib.com/).

Khaos is free, under the [MIT license](license.txt).
