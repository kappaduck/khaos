# KHAOS103: a method looks like the one of the game and is not its override

| Item     | Value          |
| :------- | :------------- |
| Category | Hosting        |
| Severity | Warning        |
| Where    | Your game code |

## Cause

Your game has a private method named like one that Khaos calls, such as `Update`, `Draw` or `Initialize`, but with other parameters. And
nothing in your game calls it.

## Why

Khaos calls the methods of `Game2D` that your game overrides. In another engine, `private void Update()` may be enough. In Khaos it is one
more method, which nothing calls, so nothing moves and nothing says why.

## Reported

```csharp
internal sealed class PondGame() : Game2D(640, 360)
{
    private void Update() => _duck.Position += _speed;
    //           ~~~~~~ KHAOS103: nothing calls 'Update', since it is not the one of Game2D; write 'protected override void
    //                  Update(GameTime time)'
}
```

## Fix

Override the one of the game. A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) writes it for you:

```csharp
protected override void Update(GameTime time) => _duck.Position += _speed;
```

## Not reported

A method that your game calls, such as a `Draw(Layer layer)` of your own. A public one, which another class may call.

## Suppressing

There is no reason to: remove the method if you no longer need it.
