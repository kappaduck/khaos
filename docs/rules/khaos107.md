# KHAOS107: This null! can go

**Warning**, when a field of your game starts with `= null!` and `Initialize` gives it its value.

You do not need it with Khaos, and it could hide a mistake one day.

## Fix it

Remove it. Put the cursor on it, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor does it for you, for one field or for all of them.

```csharp
private Sprite _kosmos;
```

## What you see

```csharp
private Sprite _kosmos = null!;

protected override void Initialize() => _kosmos = new Sprite(Assets.Load(Assets.Kosmos));
```

```text
warning KHAOS107: '_kosmos' needs no 'null!', since Initialize gives it its value; remove it
```

## Why

`null!` says to C# "trust me, the value comes later". Khaos already says it for you, since it calls `Initialize` before everything else.
[KHS101](khs101.md) explains how.

Now imagine that you remove the line of `Initialize` by accident. With `null!`, C# trusts you, and the game stops while someone plays. Without it, C# warns
you right away.
