# KHAOS503: Change the whole value

**Error**, when you change only one part of a place, a size or a color, such as `_kosmos.Position.X`.

C# adds `CS1612` or `CS8852` on the same line, and both go away together.

## Fix it

To move something, add a `Vector2`.

```csharp
_kosmos.Position += new Vector2(5f, 0f);
```

To change one part and keep the others, use [`with`](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/with-expression).

```csharp
_kosmos.Position = _kosmos.Position with { X = 5f };
```

Put the cursor on the line, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor writes the right one.

## What you see

```csharp
_kosmos.Position.X += 5f;
```

```text
error KHAOS503: '_kosmos.Position.X' cannot be set alone; give '_kosmos.Position' a whole new value
```

## Why

`_kosmos.Position` gives you a copy of the place. If C# let you change the `X` of that copy, Kosmos would stay where it is, and you would look for a long
time.

A `Vector2` of your own, in a field or a variable, can change one part at a time. So `_speed.X += 5f` is fine.

[A place and a move](../guides/maths.md#a-place-and-a-move) explains `Point` and `Vector2`.
