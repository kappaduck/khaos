# KHAOS301: There are two lists of actions

**Error**, when two enums of your game have `[InputActions]`.

A game has one list, with everything that the player can do.

## Fix it

Put all the actions in the same enum, and remove the other one. Those of the menu and those of the game can live side by side.

```csharp
[InputActions]
internal enum Controls
{
    [Button(Scancode.Space)]
    Jump,

    [Button(Scancode.Enter)]
    Confirm
}
```

## What you see

```csharp
[InputActions]
internal enum Controls
{
    [Button(Scancode.Space)]
    Jump
}

[InputActions]
internal enum MenuControls
{
    [Button(Scancode.Enter)]
    Confirm
}
```

```text
error KHAOS301: 'MenuControls' is marked [InputActions], and so is 'Controls'; a game declares its input actions on one enum
```

## Why

You read an action with `Actions.Jump`. With two lists, Khaos could not know which one `Actions` is.

[Name what the player does](../guides/actions.md#name-what-the-player-does) shows how to start the list.
