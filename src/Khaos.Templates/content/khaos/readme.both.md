# KHAOS_TITLE

A game for Windows, Linux and the browser, made with [Khaos](https://khaos.kappaduck.com).

## Play it

```bash
dotnet run --project MyGame.1.Desktop    # on your computer
dotnet run --project MyGame.1.Web        # in your browser, at the address it prints
```

The browser needs `dotnet workload install wasm-tools`, once on your computer. Its first build can take a few minutes.

## Where things are

| | |
| :--- | :--- |
| `MyGame.1/Game.cs` | Your game. Start here |
| `MyGame.1/assets/` | Your images |
| `MyGame.1/appsettings.json` | Settings, such as the color around the game |
| `MyGame.1.Desktop/` | Starts the game on Windows and Linux |
| `MyGame.1.Web/` | Starts the game in the browser. Its page is in `wwwroot/` |
| `Directory.Build.props` | The name of your game, its version and its author |
| `Directory.Packages.props` | The version of Khaos |

## Share it

### In a browser

```bash
dotnet publish MyGame.1.Web -c Release
```

Your game is `MyGame.1.zip`, in `MyGame.1.Web/bin/Release/net11.0/publish/`. On [itch.io](https://itch.io), upload it as an HTML game.

### On Windows and Linux

```bash
dotnet publish MyGame.1.Desktop -c Release -r win-x64      # on Windows
dotnet publish MyGame.1.Desktop -c Release -r linux-x64    # on Linux
```

Your game is in the `publish` folder that the command prints. Put the whole folder in a zip and share it. Players have nothing to
install.

## Learn more

- [Your first game](https://khaos.kappaduck.com/guides/getting-started.html) goes through this project, step by step.
- [The examples](https://khaos.kappaduck.com/examples/readme.html) each show one thing, with code to copy.
