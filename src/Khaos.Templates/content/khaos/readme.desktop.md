# KHAOS_TITLE

A [Khaos](https://github.com/kappaduck/khaos) game for Windows and Linux.

| Path | What it is |
| :--- | :--------- |
| `MyGame.1/` | The game: its code, its settings (`appsettings.json`) and its `assets/`. |
| `Directory.Packages.props` | The Khaos version. |
| `Directory.Build.props` | net11.0, nullable reference types, implicit usings. |

```bash
dotnet run --project MyGame.1
dotnet publish MyGame.1 -c Release -r win-x64     # or linux-x64
```

## Environments

The game runs in `Development` while you work on it, and in `Production` once published. Its settings are in
`MyGame.1/appsettings.json`, and those of one environment go in a file of their own, such as `appsettings.Development.json`.

```bash
dotnet run --project MyGame.1 -lp Staging     # try another environment
```

[Configuration and environments](https://khaos.kappaduck.com/guides/configuration.html) says more.

## Adding the browser later

Make the same game again with both platforms:

```bash
dotnet new khaos --name MyGame.1 --output ../MyGame.1-both
```

Then copy your code, your `assets/` and your `appsettings.json` into its `MyGame.1/` folder. Leave `Program.cs` and
`MyGame.1.csproj` behind, since each of the two apps has its own.
