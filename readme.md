<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/kappaduck/khaos/main/assets/github/khaos-lockup-dark.svg">
    <source media="(prefers-color-scheme: light)" srcset="https://raw.githubusercontent.com/kappaduck/khaos/main/assets/github/khaos-lockup-light.svg">
    <img src="https://raw.githubusercontent.com/kappaduck/khaos/main/assets/github/khaos-lockup-light.svg" alt="Khaos" width="384">
  </picture>
</p>

<p align="center">Make chaos. Khaos keeps the order.</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-11.0-512BD4" alt=".NET 11.0">
  <a href="https://www.nuget.org/packages/KappaDuck.Khaos/"><img src="https://img.shields.io/nuget/v/KappaDuck.Khaos?style=flat&label=NuGet" alt="NuGet Version"></a>
</p>

## Overview

Khaos is a .NET 11 game framework built on SDL3 and its extensions ([SDL_image], [SDL_mixer], [SDL_ttf]).

It wraps SDL in a clean, idiomatic C# API, and takes care of the window, the loop and the platform. `Game2D` draws
with [SDL_Renderer].

## Why Khaos

Your game can be chaos, with enemies everywhere and explosions on every side. Khaos keeps the order under it.

- **Your game is a .NET app.** It is plain C#, with no pointers, no native handles and no C-style calls. Dependency
  injection, logging and configuration come from `Microsoft.Extensions`, so what you know from ASP.NET Core works here.
- **The compiler is on your team.** `Event` is a source-generated union, so `OnEvent` pattern-matches on cases like
  `KeyPressed` without boxing or allocating, and a game declares its own events with `[CustomEvents]`. Input actions
  name what the player does (`Jump`, `Move`) and bind it to keys, mouse buttons and gamepads. [Analyzers][rules]
  report a mistake while you type, and each rule has a page that explains why.
- **Every frame counts.** The framework avoids allocating on every frame, so the garbage collector stays out of the
  way, and a project of allocation tests checks it. The simulation runs on a fixed step, drawing smooths the motion
  between two steps, and the [performance](https://khaos.kappaduck.com/performance/) is measured on every release.
- **One game, every platform.** `dotnet new khaos` sets up the game with a desktop and a web application. The
  `assets/` folder goes along, so the game loads a file by the same name on Windows, Linux and in the browser.

## Usage

```csharp
// Pong/PongGame.cs: the game, a library shared by the desktop and web applications
namespace Pong;

public sealed class PongGame() : Game2D("Pong!", 1280, 720)
{
    private Sprite _ball;
    private Point _previous;
    private Point _position;
    private Vector2 _velocity = new(240f, 180f);

    protected override void Initialize()
    {
        Texture ball = Assets.Load(Assets.Sprites.Ball);

        Background = Color.Teal;
        _ball = new Sprite(ball) { Origin = new Point(ball.Size.Width / 2f, ball.Size.Height / 2f) };
        _previous = _position = Bounds.Center;
    }

    protected override void OnEvent(Event e)
    {
        if (e is KeyPressed { Code: Scancode.Escape })
            Exit();
    }

    protected override void FixedUpdate(GameTime time)
    {
        _previous = _position;
        _position += _velocity * time.Delta;
    }

    protected override void Update(GameTime time)
    {
        // Cosmetic only, so it follows the real clock and stays smooth whatever the simulation rate.
        _ball.Rotation += Angle.FromDegrees(180f * time.Delta);
    }

    protected override void Draw(Canvas canvas, Frame frame)
    {
        _ball.Position = Point.Lerp(_previous, _position, frame.Alpha);

        canvas.Draw(_ball);
    }
}
```

```csharp
// Pong.Desktop/Program.cs: configure any settings, then run the game. Pong.Web has its own too.
using Pong;

return KhaosApplication.CreateBuilder(args)
                       .Build<PongGame>()
                       .Run();
```

`FixedUpdate` runs on the simulation clock and `Update` on the real one. `Draw` gets neither: `frame.Alpha` is
how far the frame sits between two simulation steps, so the ball is drawn between its last two positions instead of
jumping from one to the next. The canvas is handed to `Draw` and nowhere else, so nothing can draw outside of it.

`Assets.Sprites.Ball` is `assets/sprites/ball.png`. The template comes with the class `Assets`, marked `[AssetFolder("assets")]`, and Khaos gives it
a name for each image of the folder. An image that is renamed or missing is an error of the build.

More samples and documentation can be found at [Documentation](#documentation).

> [!NOTE]
> The public API is still a prototype. Expect frequent changes.

## Installation

### With the template

The quickest start is the template. By default it sets up the game and two applications that run it, one for the
desktop and one for the browser. `--platform` makes a single project for one of them instead:

```bash
dotnet new install KappaDuck.Khaos.Templates

dotnet new khaos -o Pong                       # the game, a desktop and a web application
dotnet new khaos -o Pong --platform desktop    # one project for Windows and Linux
dotnet new khaos -o Pong --platform browser    # one project for the browser, made for game jams
```

The template keeps the Khaos version in one place, `Directory.Packages.props`.

### Without the template

Every project references one package from [NuGet], `KappaDuck.Khaos`. It brings SDL for every platform and sees
what the project is: a `Microsoft.NET.Sdk` executable runs on Windows and Linux, a `Microsoft.NET.Sdk.WebAssembly`
one runs in the browser.

```bash
dotnet package add KappaDuck.Khaos -v 0.1.0
```

or via your `.csproj`, on the desktop:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <OutputType>Exe</OutputType>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="KappaDuck.Khaos" Version="0.1.0" />
  </ItemGroup>
</Project>
```

In the browser, the project uses the WebAssembly SDK and needs the `wasm-tools` workload
(`dotnet workload install wasm-tools`):

```xml
<Project Sdk="Microsoft.NET.Sdk.WebAssembly">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <OutputType>Exe</OutputType>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="KappaDuck.Khaos" Version="0.1.0" />
  </ItemGroup>
</Project>
```

For both from the same code, put the game in a library that references `KappaDuck.Khaos`, then add one executable
per platform, as above, that references the library instead of the package.

You can also install via the NuGet Package Manager in Visual Studio or JetBrains Rider.

> [!WARNING]
> Khaos is still in early development. Expect breaking changes and frequent updates. Always use the latest version for the best experience.

### Beta packages

Pre-release versions are published to NuGet.org alongside stable releases. To install the latest beta:

```bash
dotnet package add KappaDuck.Khaos --prerelease
```

## Packages

| Package                     | What it brings                                                                                              |
| :-------------------------- | :---------------------------------------------------------------------------------------------------------- |
| `KappaDuck.Khaos`           | The framework: game loop, windowing, input, 2D rendering, assets, hosting, analyzers, the WebAssembly build |
| `KappaDuck.Khaos.Native`    | SDL3 for Windows, Linux and WebAssembly, referenced by `KappaDuck.Khaos`                                    |
| `KappaDuck.Khaos.Templates` | `dotnet new khaos`: a game with its desktop and web applications                                            |

## Roadmap

The first goal is a 2D game made with Khaos that runs on desktop and in the browser, ready for [Ludum Dare] in April
2027. The [roadmap] says what each version brings, up to the jam and after it.

## Documentation

Full API documentation and samples are available:

- [Full API reference][khaos.kappaduck.com]
- [Performance](https://khaos.kappaduck.com/performance/): how fast Khaos is, measured on every release
- **[Examples][examples]**: one concept per example, playable in the documentation
- **[`demo/`][demo]**: games made with Khaos, from small ones that each show a few features to a full game, playable in the documentation

> [!NOTE]
> The documentation is a work in progress.

## Cross-platform support

Khaos supports Windows, Linux and the browser thanks to SDL3's abstraction layer and .NET on WebAssembly.

A game uses the same API on all three. Where a platform differs underneath, Khaos handles it, and the guides say when a
game can see the difference: in the browser, for example, the game always has a single screen.

## SDL compatibility

SDL3 native libraries are bundled via `KappaDuck.Khaos.Native`, on the desktop and in the browser. The table below shows
the SDL versions included in each release of the package.
The `source` row tracks the main branch and every other row lists the native version that Khaos release depends on.

|  Khaos   | Native  |   SDL3   | SDL_image | SDL_ttf | SDL_mixer |
| :------: | :-----: | :------: | :-------: | :-----: | :-------: |
| `source` | `1.2.3` | `3.4.22` | `3.4.10`  | `3.2.2` |  `3.2.6`  |

## Contributing

[Contributing](contributing.md) sets up a clone of the repository, with its tests and its sandbox, and says what a pull
request needs.

## AI disclosure

Khaos is written by hand. AI (Claude) is a tool here, not an author of the code:

- **Design**: it helps shape a public API from the side of the developer who will use it (the code a game
  writes, the cases to cover, how other engines solve it), in `docs/design/`.
- **Documentation**: it helps write the guides and the XML documentation of the public API.
- **Questions**: it answers questions about a bug or the performance, and shows its sources.

It writes no code of the framework: no C#, no tests, no build scripts, no CI. Everything it writes is
reviewed, and a commit with AI-written changes says so with a `Co-Authored-By` line. The rules it follows are
in `CLAUDE.md`.

## Credits

Built on

- [SDL3]
- [SDL_image]
- [SDL_ttf]
- [SDL_mixer]

Inspired by

- [SFML](https://www.sfml-dev.org/)
- [LazyFoo](https://lazyfoo.net/index.php)
- [Sayers.SDL2.Core](https://github.com/JeremySayers/Sayers.SDL2.Core)
- [SDL3-CS](https://github.com/flibitijibibo/SDL3-CS)
- [Godot](https://godotengine.org/)
- [Unity](https://unity.com/)
- [MonoGame](https://monogame.net/)
- [raylib](https://www.raylib.com/)

[examples]: https://khaos.kappaduck.com/examples/
[demo]: https://khaos.kappaduck.com/demo/
[NuGet]: https://www.nuget.org/packages/KappaDuck.Khaos/
[SDL3]: https://www.libsdl.org/
[SDL_image]: https://github.com/libsdl-org/SDL_image
[SDL_mixer]: https://github.com/libsdl-org/SDL_mixer
[SDL_ttf]: https://github.com/libsdl-org/SDL_ttf
[SDL_Renderer]: https://wiki.libsdl.org/SDL3/CategoryRender
[Ludum Dare]: https://ludumdare.com/
[roadmap]: https://khaos.kappaduck.com/guides/roadmap.html
[khaos.kappaduck.com]: https://khaos.kappaduck.com
[rules]: https://khaos.kappaduck.com/rules/readme.html
