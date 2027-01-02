# KHAOS402: No file has this name

**Error**, when your code uses a name such as `Assets.Birds.Heron`, and the file is not in the `assets` folder.

The file has another name, it is somewhere else, or it does not exist yet. C# often adds `CS0117` or `CS1061` on the same line, and both go away together.

## Fix it

Type the name again up to the last dot. Your editor shows the names that exist.

- **You renamed the file.** Put the cursor on the old name and press <kbd>Ctrl</kbd>+<kbd>.</kbd>. Your editor proposes the new one, and changes it everywhere.
- **The file is not in the folder.** Put it there. The message says which folder.
- **The image is not drawn yet.** Add this line with its size. Your game shows a magenta checker until you draw it.

```csharp
[AssetFolder("assets")]
[PlaceholderImage("assets/birds/heron.png", 64, 64)]
internal static partial class Assets;
```

- **The message says that no class names the files.** The file `Assets.cs` is missing. Press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor adds the class.
- **The message says that no loader reads it.** Khaos does not know this kind of file. [Files of your own](../guides/assets.md#files-of-your-own) shows how
  to teach it.

## What you see

```csharp
_heron = new Sprite(Assets.Load(Assets.Birds.Heron));
```

```text
error KHAOS402: no file gives 'Assets.Birds.Heron'; add it in 'assets/birds', or put [PlaceholderImage] on 'Assets' until it is drawn
```

## Why

Each name comes from a file. When the file goes away, its name goes too, and your game does not build. You find out now, and not when someone plays.

[Each file has a name](../guides/assets.md#each-file-has-a-name) shows how the names are made.
