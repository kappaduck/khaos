# KHAOS301: [InputActions] is on more than one enum

| Item     | Value          |
| :------- | :------------- |
| Category | Input          |
| Severity | Error          |
| Where    | Your game code |

## Cause

Two enums of the same project are marked `[InputActions]`.

## Why

A game has one set of input actions, read through `Actions` and `Players`. Each marked enum puts its set on the
assembly of the game, and with two sets Khaos cannot tell which one the game reads.

## Reported

```csharp
[InputActions]
internal enum Controls
{
    [Button(Scancode.Space)]
    Jump
}

[InputActions]
internal enum MenuControls
//            ~~~~~~~~~~~~ KHAOS301: 'MenuControls' is marked [InputActions], and so is 'Controls'; a game declares
//                         its input actions on one enum
{
    [Button(Scancode.Enter)]
    Confirm
}
```

## Fix

Move the values of the second enum into the first one. The actions of a menu and the actions of the game live side by
side, and the game reads the ones it needs where it needs them.

## Suppressing

Not possible: the game would stop when it starts.
