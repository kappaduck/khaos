# Change your game without touching the code

Is the boss too strong? Are the ducks too slow? You find the right number by trying, and building the game again each time takes the fun away. Put
these numbers in a file, and change them there.

![The same pond three times. Twelve ducks, then a hundred and fifty small ones, then three huge ones, with the three numbers under each](../images/guides/settings.webp)

It is the same game three times. Only three numbers have changed.

## The file of your settings

Your game already has one, `Pond/appsettings.json`. Open it, and add a part for your own numbers.

```json
{
  "pond": {
    "ducks": 12,
    "speed": 150,
    "size": 1.5
  }
}
```

Each line has a name and a value, with a comma at the end of each one but the last. A text goes between quotes, a number does not, and yes or no is
`true` or `false`. This way to write is [JSON](https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/Scripting/JSON), and you can add a
comment after `//`.

## Read them in your game

Three steps, and you do the first two only once.

Say what is in the file with a class, `PondSettings.cs`. The value after `=` is the one to use when the file does not say.

```csharp
public sealed class PondSettings
{
    public int Ducks { get; set; } = 1;

    public float Size { get; set; } = 1f;

    public float Speed { get; set; } = 300f;
}
```

Say in `Program.cs` which part of the file fills it. There are two of these files, in `Pond.Desktop` and in `Pond.Web`.

```csharp
using Microsoft.Extensions.DependencyInjection;
using Pond;

KhaosApplicationBuilder builder = KhaosApplication.CreateBuilder(args);

builder.Services.Configure<PondSettings>(
    builder.Configuration.GetSection("pond"),
    binder => binder.ErrorOnUnknownConfiguration = true);

return builder.Build<Game>().Run();
```

`ErrorOnUnknownConfiguration` is long, and worth it. If you write `"duck"` in place of `"ducks"`, the game stops and tells you.

Now your game can ask for it, between the parentheses of its class. It comes in an `IOptions`, and its `Value` is your settings.

```csharp
using Microsoft.Extensions.Options;

public sealed class Game(IOptions<PondSettings> options) : Game2D(1280, 720)
{
    private readonly PondSettings _settings = options.Value;

    protected override void Initialize()
    {
        for (int i = 0; i < _settings.Ducks; i++)
            AddDuck();
    }
}
```

Every .NET app reads its settings this way, and it is called the [options pattern](https://learn.microsoft.com/dotnet/core/extensions/options). Any class that
your game gets [from `Program.cs`](startup.md#keep-the-high-score-everywhere) can ask for them too.

For another number, add a line in the file and one in the class. Khaos reads the file when the game starts, so start it again after a change.

## Try a value once

You do not even have to save the file. Write the name of the part, `:`, and the name of the value.

```bash
dotnet run --project Pond.Desktop -- --pond:ducks 150 --pond:size 0.5
```

In the browser, it goes at the end of the address.

```text
http://localhost:5123/?arg=--pond:ducks=150&arg=--pond:size=0.5
```

Send such a link to a friend, and ask which one is more fun.

## The settings of Khaos

Khaos has its own, in the same file. Write only those that you want to change. Upper and lower case do not count.

| Name | What it does | When you say nothing |
| :--- | :--- | :--- |
| `window:title` | The text in the title bar | The name of your game |
| `window:width`, `window:height` | [The size of the window](window.md#choose-the-size-of-the-window) | The size of your game |
| `window:fullscreen` | Opens over the whole screen | `false` |
| `window:resizable` | The player can drag its edges | `false` |
| `window:borderless` | No title bar | `false` |
| `window:display` | [The screen where it opens](window.md#choose-the-screen) | The main one |
| `graphics:scaling` | [How the game fits the window](scaling.md#when-the-shape-is-different) | `letterbox` |
| `graphics:letterboxColor` | The color of the bars around it | Black |
| `graphics:pixelArt` | [Keeps the pixels sharp](sprites.md#keep-the-pixels-sharp) | `false` |
| `graphics:vsync`, `graphics:maxFrameRate` | [How many pictures per second](game-loop.md#30-60-or-144-pictures-per-second) | One for each picture of the screen |
| `loop:pauseWhenMinimized` | [Stops when nobody is watching](game-loop.md#when-nobody-is-watching) | `true` |
| `input:actions` | [The keys of each action](actions.md#let-the-player-change-a-key) | Those of your code |
| `input:gamepads` | [The dead zone and the rumble](gamepads.md#change-it-for-every-gamepad) | 0.15, and full strength |
| `engine:videoDriver`, `engine:native` | [Talks to the engine](engine.md). You can forget them | `auto` |
| `logging:logLevel:default` | [How much the game writes in the logs](logs.md#choose-what-you-see) | `Information` |

In the file, `window:width` is `width` inside `window`.

```json
{
  "window": {
    "width": 1280,
    "fullscreen": true
  }
}
```

## Other values while you work

You always test the last level, and starting at the first one is slow. `appsettings.Development.json` is the same file, for you alone. Write in it only
what is different.

```json
{
  "pond": {
    "ducks": 3
  }
}
```

It counts when you run the game from your editor or with `dotnet run`, and it never leaves with the game that you publish.

## When something is wrong

Khaos checks its own settings when the game starts, and says what to fix.

```text
The setting window:width must be a whole number, but it is 'large'
```

Two mistakes are harder to see.

- **A typo in the name of a setting of Khaos does nothing.** With `"scalling"` in place of `"scaling"`, the game starts as if the line was not there. When
  a setting has no effect, read its name again.
- **A missing comma stops the game**, and the message gives a `LineNumber` that starts at 0. Line 4 of the message is line 5 of your editor, which also
  underlines the mistake in red.

## Advanced

You can make a whole game without this part. Come back when you need it.

### Refuse a wrong value

What if someone writes 9000 ducks? Say what is allowed on each number, and let .NET write the code that checks it.

```csharp
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

public sealed partial class PondSettings
{
    [Range(1, 500)]
    public int Ducks { get; set; } = 1;

    [Range(0.1, 10)]
    public float Size { get; set; } = 1f;

    public float Speed { get; set; } = 300f;

    [OptionsValidator]
    public sealed partial class Validator : IValidateOptions<PondSettings>;
}
```

Add it in `Program.cs`, after `Configure`.

```csharp
builder.Services.AddSingleton<IValidateOptions<PondSettings>, PondSettings.Validator>();
```

The game then stops before it starts.

```text
OptionsValidationException: Ducks: The field Ducks must be between 1 and 500.
```

The docs of .NET have [the other checks](https://learn.microsoft.com/dotnet/core/extensions/options-validation-generator), such as a text that cannot be empty.

### Ask for the settings alone

When many classes ask for the settings, `IOptions` and `Value` come back everywhere. This line in `Program.cs` takes them out once.

```csharp
builder.Services.AddSingleton(services => services.GetRequiredService<IOptions<PondSettings>>().Value);
```

Each class then asks for `PondSettings`, as in `Game(PondSettings settings)`.

### Which one wins

The same setting can be in several places. The first one of this list wins.

1. The command line, or the address of the page.
2. An environment variable that starts with `KHAOS_`, with two `_` in place of `:`, such as `KHAOS_POND__DUCKS`.
3. `appsettings.Development.json`, or the one of another environment.
4. `appsettings.json`.
5. Your code.

### Set them in your code

Some values belong to the game and not to a file. Set them in [`Program.cs`](startup.md#change-how-khaos-starts), and the file can still change them.

```csharp
builder.ConfigureWindow(window => window.Resizable = true)
       .ConfigureGraphics(graphics => graphics.PixelArt = true);
```

The [number of steps per second](game-loop.md#change-the-metronome) is only there, since a player who changes it changes the rules of the game.

### A version for your testers

*Development* is an environment, and your game has three. *Production* is the one that you publish, and *Staging* is between them, for the people who
test. Create `appsettings.Staging.json`, and publish with its name.

```bash
dotnet publish Pond.Web -c Release -p:KhaosEnvironment=Staging
```

The game then carries that file, and keeps the checks that Khaos makes while you work. Your code can ask where it runs, with
`builder.Environment.IsStaging()`.

### When the graphics card does not help

Khaos picks what draws best on each computer. If a player sees a black window, ask them to try another one.

```bash
Pond.exe --graphics:renderDriver opengl
```

The choices are `direct3d11`, `direct3d12`, `vulkan`, `opengl` and `software`, which is slow and works almost everywhere. When the computer does not
have the one that you ask for, the game still starts, with another.
