# KHAOS305: Two actions have almost the same name

**Warning**, when two actions only differ by a capital letter, such as `Jump` and `jump`.

C# sees two names, and the settings of your game see only one. So the player could never change the keys of the second.

## Fix it

Name each one after what it does.

```csharp
[InputActions]
internal enum Controls
{
    [Button(Scancode.Space)]
    Jump,

    [Button(Scancode.J)]
    DoubleJump
}
```

## What you see

```csharp
[InputActions]
internal enum Controls
{
    [Button(Scancode.Space)]
    Jump,

    [Button(Scancode.J)]
    jump
}
```

```text
warning KHAOS305: 'jump' in 'Controls' only differs from 'Jump' by its case, so the settings always change 'Jump'; rename one of them
```

## Why

The settings of .NET do not look at capital letters. Both actions are `input:actions:jump` there, and the first one always answers.

[Let the player change a key](../guides/actions.md#let-the-player-change-a-key) shows these settings.
