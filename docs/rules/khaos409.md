# KHAOS409: This image is still to draw

**Warning**, when an image with a `[PlaceholderImage]` is not in its folder yet.

Nothing is broken. It is a reminder, so the magenta checker does not reach your players.

## Fix it

Draw the image, and save it at the path of the message. Your code does not change.

## What you see

```csharp
[AssetFolder("assets")]
[PlaceholderImage("assets/boss.png", 64, 64)]
internal static partial class Assets;
```

```text
warning KHAOS409: 'assets/boss.png' is not there yet, so the game shows a magenta checker
```

## Why

Among fifty images, one is soon forgotten. This list, in each build, is everything that you still have to draw.

## When to turn it off

While you work, if the list is long. Turn it on again before you share your game.

[Turn one off](readme.md#turn-one-off) shows how.
