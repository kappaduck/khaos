# KHAOS504: This Push never ends

**Warning**, when you call `canvas.Push` without a `using`.

Everything that you draw after it moves too, and not only what you wanted.

## Fix it

Put what should move in a block. The push ends with it.

```csharp
using (canvas.Push(transform))
{
    canvas.Draw(_kosmos);
}
```

Or let the push last until the end of the method. Put the cursor on the line, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor writes this one.

```csharp
using RenderScope scope = canvas.Push(transform);
canvas.Draw(_kosmos);
```

## What you see

```csharp
canvas.Push(transform);
canvas.Draw(_kosmos);
```

```text
warning KHAOS504: what 'Push' gives is not disposed, so what it pushed never ends; write it in a 'using'
```

## Why

`Push` gives you something that says when to stop, and `using` uses it at the right moment. Without it, Khaos does not know.

While you make your game, Khaos stops it at the end of the picture to tell you. Once you share it, the game goes on and looks wrong.

[How to think of a push](../guides/transforms.md#how-to-think-of-a-push) shows a push at work.
