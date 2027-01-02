# Keep the high score

A player beats the score of yesterday, closes the game, and comes back tomorrow. The score should still be there. By the end of this page, it is, on a computer
and in the browser.

![The berries of the last round are lined up in a box. Further on, a golden ring waits at the place of the high score](../images/guides/high-score.webp)

The game is the one of [When your game grows](growing.md), where Kosmos catches berries. A golden ring now shows the berry to beat.

## Say what the game needs

On a computer, the score goes in a file. A web page has no files, and the browser keeps it in another way. The game should not care. It only wants to read a
number, and to write one.

Say so in `Pond`, with an [interface](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/interfaces). It is a promise, without the code that keeps
it.

```csharp
public interface IHighScoreStorage
{
    int Read();

    void Write(int score);
}
```

## Use it in the game

The game asks for it between its parentheses, and reads the score when it starts.

```csharp
public sealed class Game(IHighScoreStorage storage) : Game2D(960, 540)
```

```csharp
private int _highScore;
```

```csharp
// In Initialize
_highScore = storage.Read();
```

When a round ends, it writes the score if it is a better one.

```csharp
private void ShowResults()
{
    if (_round.Berries > _highScore)
    {
        _highScore = _round.Berries;
        storage.Write(_highScore);
    }

    _results.Berries = _round.Berries;
    _results.HighScore = _highScore;
    _screen = Screen.Results;
}
```

Write at the end of a round, or of a level, and not for each berry. A disk is slow, and the player would feel it. Do not wait for the end of the game either. In
a browser, people close the page, and nothing runs after that.

## On a computer

This class goes in `Pond.Desktop`. Each player has a folder for what the programs keep, and the score goes there.

```csharp
using Pond;

internal sealed class HighScoreFileStorage : IHighScoreStorage
{
    private static readonly string _folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData, Environment.SpecialFolderOption.Create),
        "Pond");

    private static readonly string _file = Path.Combine(_folder, "high-score.txt");

    public int Read()
    {
        try
        {
            return File.Exists(_file) && int.TryParse(File.ReadAllText(_file), out int score) ? score : 0;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return 0;
        }
    }

    public void Write(int score)
    {
        try
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(_file, $"{score}");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // The disk is full, or the file is locked
        }
    }
}
```

A disk can be full, and a file can be locked by another program. The two `catch` let the game go on, since nobody wants to lose a round for a score that was not
written.

Then `Program.cs` gives it to the game.

```csharp
using Pond;

KhaosApplicationBuilder builder = KhaosApplication.CreateBuilder(args);

builder.Services.AddSingleton<IHighScoreStorage, HighScoreFileStorage>();

return builder.Build<Game>().Run();
```

Play a round, close the game and start it again. The ring is there. To start over, delete the file.

| On | The file is |
| :--- | :--- |
| Windows | `%AppData%\Pond\high-score.txt` |
| Linux | `~/.config/Pond/high-score.txt` |

Never write it beside your game. Many players put games in a folder where a program cannot write, and a new version would replace it.

## In the browser

A browser has a small place where a website keeps texts, its *local storage*. This class calls it, and goes in `Pond.Web`.

```csharp
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

[SupportedOSPlatform("browser")]
internal static partial class LocalStorage
{
    public static string Read(string name)
    {
        try
        {
            return GetItem(name) ?? "";
        }
        catch (JSException)
        {
            return "";
        }
    }

    public static void Write(string name, string value)
    {
        try
        {
            SetItem(name, value);
        }
        catch (JSException)
        {
            // This website does not keep anything
        }
    }

    [JSImport("globalThis.localStorage.getItem")]
    private static partial string? GetItem(string name);

    [JSImport("globalThis.localStorage.setItem")]
    private static partial void SetItem(string name, string value);
}
```

These calls need one more line in `Pond.Web.csproj`.

```xml
<PropertyGroup>
  <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
</PropertyGroup>
```

Now keep the same promise, in the same project.

```csharp
using Pond;

internal sealed class HighScoreLocalStorage : IHighScoreStorage
{
    public int Read() => int.TryParse(LocalStorage.Read("high-score"), out int score) ? score : 0;

    public void Write(int score) => LocalStorage.Write("high-score", $"{score}");
}
```

The `Program.cs` of `Pond.Web` gives it to the game, as the other one does.

```csharp
using Pond;
using System.Runtime.Versioning;

[assembly: SupportedOSPlatform("browser")]

KhaosApplicationBuilder builder = KhaosApplication.CreateBuilder(args);

builder.Services.AddSingleton<IHighScoreStorage, HighScoreLocalStorage>();

return builder.Build<Game>().Run();
```

The line with `SupportedOSPlatform` is already there in a new game. It tells C# that this project runs only in a browser. Without it, your editor warns you that
`LocalStorage` does not work anywhere else.

The player can erase it at any time, with the rest of what the browser keeps. Some websites block it, and the two `catch` keep your game alive there, without a
high score.

That is all. There is no `if` in your game to know where it runs, and nothing to change in it the day you add another place.

> [!TIP]
> The game stops at once, and says `Unable to resolve service`? [One of the two `Program.cs`](startup.md#when-you-forget-one) does not give it yet.

## Show it

Khaos does not draw text yet, so show the score with what you have. Here, each berry of the round is in the box, and a ring is at the place of the high score.

```csharp
public sealed class Results : IDrawable
{
    public int Berries { get; set; }

    public int HighScore { get; set; }

    public void Draw(Canvas canvas)
    {
        canvas.Fill(new Rect(150f, 100f, 660f, 340f), Color.Black.WithOpacity(0.6f));

        for (int i = 0; i < Berries; i++)
            canvas.Fill(new Circle(PlaceOf(i), 16f), Color.Tomato);

        if (HighScore > 0)
            canvas.Draw(new Circle(PlaceOf(HighScore - 1), 22f), Color.Gold, 4f);
    }

    private static Point PlaceOf(int berry) => new(205f + (berry % 12 * 50f), 150f + (berry / 12 * 50f));
}
```

When the ring is on the last berry, it is a new record.

## Advanced

You can make a whole game without this part. Come back when you need it.

### Another score while you work

While you test, you do not want to lose your real high score. Give the game another one, in the `Program.cs` of `Pond.Desktop`.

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
