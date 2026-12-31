# Errors and warnings

When something in your game or its project would not work, Khaos tells you in your editor and in the build output, with a
code that starts with `KHAOS`. Each code has a page here that explains what happened and how to fix it.

## How the codes are grouped

The first digit says the topic, so you know where to look before you open the page.

| Codes | Topic | What it is about |
| :---- | :---- | :--------------- |
| `KHAOS0xx` | Your project | The browser version of your game, and what it needs to build |
| `KHAOS1xx` | The game | Your class that derives from `Game2D`, and how it starts |
| `KHAOS2xx` | Events | Your own events, with `[CustomEvents]` |
| `KHAOS3xx` | Input | The actions of your game, with `[InputActions]` |
| `KHAOS4xx` | Assets | The files of your game, their names and their loaders |
| `KHAOS5xx` | Drawing and mathematics | The canvas, the colors, the positions and the sizes |

And three levels:

- **Error**: your game does not build until you fix it.
- **Warning**: your game builds, but does not do what it seems to.
- **Suggestion**: your game works, and your editor shows a better way to write it. A build says nothing.

## Your project

Reported while your game builds, before anything runs. They all concern the browser version.

| Code | Level | What it means |
| :--- | :---- | :------------ |
| [`KHAOS001`](khaos001.md) | Error | Khaos has no browser version for your game's .NET version |
| [`KHAOS002`](khaos002.md) | Error | The `wasm-tools` workload and Khaos were made for different .NET releases |
| [`KHAOS003`](khaos003.md) | Error | The `wasm-tools` workload is not installed |

## The game

| Code | Level | What it means |
| :--- | :---- | :------------ |
| [`KHAOS101`](khaos101.md) | Warning | A game takes in its constructor what `Game2D` already gives it |
| [`KHAOS102`](khaos102.md) | Warning | A property of the game is read in its constructor, before it is ready |
| [`KHAOS103`](khaos103.md) | Warning | A method such as `Update` is not the one that Khaos calls |
| [`KHAOS104`](khaos104.md) | Warning | A method such as `Initialize` is `async void` |
| [`KHAOS105`](khaos105.md) | Warning | A game is built and never run |
| [`KHAOS106`](khaos106.md) | Warning | A hosted service is added, and Khaos never starts it |
| [`KHAOS107`](khaos107.md) | Warning | A member that `Initialize` gives still has a `= null!` |

## Events

| Code | Level | What it means |
| :--- | :---- | :------------ |
| [`KHAOS201`](khaos201.md) | Error | `[CustomEvents]` is not on a `readonly partial struct` |
| [`KHAOS202`](khaos202.md) | Error | A `[CustomEvents]` group has no events, or more than 255 |
| [`KHAOS203`](khaos203.md) | Error | An event in a `[CustomEvents]` group has the wrong shape |
| [`KHAOS204`](khaos204.md) | Error | An event in a `[CustomEvents]` group is listed twice or shares a name |
| [`KHAOS205`](khaos205.md) | Warning | A `[CustomEvents]` group has the name of a member of `CustomEvent` |

## Input

| Code | Level | What it means |
| :--- | :---- | :------------ |
| [`KHAOS301`](khaos301.md) | Error | `[InputActions]` is on more than one enum |
| [`KHAOS302`](khaos302.md) | Error | The `[InputActions]` enum has more than 64 actions |
| [`KHAOS303`](khaos303.md) | Error | An input action has no kind or two kinds |
| [`KHAOS304`](khaos304.md) | Warning | An input action has the name of a member of `InputActions` |
| [`KHAOS305`](khaos305.md) | Warning | Two input actions only differ by their upper and lower case |

## Assets

| Code | Level | What it means |
| :--- | :---- | :------------ |
| [`KHAOS401`](khaos401.md) | Error | An `[AssetFolder]` class cannot be completed |
| [`KHAOS402`](khaos402.md) | Error | No file gives this name |
| [`KHAOS403`](khaos403.md) | Error | Two files give the same name |
| [`KHAOS404`](khaos404.md) | Error | `Load` is given a path |
| [`KHAOS405`](khaos405.md) | Suggestion | The path of a file that has a name |
| [`KHAOS406`](khaos406.md) | Warning | The path of a file that is not there |
| [`KHAOS407`](khaos407.md) | Error | A name of the assets is read where the property of the game hides it |
| [`KHAOS408`](khaos408.md) | Error | A `[PlaceholderImage]` cannot be used |
| [`KHAOS409`](khaos409.md) | Warning | A placeholder image has no file yet |
| [`KHAOS410`](khaos410.md) | Warning | A placeholder image has its file |
| [`KHAOS411`](khaos411.md) | Error | An `[AssetLoader]` cannot be used |
| [`KHAOS412`](khaos412.md) | Error | Two loaders read the same extension |
| [`KHAOS413`](khaos413.md) | Warning | No loader reads this kind of file |
| [`KHAOS414`](khaos414.md) | Warning | Assets that nothing uses |

## Drawing and mathematics

| Code | Level | What it means |
| :--- | :---- | :------------ |
| [`KHAOS501`](khaos501.md) | Warning | A color of six digits, whose channels are not where they seem |
| [`KHAOS502`](khaos502.md) | Warning | What a method of a position, a rectangle or a color gives is not kept |
| [`KHAOS503`](khaos503.md) | Error | One coordinate of a position is set alone |
| [`KHAOS504`](khaos504.md) | Warning | `canvas.Push` without a `using` |

## Warnings that Khaos takes away

C# does not know that Khaos calls `Initialize` first. When one of its warnings is wrong for a game, Khaos takes it away.

| Code | The warning | When |
| :--- | :---------- | :--- |
| [`KHS101`](khs101.md) | CS8618, a member without its value | `Initialize` gives it |

## Turning a warning off

A warning can be silenced for one line with `#pragma warning disable KHAOS205` (with its code), or for the whole
project in your `.editorconfig`:

```ini
[*.cs]
dotnet_diagnostic.KHAOS205.severity = none
```

Each page says when silencing makes sense. Errors cannot be turned off: the game cannot be built without fixing
them.

> [!NOTE]
> Codes that start with `KHI` are rules for the source code of Khaos itself. You never see them in a game.
