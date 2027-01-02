# Errors

Khaos reads your code while you write it. When something would not work, it underlines it, and tells you with a code that starts with `KHAOS`.

Each code has a page here. It starts with how to fix it, then says why.

## How a message reads

```text
Game.cs(12,18): warning KHAOS103: nothing calls 'Update', since it is not the one of Game2D; write 'protected override void Update(GameTime time)'
```

It says the file, the line, how serious it is, what happens, and what to do. Many of them fix themselves. Put the cursor on the line, press
<kbd>Ctrl</kbd>+<kbd>.</kbd>, and choose what your editor proposes. The page of each code says when it can.

| Level | What it means |
| :--- | :--- |
| **Error** | Your game does not build until you fix it |
| **Warning** | It builds, and does something else than what you think |
| **Suggestion** | It works, and there is a better way. Only your editor shows it |

> [!TIP]
> C# has its own errors, such as `CS1061`. When there is a `KHAOS` beside one of them, read it first. It knows that you make a game.

## Your project

They come when you build for the browser, before anything runs.

| Code | Level | What happens |
| :--- | :--- | :--- |
| [`KHAOS001`](khaos001.md) | Error | Khaos has no browser version for your version of .NET |
| [`KHAOS002`](khaos002.md) | Error | The tools for the browser and Khaos come from two different releases |
| [`KHAOS003`](khaos003.md) | Error | The tools for the browser are not installed |

## The game

About the class of your game, and how it starts.

| Code | Level | What happens |
| :--- | :--- | :--- |
| [`KHAOS101`](khaos101.md) | Warning | The game asks for something that it already has |
| [`KHAOS102`](khaos102.md) | Warning | Something is read too early, while the game is still being created |
| [`KHAOS103`](khaos103.md) | Warning | A method such as `Update` is never called by Khaos |
| [`KHAOS104`](khaos104.md) | Warning | A method such as `Initialize` is `async void` |
| [`KHAOS105`](khaos105.md) | Warning | The game is built, and never starts |
| [`KHAOS106`](khaos106.md) | Warning | A hosted service is added, and nothing starts it |
| [`KHAOS107`](khaos107.md) | Warning | A `null!` is useless, and could hide a mistake |

## Events

About your own events, with `[CustomEvents]`.

| Code | Level | What happens |
| :--- | :--- | :--- |
| [`KHAOS201`](khaos201.md) | Error | The group is not a `readonly partial struct` |
| [`KHAOS202`](khaos202.md) | Error | The group has no event, or more than 255 |
| [`KHAOS203`](khaos203.md) | Error | A type cannot be an event |
| [`KHAOS204`](khaos204.md) | Error | An event is there twice, or two have the same name |
| [`KHAOS205`](khaos205.md) | Warning | The name of the group is already taken |

## Input

About the actions of your game, with `[InputActions]`.

| Code | Level | What happens |
| :--- | :--- | :--- |
| [`KHAOS301`](khaos301.md) | Error | There are two lists of actions |
| [`KHAOS302`](khaos302.md) | Error | There are more than 64 actions |
| [`KHAOS303`](khaos303.md) | Error | An action has no kind, or two |
| [`KHAOS304`](khaos304.md) | Warning | The name of an action is already taken |
| [`KHAOS305`](khaos305.md) | Warning | Two actions only differ by a capital letter |

## Assets

About the files of your game and their names.

| Code | Level | What happens |
| :--- | :--- | :--- |
| [`KHAOS401`](khaos401.md) | Error | Khaos cannot complete the class with the names |
| [`KHAOS402`](khaos402.md) | Error | No file has this name |
| [`KHAOS403`](khaos403.md) | Error | Two files have the same name |
| [`KHAOS404`](khaos404.md) | Error | `Load` gets a path, and wants a name |
| [`KHAOS405`](khaos405.md) | Suggestion | A path is used for a file that has a name |
| [`KHAOS406`](khaos406.md) | Warning | The file of this path is not there |
| [`KHAOS407`](khaos407.md) | Error | A name is read where there is no game yet |
| [`KHAOS408`](khaos408.md) | Error | A placeholder image cannot work |
| [`KHAOS409`](khaos409.md) | Warning | An image is still to draw |
| [`KHAOS410`](khaos410.md) | Warning | An image is drawn, and its placeholder can go |
| [`KHAOS411`](khaos411.md) | Error | Khaos cannot use this loader |
| [`KHAOS412`](khaos412.md) | Error | Two loaders read the same kind of file |
| [`KHAOS413`](khaos413.md) | Warning | No loader reads this kind of file |
| [`KHAOS414`](khaos414.md) | Warning | Nothing uses this file |

## Drawing and maths

About the canvas, the colors, the places and the sizes.

| Code | Level | What happens |
| :--- | :--- | :--- |
| [`KHAOS501`](khaos501.md) | Warning | A color has six digits, and is not the one that you think |
| [`KHAOS502`](khaos502.md) | Warning | A method gives a new value, and nobody keeps it |
| [`KHAOS503`](khaos503.md) | Error | A single part of a place is changed |
| [`KHAOS504`](khaos504.md) | Warning | A `Push` of the canvas has no `using` |

## Warnings that Khaos takes away

C# does not know that Khaos calls `Initialize` before anything else. When one of its warnings is wrong for a game, Khaos removes it, and you never see it.

| Code | The warning of C# | When |
| :--- | :--- | :--- |
| [`KHS101`](khs101.md) | `CS8618`, a field without a value | `Initialize` gives it one |

## Turn one off

A warning can be wrong for your game. Turn it off for one line, with its code.

```csharp
#pragma warning disable KHAOS414
```

For the whole game, write it in a file named `.editorconfig`, at the root of your project.

```ini
[*.cs]
dotnet_diagnostic.KHAOS414.severity = none
```

Each page says when it makes sense. An error cannot be turned off, since the game would not work without the fix.

[When something goes wrong](../guides/troubleshooting.md) is for the other problems, those without a code.
