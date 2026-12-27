# KHAOS_TITLE

A [Khaos](https://github.com/kappaduck/khaos) game, on the desktop and in the browser from the same code.

| Folder                     | What it is                                                                                             |
| :------------------------- | :----------------------------------------------------------------------------------------------------- |
| `MyGame.1/`                  | The game: its code, its settings (`appsettings.json`) and its `assets/`.                               |
| `MyGame.1.Desktop/`          | Runs the game on Windows and Linux: `Program.cs` sets the settings and starts it.                      |
| `MyGame.1.Web/`              | Runs the game in the browser, the same way. `wwwroot/` holds its page: `index.html` and `css/app.css`. |
| `Directory.Packages.props` | The Khaos version, in one place for every project.                                                     |
| `Directory.Build.props`    | What every project shares: net11.0, nullable reference types, implicit usings.                         |

The game references `KappaDuck.Khaos`, and each app references the game. Khaos brings the rest to every
project (its native libraries, the Khaos global usings, the assets folder).

## Desktop

```bash
dotnet run --project MyGame.1.Desktop
dotnet publish MyGame.1.Desktop -c Release -r win-x64     # or linux-x64
```

## Browser

Once per machine: `dotnet workload install wasm-tools`.

```bash
dotnet run --project MyGame.1.Web
```

Then open the address it prints.

## Publish for a game jam

```bash
dotnet publish MyGame.1.Web -c Release
```

`MyGame.1.zip` appears in `MyGame.1.Web/bin/Release/net11.0/publish/`: upload it to itch.io as an
HTML game, with `index.html` at the root. itch.io compresses the files while it sends them.

Try the published game before you upload it, with a small web server:

```bash
dotnet tool install --global dotnet-serve
dotnet serve -d MyGame.1.Web/bin/Release/net11.0/publish/wwwroot -o
```

## Environments

The game runs in `Development` while you work on it, and in `Production` once published. Its settings are in
`MyGame.1/appsettings.json`, and those of one environment go in a file of their own, such as `appsettings.Development.json`.

```bash
dotnet run --project MyGame.1.Desktop -lp Staging     # try another environment
```

In the browser, the environment goes in the address, `http://localhost:KHAOS_HTTP_PORT/?arg=--environment&arg=Staging`.

[Configuration and environments](https://khaos.kappaduck.com/guides/configuration.html) says more.

## Program.cs

Each app has its own `Program.cs`: it builds the application, sets the settings and runs the game. Anything
only one platform needs, such as a link with the web page, goes there.
