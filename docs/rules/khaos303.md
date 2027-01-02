# KHAOS303: The action needs one kind

**Error**, when an action has none of `[Button]`, `[Axis]` and `[Stick]`, or has two of them.

Khaos cannot know what the action gives to your game.

## Fix it

Write one above the action. Put the cursor on its name, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor proposes them.

```csharp
[InputActions]
internal enum Controls
{
    [Button(Scancode.Space)]
    Jump,

    [Stick(Scancode.A, Scancode.D, Scancode.W, Scancode.S)]
    [Stick(GamepadStick.Left)]
    Move
}
```

The same one can be there several times, with other keys. To jump with a button and move with a stick, make two actions.

You do not know the key yet? Write `[Button]` with nothing after it.

## What you see

```csharp
[InputActions]
internal enum Controls
{
    Jump,

    [Button(Scancode.Space)]
    [Stick(GamepadStick.Left)]
    Move
}
```

```text
error KHAOS303: 'Jump' in 'Controls' has no kind; mark it [Button], [Axis] or [Stick]
error KHAOS303: 'Move' in 'Controls' is marked both [Button] and [Stick]; give it one kind
```

## Why

A button is down or up, an axis gives a number, and a stick gives a direction. So `Actions.Jump` does not give the same thing for each kind.
[Three kinds of actions](../guides/actions.md#three-kinds-of-actions) helps you choose.
