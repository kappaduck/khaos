# KHAOS304: The name of the action is taken

**Warning**, when an action has the name of something that `Actions` already has, such as `Button` or `Equals`.

Your game builds, and cannot read this action.

## Fix it

Name the action after what the player does.

```csharp
[InputActions]
internal enum Controls
{
    [Button(Scancode.Space)]
    Jump
}
```

## What you see

```csharp
[InputActions]
internal enum Controls
{
    [Button(Scancode.Space)]
    Button
}
```

```text
warning KHAOS304: 'Button' in 'Controls' has the name of a member of InputActions, so 'Actions.Button' reads that member instead of the action; rename the action
```

## Why

You read an action with `Actions` and its name. When two things have that name, C# takes the one that was there first, and it is not yours.
