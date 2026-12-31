# KHAOS404: Load is given a path

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Error          |
| Where    | Your game code |

## Cause

`Assets.Load` is given a text, the path of a file. The compiler reports CS0411 at the same place.

## Why

`Load` takes the name of a file. The compiler checks a name, and knows from it what the file gives. A path is only checked when your game
runs.

## Reported

```csharp
_ball = new Sprite(Assets.Load("assets/ball.png"));
//                             ~~~~~~~~~~~~~~~~~ KHAOS404: Load takes the name of a file, not its path; write 'Assets.Ball'
```

## Fix

Use the name of the file. A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) writes it for you:

```csharp
_ball = new Sprite(Assets.Load(Assets.Ball));
```

For a file that your game finds while it runs, such as a sticker of the player, make a name from its path:

```csharp
Texture sticker = Assets.Load(Asset.Image("stickers/cat.png"));
```

## Suppressing

Not possible: the code does not compile.
