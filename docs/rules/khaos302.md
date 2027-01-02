# KHAOS302: There are more than 64 actions

**Error**, when the enum with `[InputActions]` has more than 64 values.

It usually means that several of them do the same thing.

## Fix it

Put together those that go together. Four actions to move become one `[Stick]`, and an action can have several keys.

```csharp
[InputActions]
internal enum Controls
{
    [Stick(Scancode.A, Scancode.D, Scancode.W, Scancode.S)]
    Move,

    [Button(Scancode.Space)]
    [Button(GamepadButton.South)]
    Jump
}
```

## What you see

```text
error KHAOS302: 'Controls' holds 65 input actions; a game has at most 64
```

## Why

Khaos keeps what the player does in a single number of 64 digits, each one a 0 or a 1, with one for each action. Reading an action then costs almost nothing,
however often you do it.

[Three kinds of actions](../guides/actions.md#three-kinds-of-actions) helps you choose between `[Button]`, `[Axis]` and `[Stick]`.
