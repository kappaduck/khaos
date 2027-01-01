# KHAOS_TITLE

A game for the browser, made with [Khaos](https://khaos.kappaduck.com).

## Play it

```bash
dotnet workload install wasm-tools    # once on your computer
dotnet run --project MyGame.1
```

Open the address it prints. The first build can take a few minutes.

## Where things are

| | |
| :--- | :--- |
| `MyGame.1/Game.cs` | Your game. Start here |
| `MyGame.1/assets/` | Your images |
| `MyGame.1/appsettings.json` | Settings, such as the color around the game |
| `MyGame.1/wwwroot/` | The page around your game, and its colors |
| `Directory.Build.props` | The name of your game, its version and its author |
| `Directory.Packages.props` | The version of Khaos |

## Share it

```bash
dotnet publish MyGame.1 -c Release
```

Your game is `MyGame.1.zip`, in `MyGame.1/bin/Release/net11.0/publish/`. On [itch.io](https://itch.io), upload it as an HTML game.

## Learn more

- [Your first game](https://khaos.kappaduck.com/guides/getting-started.html) goes through this project, step by step.
- [The examples](https://khaos.kappaduck.com/examples/readme.html) each show one thing, with code to copy.
