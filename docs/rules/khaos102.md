# KHAOS102: Too early to use it

**Warning**, when the constructor of your game uses the window, the assets or another part of Khaos.

They are not ready yet at that moment. Your game would stop as soon as it starts.

## Fix it

Move the line to `Initialize`.

```csharp
internal sealed class PondGame() : Game2D(640, 360)
{
    protected override void Initialize() => Window.Title = "Pond";
}
```

## What you see

```csharp
internal sealed class PondGame : Game2D
{
    public PondGame() : base(640, 360) => Window.Title = "Pond";
}
```

```text
warning KHAOS102: 'Window' is not ready in the constructor of 'PondGame'; use it from Initialize on
```

## Why

Khaos creates your game, opens the window, then calls `Initialize`. Everything is ready from there. Before, `Actions`, `Assets`, `Clock`, `Gamepads`,
`Keyboard`, `Mouse`, `Players` and `Window` have nothing to give.

`Background`, `Bounds` and `Exit` work from the start, so you can use them in the constructor.
