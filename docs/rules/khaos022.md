# KHAOS022: no loader reads this kind of file

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Warning        |
| Where    | Your game code |

## Cause

A folder of a class marked `[AssetFolder]` has files that Khaos does not know, and no loader of your game reads their extension. Khaos says it
once for each extension.

## Why

Khaos names a file when it knows what the file gives. The other files have no name, and still go along with your game, which makes it larger
for nothing. It is often the source of a drawing, such as a `.psd`, or a file whose loader is not written yet.

## Reported

```csharp
// assets/levels/harbor.pond
// assets/levels/marsh.pond

[AssetFolder("assets")]
internal static partial class Assets;
//                            ~~~~~~ KHAOS022: 'assets/levels/harbor.pond' and 1 more have no name, since no loader reads '.pond';
//                                   write one with [AssetLoader], or move it out of the assets
```

## Fix

For a file that your game reads, write a loader (see [Files of your own](../guides/assets.md#files-of-your-own)):

```csharp
[AssetLoader(".pond")]
internal sealed class PondLoader : IAssetLoader<Pond>
{
    public Pond Load(Stream file) => new(file);
}
```

For a file that only helps you make the game, move it out of `assets/`.

## Suppressing

When your game opens these files by itself, with its own code or another library.
