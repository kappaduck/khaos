# What is Khaos?

Khaos is a .NET game engine for 2D games. You write your whole game in C#, and people play it on Windows, on Linux and in
their browser.

A game engine does the work that every game needs. It opens the window, reads the keyboard, the mouse and the gamepads, shows
your pictures, and keeps everything moving at the same speed on every computer. You write the part that makes the game yours.

## What a game looks like

```csharp
public sealed class Night() : Game2D(1280, 720)
{
    protected override void Initialize() => Background = Color.MidnightBlue;

    protected override void Draw(Canvas canvas, Frame frame)
        => canvas.Fill(new Circle(Mouse.Position, 60f), Color.LightYellow);
}
```

This is a whole game. A moon follows your mouse across the night sky.

- `Game2D(1280, 720)` gives the game its size. When the window grows, Khaos makes the picture larger with it.
- `Initialize` runs once, at the start. Here, it paints the sky.
- `Draw` makes the picture. Khaos calls it again and again, usually 60 times per second or more, and each of these pictures is
  called a *frame*. The moon moves because every frame draws it where the mouse is now.

## There is no editor

Unity and Godot come with an editor, where you place things with the mouse. Khaos does not. Your game is C# code, and you
write it in the program you like, such as Visual Studio, Rider or Visual Studio Code.

So there is nothing new to learn before you start, and your whole game is in files that you can read, search and keep in Git.

## What you can make today

You have shapes, images, a camera, the keyboard, the mouse and up to four gamepads. It is enough for a game such as
[Brickfall](../../demo/Brickfall/readme.md), which you can play in your browser.

There is no sound and no text yet. The [roadmap](roadmap.md) says when they come.

> [!WARNING]
> Khaos is young. Until 1.0, names can change from one version to the next, and your code may need a small change when you update.

## Where people play it

| | What they get |
| :--- | :--- |
| Windows 11 and Linux, 64 bits | A folder with your game inside. They have nothing else to install |
| The browser | A page to open, on your own website or on one such as [itch.io](https://itch.io) |

There is no app for macOS or iOS. Players on a Mac can play the browser version.

## Is it for you?

Khaos is a good choice when you want to write code, and make a 2D game that is quick to share.

Today, another engine fits better when you want to make a 3D game, sell an app on a phone, or build your levels in an editor.

Still not sure? The [questions](questions.md) of other people have short answers.

## Where to go next

- **You want to make a game now.** [Install Khaos](installation.md), then make [your first game](getting-started.md).
- **You have never written C#.** Microsoft has [free lessons for beginners](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/tutorials/).
  The first ones are enough to follow [your first game](getting-started.md).
- **You know another engine, or .NET.** [Coming from another engine](coming-from.md) puts the words you know next to those of Khaos.
- **You want to see it first.** The [examples](../examples/readme.md) run in your browser, with their code below.
- **You wonder who makes it, and why there is a duck.** [About Khaos](about.md) tells you.
