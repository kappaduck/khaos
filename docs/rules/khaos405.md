# KHAOS405: path of a file that has a name

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Suggestion     |
| Where    | Your game code |

## Cause

`Asset.Image`, `Asset.Text` or `Asset.Custom` is given the path of a file that a class marked `[AssetFolder]` already names.

## Why

The path works, but nothing checks it before your game runs. If you rename the file, your game still builds, and stops when it loads it. The
name comes from the file itself, so the build finds the mistake, and your editor proposes the name after the dot.

Khaos says nothing for a path that your code puts together, such as `$"assets/cards/{number}.png"`, nor for a file out of `assets/`. That is
what `Asset.Image` is for.

## Reported

```csharp
_duck = new Sprite(Assets.Load(Asset.Image("assets/duck.png")));
//                             ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ KHAOS405: 'assets/duck.png' has a name that the compiler checks; use 'Assets.Duck'
```

It is a suggestion, so your editor shows it, and a build does not.

## Fix

Use the name. A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) writes it for you, for this path or for all of them:

```csharp
_duck = new Sprite(Assets.Load(Assets.Duck));
```

## Suppressing

When you prefer paths. Your game works the same way.
