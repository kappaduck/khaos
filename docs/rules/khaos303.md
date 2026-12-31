# KHAOS303: input action has no kind or two kinds

| Item     | Value          |
| :------- | :------------- |
| Category | Input          |
| Severity | Error          |
| Where    | Your game code |

## Cause

A value of the enum marked `[InputActions]` has none of `[Button]`, `[Axis]` and `[Stick]`, or has two of them.

## Why

Each action is one kind: a button that is held or not, an axis from -1 to 1, or a stick that reads a direction. The
attribute gives that kind, and Khaos writes the property of the action from it. Without one, Khaos cannot tell what
`Actions.Jump` reads. With two, it cannot choose.

## Reported

```csharp
[InputActions]
internal enum Controls
{
    Jump,
//  ~~~~ KHAOS303: 'Jump' in 'Controls' has no kind; mark it [Button], [Axis] or [Stick]

    [Button(Scancode.Space)]
    [Stick(GamepadStick.Left)]
    Move
//  ~~~~ KHAOS303: 'Move' in 'Controls' is marked both [Button] and [Stick]; give it one kind
}
```

## Fix

Give the value one kind. A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) proposes the three, or which one to keep when it has two. Repeat the same attribute for more bindings: `[Stick(Scancode.A, Scancode.D, Scancode.W,
Scancode.S)]` then `[Stick(GamepadStick.Left)]`. For an action with no binding yet, write the attribute with nothing
inside, such as `[Button]`.

To jump with a button and move with a stick, declare two actions.

## Suppressing

Not possible: Khaos writes no property for the action until it has one kind. The other actions of the enum keep theirs.
