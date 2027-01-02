# See what your game is doing

Kosmos has disappeared. Is the duck outside the pond, too small to see, or was it never created? You cannot guess it from the screen. Ask your game
to tell you, with a line of text at the right place. This is a *log*.

![A terminal with five lines. The level of each one has its color, green for info, gray for debug, yellow for warn and red for fail](../images/guides/logs.svg)

## Write a line

Your game asks for a logger, between the parentheses of its class.

```csharp
public sealed class Game(ILogger<Game> logger) : Game2D(1280, 720)
{
    protected override void Initialize()
    {
        AddDucks();
        logger.LogInformation("The pond has {Count} ducks", _ducks.Count);
    }
}
```

The word between the braces is a name that you choose, and the value comes after the text. With several names, give the values in the same order.

Another class can write too. Give it the logger of your game, as an `ILogger`.

```csharp
public sealed class Duck(Texture kosmos, ILogger logger)
```

## Say how serious it is

| You write | It shows | Use it for |
| :--- | :--- | :--- |
| `LogDebug` | `[debug]` | What helps you while you write the game, such as a place or a speed |
| `LogInformation` | `[info]` | What happens in a normal game, such as a new level |
| `LogWarning` | `[warn]` | Something strange, and the game goes on |
| `LogError` | `[fail]` | Something did not work, such as a score that is not saved |

When you catch an exception, give it first. The log then shows where it comes from.

```csharp
catch (IOException error)
{
    logger.LogError(error, "The best score could not be saved");
}
```

## Where to read them

- **On your computer**, in the terminal where you typed `dotnet run`, or in the black window that opens beside your game.
- **In the browser**, press <kbd>F12</kbd> and open **Console**. In Chrome and Edge, the `[debug]` lines are hidden until you check **Verbose** in the
  list of levels.

Khaos writes there too. Its first line says its version and what it draws with, and a warning tells you when something is missing.

## Write when something changes

`FixedUpdate` runs 60 times per second. A line in it gives you 3600 lines per minute, and nobody reads them. Write one when something happens.

```csharp
if (!Bounds.Contains(duck.Position))
    logger.LogWarning("A duck left the pond at {Place}", duck.Position);
```

To follow a number all the time, put it in the title of the window.

```csharp
Window.SetTitle($"Speed {_speed.Length():0}");
```

## Choose what you see

While you work, you see everything from `[debug]` up. The game that you publish starts at `[info]`. Change it in your [settings](settings.md), for all
of it or for one part.

```json
{
  "logging": {
    "logLevel": {
      "default": "Warning",
      "Pond": "Debug"
    }
  }
}
```

`Pond` is your game, and `default` is the rest. Here, you read all of your own lines, and only the warnings of Khaos. To see more only once, write
it after the command.

```bash
dotnet run --project Pond.Desktop -- --logging:logLevel:default Debug
```

## When a friend says that it does not work

On their computer, there is no terminal. Ask them to follow these steps on Windows.

1. Open the folder of the game, click in the address at the top, write `cmd` and press <kbd>Enter</kbd>.
2. Write this line, and press <kbd>Enter</kbd>.

   ```bash
   .\Pond.exe > log.txt 2>&1
   ```

3. Play until it breaks, and send `log.txt`, which is now in the folder.

On Linux, the line is `./Pond > log.txt 2>&1`. In the browser, they can copy what **Console** shows.

The file holds your logs, those of Khaos, and the error that closed the game. Most of the time, its last lines are enough.

If you have many friends, your game can also [write this file by itself](#keep-the-logs-in-a-file). They then only have to send it.

## Stop the game and look inside

A log answers a question that you already have. When you do not know what to ask, stop the game in the middle of your code.

1. Click in the margin, at the left of a line. A red dot appears, which is a *breakpoint*.
2. Start the game with <kbd>F5</kbd>. It stops just before that line.
3. Put the mouse on a name, and your editor shows its value.
4. <kbd>F10</kbd> goes to the next line, and <kbd>F5</kbd> lets the game go on.

The game does not jump forward when it goes on. However long you look, Khaos counts a quarter of a second at most.

Each editor has more to offer, such as a stop only when a number is negative. See the docs of
[Visual Studio](https://learn.microsoft.com/visualstudio/debugger/getting-started-with-the-debugger),
[Visual Studio Code](https://code.visualstudio.com/docs/csharp/debugging) or [Rider](https://www.jetbrains.com/help/rider/Debugging_Code.html).

## Advanced

You can make a whole game without this part. Come back when you need it.

### Keep the logs in a file

Khaos writes your logs in the terminal. To send them somewhere else, add a package. Khaos uses the logs of .NET, so the packages made for them work in
your game too.

Here is one that writes in a file, [NReco.Logging.File](https://github.com/nreco/logging). Add it to the desktop project, since a web page has no folder
to write in.

```bash
dotnet package add NReco.Logging.File --project Pond.Desktop
```

Then change `Program.cs` in `Pond.Desktop`.

```csharp
using NReco.Logging.File;
using Pond;

string log = Path.Combine(AppContext.BaseDirectory, "log.txt");

KhaosApplicationBuilder builder = KhaosApplication.CreateBuilder(args);
builder.Logging.AddFile(log, append: false);

try
{
    return builder.Build<Game>().Run();
}
catch (Exception error)
{
    File.AppendAllText(log, error.ToString());
    throw;
}
```

`log.txt` is now beside your game, and it starts over each time. The `catch` adds the error that closes the game, which is not in the logs. Without it,
the file stops just before the line that you are looking for.

Other packages write in a database, or send the errors to you over the Internet. Microsoft keeps
[a list of them](https://learn.microsoft.com/dotnet/core/extensions/logging/providers#third-party-logging-providers). When something leaves the computer
of a player, tell them first.

### A log that costs almost nothing

`LogDebug` prepares its values even when nobody sees the line. In code that runs in each frame, let .NET write a better one for you.

```csharp
public sealed partial class Game(ILogger<Game> logger) : Game2D(1280, 720)
{
    [LoggerMessage(Level = LogLevel.Debug, Message = "{Count} ducks are on the screen")]
    private partial void DucksDrawn(int count);
}
```

Call it with `DucksDrawn(_ducks.Count)`. The class and the method are `partial`, since .NET
[writes the rest](https://learn.microsoft.com/dotnet/core/extensions/logging/source-generation) while it builds.

### Change how a line looks

```json
{
  "logging": {
    "console": {
      "timestampFormat": "HH:mm:ss",
      "colorMode": "never"
    }
  }
}
```

An empty `timestampFormat` removes the time. `colorMode` is `auto`, `always` or `never`, and `auto` leaves the colors out of a file.

### Ask the graphics card to talk

When a game shows nothing on one computer, this line also shows what the libraries under Khaos tried.

```bash
.\Pond.exe --logging:logLevel:KappaDuck.Khaos.Native Debug > log.txt 2>&1
```
