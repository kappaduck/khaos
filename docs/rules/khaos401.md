# KHAOS401: [AssetFolder] class cannot be completed

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Error          |
| Where    | Your game code |

## Cause

A class marked `[AssetFolder]` is not `static partial`, is generic, is a `file` class or is inside another type. Or its folder is not `assets`
nor one inside it, or another class already has that folder.

## Why

Khaos writes the names of your files in the class itself, from a file of its own, so it has to be able to complete it. Two classes for one
folder would give each file two names.

## Reported

```csharp
[AssetFolder("assets")]
internal static class Assets;
//                    ~~~~~~ KHAOS401: 'Assets' is not a static partial class; declare it as one
```

## Fix

Declare the class with `static partial`, outside of any other type. A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) writes the words
that are missing:

```csharp
[AssetFolder("assets")]
internal static partial class Assets;
```

For a second class, give it a folder of its own, such as `[AssetFolder("assets/sprites")]`.

The path is the one your game loads, so it always starts with `assets`, whatever the folder is called in your project. To keep your files in
a folder with another name, set it in the `.csproj` of your game, and leave `[AssetFolder("assets")]` as it is:

```xml
<PropertyGroup>
  <KhaosAssetsDirectory>files/</KhaosAssetsDirectory>
</PropertyGroup>
```

## Suppressing

Not possible: the class would have no names.
