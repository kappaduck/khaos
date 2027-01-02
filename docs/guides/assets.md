# Your files

Images, levels and texts go in the `assets` folder of your game. They travel with it everywhere, on Windows, on Linux and in the browser,
and you have nothing to set up.

## Each file has a name

Khaos reads the folder while your game builds, and gives a name to each file.

| The file | Its name in your code |
| :--- | :--- |
| `assets/logo.png` | `Assets.Logo` |
| `assets/birds/heron.png` | `Assets.Birds.Heron` |
| `assets/birds/water-lily.png` | `Assets.Birds.WaterLily` |
| `assets/levels/pond.txt` | `Assets.Levels.Pond` |

Load a file with its name, from `Initialize` on.

```csharp
Texture heron = Assets.Load(Assets.Birds.Heron);
```

Type `Assets.` and your editor shows them all. When you rename a file, each line that used the old name becomes an error, so you find it
before your players do. Press <kbd>Ctrl</kbd>+<kbd>.</kbd> on one of them, and your editor proposes the new name.

These names come from the class in `Assets.cs`, which [the template](project-structure.md) wrote for you.

```csharp
[AssetFolder("assets")]
internal static partial class Assets;
```

## Draw a level in a text file

A `.txt` file gives its text. You can draw a level with letters, and change it without touching the code. This is
`assets/levels/pond.txt`, where `o` is a lily pad and `D` is where Kosmos starts.

```text
..o.......o.
......o.....
.D.......o..
...o........
```

Read it letter by letter. Here, each one takes a square of 80 units.

```csharp
string pond = Assets.Load(Assets.Levels.Pond);
int row = 0;

foreach (ReadOnlySpan<char> line in pond.EnumerateLines())
{
    for (int column = 0; column < line.Length; column++)
    {
        Point place = new(column * 80f, row * 80f);

        if (line[column] == 'o')
            _lilies.Add(new Circle(place, 30f));
        else if (line[column] == 'D')
            _start = place;
    }

    row++;
}
```

A `.csv` file gives its text too.

## Use an image before it is drawn

You want to write the boss tonight, and draw it tomorrow. Say that its image is on its way, with the size that it will have.

```csharp
[AssetFolder("assets")]
[PlaceholderImage("assets/boss.png", 64, 64)]
internal static partial class Assets;
```

`Assets.Boss` exists, and your game shows a magenta checker in its place. Put the real image in the folder, and it replaces the checker.

![Kosmos faces a magenta checker, which becomes a large frog with teeth](../images/guides/placeholder.webp)

A warning reminds you of it in each build, until the image is there.

## Change an image while you play

Your images have *hot reload*. Run your game, open one of its images in a paint program, change it, and save. The game goes on, and shows the new image right
away. You do not stop it, and you do not build it again.

It is the best way to draw a character, since you see it move while you paint it.

> [!NOTE]
> It works only while you make your game, on your computer. The game that you share and the browser version do not look at your files.

## Which images to use

Take **PNG** when you do not know. Every paint program can write it, and it can be transparent.

PNG, JPEG, WebP, QOI, BMP, TGA and SVG files get a name. Khaos also opens GIF, ICO, CUR and ANI files, from their path.

```csharp
Texture icon = Assets.Load(Asset.Image("assets/icon.gif"));
```

Upper and lower case count in a path, on every system. So a game that works on your computer also works on the one of a friend.

> [!IMPORTANT]
> An image that you find on the internet belongs to someone. Read its license before you put it in your game. Some ask for your thanks in
> the credits, and some forbid you to sell the game.

## Advanced

You can make a whole game without this part. Come back when you need it.

### Choose a file while the game runs

Sometimes the name of a file depends on the game, such as the level that the player has reached. Put its path together with a
[`$` before the text](https://learn.microsoft.com/dotnet/csharp/language-reference/tokens/interpolated), and say what the file is with `Asset`.

```csharp
string pond = Assets.Load(Asset.Text($"assets/levels/pond-{_number}.txt"));
```

When `_number` is 2, it loads `assets/levels/pond-2.txt`.

| You write | You get |
| :--- | :--- |
| `Asset.Image(path)` | The `Texture` of an image |
| `Asset.Text(path)` | The text of a file |
| `Asset.Custom<Level, LevelLoader>(path)` | What [a loader of your own](#files-of-your-own) gives |
| `Asset.PlaceholderImage(path, 64, 64)` | The image, or a magenta checker until you draw it |

> [!WARNING]
> The build cannot check such a path. When the file is missing, the game stops with an `AssetLoadException` that gives its name.

When you already know all the files, put their names in a list and choose one. A missing file is then an error of the build again. Here, Kosmos
gets a hat at random.

```csharp
// In Initialize
Asset<Texture>[] hats = [Assets.Hats.Crown, Assets.Hats.Pirate, Assets.Hats.Straw];
Texture hat = Assets.Load(hats[Random.Shared.Next(hats.Length)]);
```

### Files of your own

For JSON, write three small classes. `Level` says what is in a file, `LevelLoader` says which files to read, and `GameJson` lets .NET
read them everywhere, even in the browser.

```csharp
internal sealed record Level(string Name, int Ducks);

[AssetLoader(".level.json")]
internal sealed class LevelLoader() : JsonAssetLoader<Level>(GameJson.Default.Level);

[JsonSerializable(typeof(Level))]
internal sealed partial class GameJson : JsonSerializerContext;
```

Every file that ends with `.level.json` now has a name, and gives a `Level`.

```json
{
  "Name": "The harbor",
  "Ducks": 12
}
```

```csharp
// assets/levels/harbor.level.json
Level harbor = Assets.Load(Assets.Levels.Harbor);
```

`GameJson` needs `using System.Text.Json.Serialization;` at the top of its file. The
[docs of .NET](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/source-generation) explain how it works.

For any other kind of file, read it yourself with `IAssetLoader`.

```csharp
[AssetLoader(".pond")]
internal sealed class PondLoader : IAssetLoader<Level>
{
    public Level Load(Stream file)
    {
        using StreamReader reader = new(file);
        string name = reader.ReadLine() ?? "No name";

        return new Level(name, 12);
    }
}
```

### Files that nothing uses

Your game carries the whole folder. When a file has a name that no code uses, a [warning](../rules/khaos414.md) tells you, so you can
remove an old drawing. A path such as `$"assets/levels/pond-{_number}.txt"` counts for its whole folder. If nothing in your code says which files
you need, keep them with this line.

```csharp
[AssetFolder("assets")]
[KeepAsset("assets/levels")]
internal static partial class Assets;
```
