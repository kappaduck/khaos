# KHAOS504: Push of the canvas has no using

| Item     | Value          |
| :------- | :------------- |
| Category | Graphics       |
| Severity | Warning        |
| Where    | Your game code |

## Cause

`canvas.Push` is called, and nothing keeps what it gives.

## Why

A push lasts until what it gives is disposed, which a `using` does at the end of its block. Without one, everything drawn after it moves
too. Khaos stops the game at the end of the frame to tell you, but only while you develop it. A published game goes on without a word.

## Reported

```csharp
canvas.Push(transform);
//~~~~~~~~~~~~~~~~~~~~ KHAOS504: what 'Push' gives is not disposed, so what it pushed never ends; write it in a 'using'
canvas.Draw(_duck);
```

## Fix

Say what the push is for, with a block:

```csharp
using (canvas.Push(transform))
{
    canvas.Draw(_duck);
}
```

Or keep it until the end of the method. A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) writes this one:

```csharp
using RenderScope scope = canvas.Push(transform);
canvas.Draw(_duck);
```

## Not reported

A scope that you keep in a variable and dispose by yourself. One that you drop on purpose with `_ =`.

## Suppressing

There is no reason to: the game would stop while you develop it.
