# KHAOS404: Load wants a name, not a path

**Error**, when you give a text to `Assets.Load`, such as `"assets/ball.png"`.

C# adds `CS0411` on the same line, and both go away together.

## Fix it

Write the name of the file. Put the cursor on the path, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor does it for you.

```csharp
_ball = new Sprite(Assets.Load(Assets.Ball));
```

If the path depends on the game, say what the file is with `Asset`.

```csharp
Texture card = Assets.Load(Asset.Image($"assets/cards/{_number}.png"));
```

## What you see

```csharp
_ball = new Sprite(Assets.Load("assets/ball.png"));
```

```text
error KHAOS404: Load takes the name of a file, not its path; write 'Assets.Ball'
```

## Why

A name says two things that a path does not. The file is there, and it gives an image, or a text, or something else. So a mistake shows while you type, and
not when someone plays.

[Choose a file while the game runs](../guides/assets.md#choose-a-file-while-the-game-runs) has more about `Asset`.
