# KHAOS101: a game takes in its constructor what Game2D already gives it

| Item     | Value          |
| :------- | :------------- |
| Category | Hosting        |
| Severity | Warning        |
| Where    | Your game code |

## Cause

The constructor of your game, a class that derives from `Game2D`, has a parameter of the same type as one of the
properties of `Game2D`: `Actions`, `Assets`, `Clock`, `Gamepads`, `Keyboard`, `Mouse`, `Players` or `Window`.

## Why

Your game already has them. The parameter receives the same object, so it is a second way to reach it. It is also a trap,
because your game is created before they are ready. The window opens later, for instance, so using it in the constructor
throws, and works only from `Initialize` on.

A service that needs one of them, such as a camera with the window, can still take it in its constructor. Only a game is
reported.

## Reported

```csharp
public sealed class PinballGame(Window window) : Game2D(800, 600)
//                                     ~~~~~~ KHAOS101: 'PinballGame' takes 'window' in its constructor, but Game2D
//                                            already gives it as Window; use Window from Initialize on
{
    protected override void Initialize() => window.Title = "Pinball";
}
```

## Fix

Remove the parameter and use the property. A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) does it, with the field that only kept
the parameter:

```csharp
public sealed class PinballGame() : Game2D(800, 600)
{
    protected override void Initialize() => Window.Title = "Pinball";
}
```

## Not reported

A value such as a `Color` or a `string`, even if `Game2D` has a property of that type. `Background` is a color of your
game, and the one you receive is another.

## Suppressing

There is no reason to: the property always holds the same object as the parameter.
