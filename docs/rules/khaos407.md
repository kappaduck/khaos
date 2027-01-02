# KHAOS407: There is no game yet to read this name

**Error**, when a field of your game uses a name such as `Assets.Birds.Heron` where it is declared.

At that moment, your game does not exist yet. C# adds `CS0236` or `CS0120` on the same line, and both go away together.

## Fix it

Move it to `Initialize`.

```csharp
internal sealed class PondGame() : Game2D(640, 360)
{
    private Sprite _heron;

    protected override void Initialize() => _heron = new Sprite(Assets.Load(Assets.Birds.Heron));
}
```

If you want a list of names that never changes, write the namespace first. Put the cursor on the name, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor does it for you.

```csharp
private static readonly Asset<Texture>[] _birds = [Pond.Assets.Birds.Heron, Pond.Assets.Birds.Swan];
```

## What you see

```csharp
internal sealed class PondGame() : Game2D(640, 360)
{
    private readonly Asset<Texture> _heron = Assets.Birds.Heron;
}
```

```text
error KHAOS407: 'Assets.Birds.Heron' has no game to read 'Assets' from here; read it from Initialize on, or write 'Pond.Assets.Birds.Heron'
```

## Why

In your game, two things are called `Assets`. One is the class with the names of your files. The other belongs to the game, and loads them. C# takes the one
of the game, and there is no game yet.

Your other classes have only the first one, so they can use the names anywhere.
