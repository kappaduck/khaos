# KHAOS025: path of a file that is not there

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Warning        |
| Where    | Your game code |

## Cause

`Asset.Image`, `Asset.Text` or `Asset.Custom` is given a path in `assets/`, and your project has no file there.

## Why

Your game builds, then throws an `AssetLoadException` when it loads the file. The path has a typo, the file was renamed or deleted, or its
upper and lower case differ, which Linux and the browser do not accept.

## Reported

```csharp
// assets/duck.png

_duck = new Sprite(Assets.Load(Asset.Image("assets/duk.png")));
//                                         ~~~~~~~~~~~~~~~~ KHAOS025: there is no file 'assets/duk.png'; add it, or correct its path
```

## Fix

Correct the path, or better, use the name of the file, which the compiler checks:

```csharp
_duck = new Sprite(Assets.Load(Assets.Duck));
```

For an image that is not drawn yet, name it with a `[PlaceholderImage]` (see [KHAOS013](khaos013.md)).

## Suppressing

When the file comes from elsewhere, such as another project, or your game writes it in `assets/` before it loads it.
