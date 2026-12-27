# KHAOS_TITLE

A [Khaos](https://github.com/kappaduck/khaos) game for the browser.

| Path | What it is |
| :--- | :--------- |
| `MyGame.1/` | The game: its code, its settings (`appsettings.json`) and its `assets/`. |
| `MyGame.1/wwwroot/` | The page: `index.html` (the loading, Play and error screens) and `css/app.css`, the game's styles. Delete `index.html` for the default page. |
| `Directory.Packages.props` | The Khaos version. |
| `Directory.Build.props` | net11.0, nullable reference types, implicit usings. |

Once per machine: `dotnet workload install wasm-tools`.

```bash
dotnet run --project MyGame.1
dotnet publish MyGame.1 -c Release
```

`MyGame.1.zip` appears in `MyGame.1/bin/Release/net11.0/publish/`: upload it to itch.io as an HTML game.

Try the published game before you upload it, with a small web server:

```bash
dotnet tool install --global dotnet-serve
dotnet serve -d MyGame.1/bin/Release/net11.0/publish/wwwroot -o
```

## Environments

The game runs in `Development` while you work on it, and in `Production` once published. Its settings are in
`MyGame.1/appsettings.json`, and those of one environment go in a file of their own, such as `appsettings.Development.json`.

In the browser, the environment goes in the address, `http://localhost:KHAOS_HTTP_PORT/?arg=--environment&arg=Staging`.

[Configuration and environments](https://khaos.kappaduck.com/guides/configuration.html) says more.
