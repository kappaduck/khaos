# Questions

The short answers to what people ask before they start. When your game does not work, look at [When something goes wrong](troubleshooting.md).

## Before you start

### Is it free?

Yes, and so is everything that it needs. There is no account, and no version that costs money.

### Can I sell my game?

Yes. The game is yours, and so is all of the money. Keep the [`licenses` folder](publishing.md#thank-the-others) that Khaos puts beside it.

### Do I have to know C#?

A little. If you have never written any, take a few of the [free lessons of Microsoft](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/tutorials/), then
make [your first game](getting-started.md). A game is a good reason to learn the rest.

### Is there an editor, with a scene and buttons?

No. Your game is code, in the editor that you already like. You see a change when you run the game, and [an image that you save](assets.md#change-an-image-while-you-play)
shows right away.

### Which computer do I need?

Windows 11 or Linux, in 64 bits. Khaos asks for very little, and an old laptop is enough to make a 2D game. You cannot write one on a Mac.

### Is it ready for a real game?

For a small game or a game jam, yes. For one that takes years, know that names can change until 1.0. Your game keeps the version that it started with, and
[you choose when to update](project-structure.md#update-khaos).

### I come from another engine. Will I be lost?

Less than you think. [One page](coming-from.md) puts the words of Unity, Godot, MonoGame and raylib beside those of Khaos.

## What it can do

### Can I make a 3D game?

Not yet. Khaos makes 2D games today, and 3D is on the [roadmap](roadmap.md#after-the-jam), after the game jam of April 2027.

### Can I play a sound, or write a text?

Not yet. The [roadmap](roadmap.md) says when.

### Where can people play my game?

On Windows, on Linux, and in the browser, which also works on a Mac and on a phone. There is no app for macOS or for a console.
One for Android is on the [roadmap](roadmap.md#after-the-jam), after the jam.

### How large is a game?

This is an almost empty one, with a single image. Your images come on top of it.

| For | In a zip |
| :--- | ---: |
| The browser | 4 MB |
| Windows or Linux | 15 MB |
| Windows or Linux, as [one native program](publishing.md#make-it-one-native-program) | 6 MB |

The player has nothing else to install.

### Can I use packages from NuGet?

Yes, as in any .NET program. In the browser, some of them do not work, such as those that open a file or start a thread. Try them there early.

### Can somebody read the code of my game?

Yes, with the right tool, as for nearly every game made in C#. [One native program](publishing.md#make-it-one-native-program) is much harder to read. Whatever
you choose, never leave a password in it.

## About Khaos

### Does it send something about me or my players?

No. Khaos sends nothing, and neither does your game, unless you write it. The `dotnet` command has
[its own telemetry](https://learn.microsoft.com/dotnet/core/tools/telemetry), which you can turn off.

### Is it made by an AI?

No. The code of the engine is written by hand. An AI helps with the ideas, the prototypes and the docs, and the readme says
[how it is used](https://github.com/kappaduck/khaos#how-ai-is-used).

### Why a duck?

[It has a name](about.md#kosmos), and a good reason to be there.

### My question is not here

Ask it in the [discussions](https://github.com/kappaduck/khaos/discussions). If you wonder, somebody else does too, and it may be on this page next time.
