# KHAOS017: placeholder image has its file

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Warning        |
| Where    | Your game code |

## Cause

The image of a `[PlaceholderImage]` is in its folder. It can be of another kind, such as `boss.webp` for `assets/boss.png`, since both give the
name `Boss`.

## Why

Your game already shows the file, so the placeholder does nothing anymore. If the file went away one day, the placeholder would hide
it.

## Reported

```csharp
// assets/boss.png is there

[AssetFolder("assets")]
[PlaceholderImage("assets/boss.png", 64, 64)]
//~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ KHAOS017: 'assets/boss.png' is there now; remove its [PlaceholderImage]
internal static partial class Assets;
```

## Fix

Remove the attribute. A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) does it, for this image or for every one that is there.

## Suppressing

Never useful.
