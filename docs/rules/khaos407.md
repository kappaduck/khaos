# KHAOS407: the property of the game hides this name

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Error          |
| Where    | Your game code |

## Cause

The class of your game reads a name such as `Assets.Sprites.Duck` where there is no game yet, in a field with a value, a `static` member or a
`static` lambda.

## Why

In the class of your game, `Assets` is the property that loads, and it also has the names of your files. A property needs a game to read it
from. A field gets its value before the game is ready, and a `static` member belongs to no game, so C# stops there with CS0236 or CS0120.

The other classes do not have that property, so they read the names anywhere.

## Reported

```csharp
internal sealed class PondGame() : Game2D(640, 360)
{
    private readonly Asset<Texture> _duck = Assets.Sprites.Duck;
    //                                      ~~~~~~~~~~~~~~~~~~~ KHAOS407: 'Assets.Sprites.Duck' has no game to read 'Assets' from
    //                                                          here; read it from Initialize on, or write 'Pond.Assets.Sprites.Duck'
}
```

## Fix

Read the name in `Initialize`, where your game loads its files:

```csharp
internal sealed class PondGame() : Game2D(640, 360)
{
    private Sprite _duck;

    protected override void Initialize() => _duck = new Sprite(Assets.Load(Assets.Sprites.Duck));
}
```

For a list of names that never changes, write the namespace of your class before it, or keep the list in a class of its own:

```csharp
private static readonly Asset<Texture>[] Frames = [Pond.Assets.Sprites.Duck, Pond.Assets.Sprites.Frog];
```

A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) writes the namespace for you.

## Suppressing

Not possible: the code does not compile.
