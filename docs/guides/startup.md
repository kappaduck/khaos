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

## Give something to your game

A computer has files, and a web page has none. So [the high score](high-score.md) is not kept the same way in both, and the game should not care. It asks for what
it needs between its parentheses.

```csharp
public sealed class Game(IHighScoreStorage storage) : Game2D(960, 540)
```

Each `Program.cs` gives its own. This is the one of `Pond.Desktop`.

```csharp
builder.Services.AddSingleton<IHighScoreStorage, HighScoreFileStorage>();
```

The line says *when somebody asks for an `IHighScoreStorage`, give them a `HighScoreFileStorage`*. What you give this way is a *service*, and *singleton* means
that there is only one, for the whole game.

Take a service for what is different on a computer and in a browser, or while you work. For the rest, such as a `Round` or a `Duck`, write `new` in your game.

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

### When the game ends

`Shutdown` runs first, in your game. Khaos then calls `Dispose` on each service that is
[`IDisposable`](https://learn.microsoft.com/dotnet/standard/garbage-collection/implementing-dispose), and closes the window. `Run` gives 0 when all went
well.

In a browser, `Run` comes back right away and the game goes on, so a line after it does not wait for the end.

### Coming from ASP.NET Core

It is the same builder, with the same services, settings, environments and logs. One thing is different. Khaos does not start the hosted services, so
`AddHostedService` [does nothing](../rules/khaos106.md). Start that work in `Initialize`.
