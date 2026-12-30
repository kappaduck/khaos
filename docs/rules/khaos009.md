# KHAOS009: [InputActions] enum has more than 64 actions

| Item     | Value          |
| :------- | :------------- |
| Category | Input          |
| Severity | Error          |
| Where    | Your game code |

## Cause

The enum marked `[InputActions]` has more than 64 values.

## Why

Khaos keeps what every action of a player is doing in one 64-bit number, so reading an action costs a single test.
A game has at most 64 actions.

## Reported

```csharp
[InputActions]
internal enum Controls
//            ~~~~~~~~ KHAOS009: 'Controls' holds 65 input actions; a game has at most 64
{
    [Button(Scancode.A)]
    Action0,

    // ... 64 more
}
```

## Fix

Merge actions that do the same thing. One action can have several keys and buttons, so `MoveLeft` and `MoveRight`
become one `[Axis]`, and four directions become one `[Stick]`.

## Suppressing

Not possible: Khaos would refuse the actions when the game starts.
