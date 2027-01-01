# KHAOS_TITLE

A game for Windows and Linux, made with [Khaos](https://khaos.kappaduck.com).

## Play it

```bash
dotnet run --project MyGame.1
```

## Where things are

| | |
| :--- | :--- |
| `MyGame.1/Game.cs` | Your game. Start here |
| `MyGame.1/assets/` | Your images |
| `MyGame.1/appsettings.json` | Settings, such as the color around the game |
| `Directory.Build.props` | The name of your game, its version and its author |
| `Directory.Packages.props` | The version of Khaos |

## Share it

```bash
dotnet publish MyGame.1 -c Release -r win-x64      # on Windows
dotnet publish MyGame.1 -c Release -r linux-x64    # on Linux
```

Your game is in the `publish` folder that the command prints. Put the whole folder in a zip and share it. Players have nothing to
install.

## Add the browser later

Create the game again, this time for every platform.

```bash
dotnet new khaos --name MyGame.1 --output ../MyGame.1-both
```

Then copy your code, your `assets/` and your `appsettings.json` into its `MyGame.1/` folder. Leave `Program.cs` and
`MyGame.1.csproj` behind, since the new game has its own.

## Learn more

- [Your first game](https://khaos.kappaduck.com/guides/getting-started.html) goes through this project, step by step.
- [The examples](https://khaos.kappaduck.com/examples/readme.html) each show one thing, with code to copy.
