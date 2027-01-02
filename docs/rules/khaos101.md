# KHAOS101: Your game already has it

**Warning**, when the constructor of your game asks for the window, the keyboard or another part of Khaos.

`Game2D` already gives them to your game, so you never have to ask. In the constructor, they are not even ready yet.

## Fix it

Remove the parameter, and use the property of the game. Put the cursor on the line, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor does it for you.

```csharp
internal sealed class PondGame() : Game2D(640, 360)
{
    protected override void Initialize() => Window.Title = "Pond";
}
```

Every game has these eight: `Actions`, `Assets`, `Clock`, `Gamepads`, `Keyboard`, `Mouse`, `Players` and `Window`.

## What you see

```csharp
internal sealed class PondGame(Window window) : Game2D(640, 360)
{
    protected override void Initialize() => window.Title = "Pond";
}
```

```text
warning KHAOS101: 'PondGame' takes 'window' in its constructor, but Game2D already gives it as Window; use Window from Initialize on
```

## Why

Khaos creates your game first, and opens the window after. Both `window` and `Window` are the same object, so the parameter only gives you a chance to
use it too early, and the game would stop.

Another class can still ask for it in its constructor, such as a camera that needs the window. Only your game gets this warning.
