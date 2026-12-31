# KHAOS305: two input actions only differ by their case

| Item     | Value          |
| :------- | :------------- |
| Category | Input          |
| Severity | Warning        |
| Where    | Your game code |

## Cause

Two values of the enum marked `[InputActions]` have the same name with other upper and lower cases, such as `Jump` and `jump`.

## Why

C# tells them apart, and the settings of your game do not. `input:actions:jump` always changes the first one, so a player can never change
the keys of the second.

## Reported

```csharp
[InputActions]
internal enum Controls
{
    [Button(Scancode.Space)]
    Jump,

    [Button(Scancode.J)]
    jump
//  ~~~~ KHAOS305: 'jump' in 'Controls' only differs from 'Jump' by its case, so the settings always change 'Jump'; rename
//       one of them
}
```

## Fix

Give each action the name of what the player does, such as `Jump` and `DoubleJump`.

## Suppressing

Only when your game never reads its actions from the settings.
