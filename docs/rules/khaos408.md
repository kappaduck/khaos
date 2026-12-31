# KHAOS408: [PlaceholderImage] cannot be used

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Error          |
| Where    | Your game code |

## Cause

The path of a `[PlaceholderImage]` is not in the folder of its class, is not the one of an image, or is there twice. Or its size is below 1,
or its class has no `[AssetFolder]`.

## Why

A placeholder names an image that will be in the folder of its class, and Khaos draws a checker of its size until then.

## Reported

```csharp
[AssetFolder("assets")]
[PlaceholderImage("boss.png", 64, 64)]
//~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ KHAOS408: 'boss.png' is not in 'assets', the folder of 'Assets'; write its path from there
internal static partial class Assets;
```

## Fix

Write the path that the image will have, as your game loads it, and the size it will have in pixels:

```csharp
[PlaceholderImage("assets/boss.png", 64, 64)]
```

When only the folder is missing, a quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) writes it.

## Suppressing

Not possible: the name would not exist.
