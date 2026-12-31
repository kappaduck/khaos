# KHAOS414: assets that nothing uses

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Warning        |
| Where    | Your game code |

## Cause

Files of a class marked `[AssetFolder]` have a name, and no code of the project uses it. Khaos says it once for each folder, when your game
builds.

## Why

Your game carries every file of its assets, so a drawing that you replaced or a pack that you only tried makes it larger for nothing. In the
browser, the player waits for it.

Khaos sees the names, such as `Assets.Sprites.Duck`, and the paths written in the code, such as `Asset.Image("assets/duck.png")`. A path that your
code puts together, such as `$"assets/levels/{number}.txt"`, uses its whole folder, since Khaos cannot know which files it will open.

A `public` class is left out, since another project can use its names.

## Reported

```csharp
// assets/sprites/duck.png is used, assets/sprites/old-duck.png is not

[AssetFolder("assets")]
internal static partial class Assets;
//                            ~~~~~~ KHAOS414: nothing uses these files of 'assets/sprites': 'old-duck.png'; remove them, or
//                                   keep them with [KeepAsset]
```

## Fix

Remove the files, or move them out of `assets/`.

To keep a file or a whole folder whose path is not in your code, such as levels that a file of yours names, say it on the class:

```csharp
[AssetFolder("assets")]
[KeepAsset("assets/levels")]
internal static partial class Assets;
```

A quick action writes the line when your editor analyzes the whole solution. Otherwise, only the build shows this warning.

## Suppressing

At the start of a game, when most of a pack still waits for its code. Turn it on again before you publish.
