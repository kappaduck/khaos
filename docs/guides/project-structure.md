# What is in the project

`dotnet new khaos -o Pond` creates a folder with about twenty files. You only need a few of them to make a game.

## The files you will use

| File | What it is |
| :--- | :--- |
| `Pond.slnx` | The whole project. Open this one in your editor |
| `Pond/Game.cs` | Your game. Start here |
| `Pond/Duck.cs` | The ducks. Keep it, change it, or delete it with what uses it in `Game.cs` |
| `Pond/assets/` | Your images. Put a file here, and it goes with your game |
| `Pond/appsettings.json` | Settings that you change without touching the code |

Add as many classes and folders as you like in `Pond/`. Khaos does not ask for any order.

### Your images have a name

`Assets.cs` gives a name to each file of `assets/`. So `assets/kosmos.png` is `Assets.Kosmos` in your code, and
`assets/birds/heron.png` is `Assets.Birds.Heron`.

```csharp
Texture heron = Assets.Load(Assets.Birds.Heron);
```

Your editor completes these names while you type. If you rename or delete the image, your game does not build, and the error
[tells you why](../rules/khaos402.md). You find out now, not when a friend plays.
[Your files](assets.md) goes further, with levels and texts.

## Three projects, one game

```text
Pond/
├─ Pond/             your game
├─ Pond.Desktop/     starts it on Windows and Linux
└─ Pond.Web/         starts it in the browser
```

Your game is in `Pond`, and it does not start by itself. The other two start it, each in its own way, because a program for
Windows and a web page are not built the same. You write the game once, and both use it.

`Pond.Web/wwwroot/` is the page around your game in the browser, with its **Play** button. [You can change its colors and its words](page-style.md).

### If you need only one

You can also create a game for one place, which gives you a single project.

```bash
dotnet new khaos -o Pond --platform browser
dotnet new khaos -o Pond --platform desktop
```

The first one is a good choice for a game jam, where most people play in the browser.

## The files at the root

| File | What it is |
| :--- | :--- |
| `Directory.Build.props` | The name that players see, the version of your game and its author |
| `Directory.Packages.props` | The version of Khaos |
| `readme.md` | The commands to run your game and to share it |

### Update Khaos

Open `Directory.Packages.props` and change the number of `KhaosVersion`.

```xml
<KhaosVersion>0.1.0</KhaosVersion>
```

Every project of your game follows. Before you do it, read the [changelog](https://github.com/kappaduck/khaos/blob/main/changelog.md),
since names can change until 1.0.

## Start from an empty window

When you know your way around, you may not want the ducks.

```bash
dotnet new khaos -o Pond --empty
```

In Visual Studio, check **Empty game** in the last window, which also has the platform and the title. Here is everything that the
command accepts.

| Option | What it does |
| :--- | :--- |
| `--platform both`, `desktop` or `browser` | Where people play your game. It is `both` when you say nothing |
| `--title "Duck Pond"` | The name that players see |
| `--empty` | Starts without the ducks |
| `--aot` | Publishes the Windows or Linux game as [a native program](publishing.md#make-it-one-native-program). It needs the C++ tools of your system |
| `--khaos-version 0.1.0` | Takes another version of Khaos |

## No `using` for Khaos

You may notice that `Game.cs` has no `using` at the top. Everything in Khaos is ready in every file, and so are `Vector2` and what
you need for logs and services. Your editor proposes the names as you type.
