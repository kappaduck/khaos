# KHAOS102: a property of the game is read in its constructor

| Item     | Value          |
| :------- | :------------- |
| Category | Hosting        |
| Severity | Warning        |
| Where    | Your game code |

## Cause

The constructor of your game reads one of these properties: `Actions`, `Assets`, `Clock`, `Gamepads`, `Keyboard`, `Mouse`, `Players` or
`Window`.

## Why

Khaos creates your game first, then opens its window and gives it the rest. Until `Initialize`, these properties throw, so your game would
stop as it starts.

## Reported

```csharp
internal sealed class PondGame : Game2D
{
    public PondGame() : base(640, 360) => Window.Title = "Pond";
    //                                    ~~~~~~ KHAOS102: 'Window' is not ready in the constructor of 'PondGame'; use it from
    //                                           Initialize on
}
```

## Fix

Move the line to `Initialize`:

```csharp
internal sealed class PondGame() : Game2D(640, 360)
{
    protected override void Initialize() => Window.Title = "Pond";
}
```

## Not reported

`Background`, `Bounds` and `Exit`, which work from the start. A property inside a lambda, which can run later.

## Suppressing

There is no reason to: the property throws.
