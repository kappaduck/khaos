# KHAOS103: Khaos never calls this method

**Warning**, when a method of your game looks like `Update`, `Draw` or another one of Khaos, and is not the same.

So nothing calls it. Your game runs, nothing moves, and nothing else tells you why.

## Fix it

Write the whole line as Khaos knows it, with `override`. Put the cursor on the name, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor does it for you.

```csharp
protected override void Update(GameTime time) => _kosmos.Position += new Vector2(60f * time.Delta, 0f);
```

If you do not need the method anymore, remove it.

## What you see

```csharp
private void Update() => _kosmos.Position += new Vector2(1f, 0f);
```

```text
warning KHAOS103: nothing calls 'Update', since it is not the one of Game2D; write 'protected override void Update(GameTime time)'
```

## Why

In some engines, a method named `Update` is enough. In C#, `override` is what says "this one replaces the one of `Game2D`". Without it, you have one more
method with the same name, and Khaos does not know about it.

The docs of C# say more about [`override`](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/override).
