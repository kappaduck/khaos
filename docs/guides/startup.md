# What starts your game

You write the game in `Pond`, and it does not start by itself. Two small files start it, `Program.cs` in `Pond.Desktop` and `Program.cs` in `Pond.Web`. This
page says what they do, and why you may want to write in them.

![Two boxes, Pond.Desktop and Pond.Web, each with its Program.cs. Each one starts the same game, and gives it its own way to keep the high score](../images/guides/startup.svg)

## Three steps

```csharp
return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();
```

| Step | What happens |
| :--- | :--- |
| `CreateBuilder(args)` | Khaos reads [your settings](settings.md) and prepares [the logs](logs.md) |
| `Build<Game>()` | Khaos gathers what your game needs |
| `Run()` | The game is created, the window opens, and it plays until the player leaves |

Between the first and the second, you can change how the game starts. Keep the builder in a variable, and there is room for your lines.

```csharp
KhaosApplicationBuilder builder = KhaosApplication.CreateBuilder(args);

// Your lines go here

return builder.Build<Game>().Run();
```

## Keep the high score everywhere

On a computer, the high score goes in a file. A web page has no files, and the browser keeps it in another way. The game should not care. It only wants to
read a number, and to write one.

Say so in `Pond`, with an [interface](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/interfaces). It is a promise, without the code that keeps
it.

```csharp
public interface IHighScoreStorage
{
    int Read();

    void Write(int score);
}
```

Your game asks for it between its parentheses, and uses it.

```csharp
public sealed class Game(IHighScoreStorage storage) : Game2D(1280, 720)
{
    private int _highScore;
    private int _score;

    protected override void Initialize() => _highScore = storage.Read();

    private void CatchDuck()
    {
        _score++;

        if (_score <= _highScore)
            return;

        _highScore = _score;
        storage.Write(_highScore);
    }
}
```

### On a computer

This class goes in `Pond.Desktop`. Each player has a folder for what the programs keep, and the score goes there.

```csharp
using Pond;

internal sealed class HighScoreFileStorage : IHighScoreStorage
{
    private readonly string _folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Pond");

    private string Name => Path.Combine(_folder, "high-score.txt");

    public int Read() => File.Exists(Name) && int.TryParse(File.ReadAllText(Name), out int score) ? score : 0;

    public void Write(int score)
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(Name, $"{score}");
    }
}
```

Then `Program.cs` hands it to the game.

```csharp
using Pond;

KhaosApplicationBuilder builder = KhaosApplication.CreateBuilder(args);

builder.Services.AddSingleton<IHighScoreStorage, HighScoreFileStorage>();

return builder.Build<Game>().Run();
```

The line says *when somebody asks for an `IHighScoreStorage`, give them a `HighScoreFileStorage`*. *Singleton* means that there is only one, for the whole game.

### In the browser

A browser has a small place for this, its *local storage*. Put the class `LocalStorage` of [the page of your game](web-page.md#keep-something-in-the-browser) in
`Pond.Web`, with its `AllowUnsafeBlocks` in `Pond.Web.csproj`. This one uses it.

```csharp
using Pond;

internal sealed class HighScoreLocalStorage : IHighScoreStorage
{
    public int Read() => int.TryParse(LocalStorage.Read("high-score"), out int score) ? score : 0;

    public void Write(int score) => LocalStorage.Write("high-score", $"{score}");
}
```

The `Program.cs` of `Pond.Web` hands it to the game, as the other one does.

```csharp
using Pond;
using System.Runtime.Versioning;

[assembly: SupportedOSPlatform("browser")]

KhaosApplicationBuilder builder = KhaosApplication.CreateBuilder(args);

builder.Services.AddSingleton<IHighScoreStorage, HighScoreLocalStorage>();

return builder.Build<Game>().Run();
```

The line with `SupportedOSPlatform` is already there in a new game. It tells C# that this project runs only in a browser. Without it, your editor warns you
that `LocalStorage` does not work anywhere else.

That is all. There is no `if` in your game to know where it runs, and nothing to change in it the day you add another place.

### When you forget one

The game stops at once, with a long message. Look for this part, which names what is missing.

```text
Unable to resolve service for type 'Pond.IHighScoreStorage' while attempting to activate 'Pond.Game'.
```

> [!NOTE]
> `Window`, `Keyboard`, `Mouse` and `Assets` are already in your game, so never ask for them between the parentheses. An `ILogger<Game>` is always ready
> too, and you can [ask for it](logs.md).

## Change how Khaos starts

The builder has one method for each part of Khaos. Call them in any order, before `Build`.

```csharp
builder.ConfigureWindow(window => window.Resizable = true)
       .ConfigureGraphics(graphics => graphics.PixelArt = true);
```

| Method | What you find in it |
| :--- | :--- |
| `ConfigureWindow` | [The window](window.md), such as its title, its size and fullscreen |
| `ConfigureGraphics` | [How the game fits the window](scaling.md), pixel art, and the pictures per second |
| `ConfigureLoop` | [The metronome](game-loop.md#change-the-metronome), and the pause when nobody is watching |
| `ConfigureInput` | [The sticks and the rumble](gamepads.md#change-it-for-every-gamepad) |
| `ConfigureLogging` | [The logs](logs.md) to keep |
| `ConfigureEngine` | [How you talk to the engine](engine.md). You can forget this one |

### In the code or in the file

Nearly all of it can go in [`appsettings.json`](settings.md) too. When a value is in both, the file wins.

| It is | Put it in |
| :--- | :--- |
| A number that you try again and again, such as the speed of a boss | `appsettings.json` |
| Something that a player may want to change, such as fullscreen | `appsettings.json` |
| A part of your game that nobody should touch, such as `FixedRate` | The code, in `Program.cs` |
| Different on a computer and in a browser | The code, in the `Program.cs` of each one |

## Advanced

You can make a whole game without this part. Come back when you need it.

### Write it once for both

When the two `Program.cs` have the same lines, give them a name. An
[extension](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/extension-methods) adds your own method to the builder. This
class goes in `Pond`.

```csharp
public static class PondExtensions
{
    extension(KhaosApplicationBuilder builder)
    {
        public KhaosApplicationBuilder ConfigurePond()
            => builder.ConfigureGraphics(graphics => graphics.PixelArt = true)
                      .ConfigureLoop(loop => loop.FixedRate = 120);
    }
}
```

Each `Program.cs` then calls it as it calls the methods of Khaos.

```csharp
return KhaosApplication.CreateBuilder(args)
                       .ConfigurePond()
                       .Build<Game>()
                       .Run();
```

### Something else while you work

While you test, you do not want to lose your real high score. Give the game another one.

```csharp
internal sealed class HighScoreTestStorage : IHighScoreStorage
{
    public int Read() => 3;

    public void Write(int score)
    {
    }
}
```

```csharp
if (builder.Environment.IsDevelopment())
    builder.Services.AddSingleton<IHighScoreStorage, HighScoreTestStorage>();
else
    builder.Services.AddSingleton<IHighScoreStorage, HighScoreFileStorage>();
```

`IsDevelopment` is true with `dotnet run` and in your editor, and false in the game that you publish.

### When the game ends

`Shutdown` runs first, in your game. Khaos then calls `Dispose` on each service that is
[`IDisposable`](https://learn.microsoft.com/dotnet/standard/garbage-collection/implementing-dispose), and closes the window. `Run` gives 0 when all went
well.

In a browser, `Run` comes back right away and the game goes on, so a line after it does not wait for the end.

### Coming from ASP.NET Core

It is the same builder, with the same services, settings, environments and logs. One thing is different. Khaos does not start the hosted services, so
`AddHostedService` [does nothing](../rules/khaos106.md). Start that work in `Initialize`.
