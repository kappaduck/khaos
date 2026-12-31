# KHAOS107: a member that Initialize gives has a null!

| Item     | Value          |
| :------- | :------------- |
| Category | Hosting        |
| Severity | Warning        |
| Where    | Your game code |

## Cause

A field or a property of the game starts with `= null!`, and `Initialize` gives it its value.

## Why

`null!` tells C# to trust you about a value that is not there yet. A game does not need it. Khaos calls `Initialize` before everything else,
so it takes the warning of C# away by itself ([KHS101](khs101.md)).

The `null!` even hides a mistake. The day `Initialize` forgets the member, C# says nothing, and the game stops with a
`NullReferenceException` while someone plays. Without it, the warning comes back at once.

## Reported

```csharp
internal sealed class PondGame() : Game2D(640, 360)
{
    private Sprite _duck = null!;
    //                   ~~~~~~~ KHAOS107: '_duck' needs no 'null!', since Initialize gives it its value; remove it

    protected override void Initialize() => _duck = new Sprite(Assets.Load(Assets.Duck));
}
```

## Fix

Remove it. A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) does it for you, for one member or for the whole project:

```csharp
private Sprite _duck;
```

## Not reported

A member that `Initialize` may miss, or that something reads before. C# would report it without its `null!`, so give it its value on every
path first. [KHS101](khs101.md) lists them.

## Suppressing

There is no reason to, removing it changes nothing in the game.
