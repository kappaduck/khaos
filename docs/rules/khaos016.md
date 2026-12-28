# KHAOS016: placeholder image has no file yet

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Warning        |
| Where    | Your game code |

## Cause

An image of a `[PlaceholderImage]` is still not in its folder.

## Why

Your game runs and shows a magenta checker in its place. The players would see it too, so the warning stays until the image is
drawn.

## Reported

```csharp
[AssetFolder("assets")]
[PlaceholderImage("assets/boss.png", 64, 64)]
//~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ KHAOS016: 'assets/boss.png' is not there yet, so the game shows a magenta checker
internal static partial class Assets;
```

## Fix

Draw the image and save it at that path. Nothing else changes in your code.

## Suppressing

While you work on the game, if the list is long. Turn it on again before you publish.
