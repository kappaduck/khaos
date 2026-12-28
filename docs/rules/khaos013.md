# KHAOS013: no file gives this name

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Error          |
| Where    | Your game code |

## Cause

The code uses a name of a class marked `[AssetFolder]`, and no file of its folder gives that name. Or a game reads a name from its property
`Assets`, and it has no class marked `[AssetFolder]`. The compiler reports CS0117 or CS1061 at the same place.

## Why

Each name comes from a file, so a file that is missing is found while your game builds, not when a player gets there. The file was
renamed or deleted, the name has a typo, or the image is not drawn yet.

## Reported

```csharp
_boss = new Sprite(Assets.Load(Assets.Sprites.Boss));
//                                            ~~~~ KHAOS013: no file gives 'Assets.Sprites.Boss'; add it in 'assets/sprites',
//                                                 or put [PlaceholderImage] on 'Assets' until it is drawn
```

## Fix

When the message says that no class names the files, your game does not have the class that Khaos completes. Add it once, in a file
`Assets.cs`. A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) does it for you:

```csharp
[AssetFolder("assets")]
internal static partial class Assets;
```

Otherwise, add the file, or correct the name. The editor lists the names that exist after the dot.

When you renamed the file, open the quick actions of your editor on the name (<kbd>Ctrl</kbd>+<kbd>.</kbd>). It proposes the names of the folder that your code does
not use yet, and replaces the old one in the whole project.

For an image that is not drawn yet, say that it is on its way, with the size it will have. A quick action adds the line for you, and you only
change the size. Your game shows a magenta checker until the file is there:

```csharp
[AssetFolder("assets")]
[PlaceholderImage("assets/sprites/boss.png", 64, 64)]
internal static partial class Assets;
```

When the message says that no loader reads an extension, the file is there and Khaos does not know what to make of it. Write a loader for it
(see [Files of your own](../guides/assets.md#files-of-your-own)).

## Suppressing

Not possible: the name does not exist.
