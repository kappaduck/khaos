# KHAOS408: This placeholder cannot work

**Error**, when something is wrong in `[PlaceholderImage]`.

The end of the message says what.

## Fix it

Write the path that the image will have, from `assets`, and its size in pixels.

```csharp
[AssetFolder("assets")]
[PlaceholderImage("assets/boss.png", 64, 64)]
internal static partial class Assets;
```

| The message says | What to do |
| :--- | :--- |
| `is not in 'assets'` | Add the folder at the start. <kbd>Ctrl</kbd>+<kbd>.</kbd> does it for you |
| `is not an image that Khaos names` | Use a `.png` |
| `has a size below 1` | Give the size that the image will have |
| `is there twice` | Remove one |
| `has no letter and no digit` | Choose a name with letters |
| `is in the folder of 'Birds'` | Move the line to that class |
| `which has no [AssetFolder]` | Add `[AssetFolder("assets")]` above the class |

## What you see

```csharp
[AssetFolder("assets")]
[PlaceholderImage("boss.png", 64, 64)]
internal static partial class Assets;
```

```text
error KHAOS408: 'boss.png' is not in 'assets', the folder of 'Assets'; write its path from there
```

## Why

Khaos gives a name to an image that does not exist yet, and draws a magenta checker in its place. It needs the path for the name, and the size for the
checker.

[Use an image before it is drawn](../guides/assets.md#use-an-image-before-it-is-drawn) shows one in a game.
