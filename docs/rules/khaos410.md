# KHAOS410: The placeholder can go

**Warning**, when an image is in its folder, and its `[PlaceholderImage]` is still there.

You drew it, and your game already shows it.

## Fix it

Remove the line of the image. Put the cursor on it, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor does it for you, for one image or for all those that are there.

```csharp
[AssetFolder("assets")]
internal static partial class Assets;
```

## What you see

```csharp
[AssetFolder("assets")]
[PlaceholderImage("assets/boss.png", 64, 64)]
internal static partial class Assets;
```

```text
warning KHAOS410: 'assets/boss.png' is there now; remove its [PlaceholderImage]
```

## Why

The line does nothing anymore. If the image went away one day, it would even hide it. You would see a checker, and no error.

An image of another kind counts too. With `boss.webp` in the folder, the name `Boss` is there.
