# Errors and warnings

When something in your game or its project would not work, Khaos tells you in the build output, with a code that
starts with `KHAOS`. Each code has a page here that explains what happened and how to fix it.

## Build errors

Reported while your game builds, before anything runs. They all concern the browser version.

| Code | What it means |
| :--- | :------------ |
| [`KHAOS100`](khaos100.md) | Khaos has no browser version for your game's .NET version |
| [`KHAOS101`](khaos101.md) | The `wasm-tools` workload and Khaos were made for different .NET releases |
| [`KHAOS102`](khaos102.md) | The `wasm-tools` workload is not installed |

## Code errors

Errors in your game's code, shown in your editor as you type. Khaos cannot write the code your game relies on until
they are fixed.

| Code | What it means |
| :--- | :------------ |
| [`KHAOS001`](khaos001.md) | `[CustomEvents]` is not on a `readonly partial struct` |
| [`KHAOS002`](khaos002.md) | A `[CustomEvents]` group has no events |
| [`KHAOS003`](khaos003.md) | An event in a `[CustomEvents]` group has the wrong shape |
| [`KHAOS005`](khaos005.md) | An event in a `[CustomEvents]` group is listed twice or shares a name |
| [`KHAOS006`](khaos006.md) | A `[CustomEvents]` group has more than 255 events |
| [`KHAOS008`](khaos008.md) | `[InputActions]` is on more than one enum |
| [`KHAOS009`](khaos009.md) | The `[InputActions]` enum has more than 64 actions |
| [`KHAOS010`](khaos010.md) | An input action has no kind or two kinds |
| [`KHAOS012`](khaos012.md) | An `[AssetFolder]` class cannot be completed |
| [`KHAOS013`](khaos013.md) | No file gives this name |
| [`KHAOS014`](khaos014.md) | Two files give the same name |
| [`KHAOS015`](khaos015.md) | A `[PlaceholderImage]` cannot be used |
| [`KHAOS018`](khaos018.md) | `Load` is given a path |
| [`KHAOS019`](khaos019.md) | A name of the assets is read where the property of the game hides it |
| [`KHAOS020`](khaos020.md) | An `[AssetLoader]` cannot be used |
| [`KHAOS021`](khaos021.md) | Two loaders read the same extension |

## Code warnings

Warnings about your game's code, shown in your editor as you type: something that builds but does not do what it
seems to.

| Code | What it means |
| :--- | :------------ |
| [`KHAOS004`](khaos004.md) | A `[CustomEvents]` group has the name of a member of `CustomEvent` |
| [`KHAOS007`](khaos007.md) | A game takes in its constructor what `Game2D` already gives it |
| [`KHAOS011`](khaos011.md) | An input action has the name of a member of `InputActions` |
| [`KHAOS016`](khaos016.md) | A placeholder image has no file yet |
| [`KHAOS017`](khaos017.md) | A placeholder image has its file |
| [`KHAOS022`](khaos022.md) | No loader reads this kind of file |
| [`KHAOS023`](khaos023.md) | Assets that nothing uses |
| [`KHAOS025`](khaos025.md) | The path of a file that is not there |

## Code suggestions

Your game works, and your editor shows a better way to write it. A build says nothing.

| Code | What it means |
| :--- | :------------ |
| [`KHAOS024`](khaos024.md) | The path of a file that has a name |

## Turning a warning off

A warning can be silenced for one line with `#pragma warning disable KHAOS004` (with its code), or for the whole
project in your `.editorconfig`:

```ini
[*.cs]
dotnet_diagnostic.KHAOS004.severity = none
```

Each page says when silencing makes sense. Errors cannot be turned off: the game cannot be built without fixing
them.

> [!NOTE]
> Codes that start with `KHI` are rules for the source code of Khaos itself. You never see them in a game.
