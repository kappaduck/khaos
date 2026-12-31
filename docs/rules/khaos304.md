# KHAOS304: input action is named like a member of InputActions

| Item     | Value          |
| :------- | :------------- |
| Category | Input          |
| Severity | Warning        |
| Where    | Your game code |

## Cause

A value of the enum marked `[InputActions]` has the name of a public member of `InputActions`, such as `Button`,
`Axis`, `Stick`, `Equals` or `ToString`.

## Why

The game reads an action through a property of `InputActions` named after it: `Actions.Jump`. When `InputActions`
already has a member with that name, C# picks that member, and the action is out of reach.

## Reported

```csharp
[InputActions]
internal enum Controls
{
    [Button(Scancode.Space)]
    Button
//  ~~~~~~ KHAOS304: 'Button' in 'Controls' has the name of a member of InputActions, so 'Actions.Button' reads that
//         member instead of the action; rename the action
}
```

## Fix

Name the action after what the player does, such as `Jump` or `Confirm`.

## Suppressing

Only if the game never reads the action. The settings still reach it by its name.
