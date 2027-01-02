# KHAOS414: Nothing uses these files

**Warning**, when files are in the `assets` folder and your code never uses them.

Your game carries them, so it is larger for nothing. In a browser, the player waits for them.

## Fix it

Remove the files, or move them out of `assets`.

If your game does need them, and your code cannot show it, keep them with `[KeepAsset]`. It takes a file or a whole folder.

```csharp
[AssetFolder("assets")]
[KeepAsset("assets/levels")]
internal static partial class Assets;
```

## What you see

Your code uses `kosmos.png`, and `old-kosmos.png` is still beside it.

```text
warning KHAOS414: nothing uses these files of 'assets': 'old-kosmos.png'; remove them, or keep them with [KeepAsset]
```

You see it when you build, once for each folder. Some editors show it while you type too, and then <kbd>Ctrl</kbd>+<kbd>.</kbd> adds the `[KeepAsset]` for you.

## Why

Khaos looks for each name, such as `Assets.Kosmos`, and for each path in your code. A path that your code puts together, such as
`$"assets/levels/{_number}.txt"`, counts for its whole folder.

It cannot see a name that is written in a file, such as a level that says which image to load. That is when `[KeepAsset]` helps.

If the class is `public`, this warning never comes, since another project could use the names.

## When to turn it off

At the start of a game, when you have a whole pack of images and use three of them. Turn it on again before you share your game.

[Turn one off](readme.md#turn-one-off) shows how.
