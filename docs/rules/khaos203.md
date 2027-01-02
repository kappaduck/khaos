# KHAOS203: This type cannot be an event

**Error**, when a type in the list of `[CustomEvents]` is not a small value that never changes.

The end of the message says what is wrong with it.

## Fix it

| The message says | What to do |
| :--- | :--- |
| `is not a non-generic readonly record struct` | Write these three words. <kbd>Ctrl</kbd>+<kbd>.</kbd> does it for you |
| `holds 'Scores' of type …` | Carry numbers, texts and small values only, as below |
| `is less accessible than the group` | Make both `public`, or both `internal` |
| `has a name that the group uses` | Choose another name than `Cases` |

An event cannot carry a list. Send one event for each thing in it, and put them together where you receive them.

```csharp
public readonly record struct ScoreAdded(int Rank, int Score);

[CustomEvents(typeof(ScoreAdded))]
public readonly partial struct PondEvents;
```

## What you see

```csharp
public readonly record struct ScoresChanged(List<int> Scores);

[CustomEvents(typeof(ScoresChanged))]
public readonly partial struct PondEvents;
```

```text
error KHAOS203: 'ScoresChanged' in 'PondEvents' holds 'Scores' of type System.Collections.Generic.List<int>; an event holds only values and strings
```

## Why

An event waits a little between the moment you send it and the moment `OnEvent` reads it. If it carried a list, your game could change that list in between,
and the event would no longer say what happened. A small value is copied, so nobody can change it on the way.

[Why these three words](../guides/events.md#why-these-three-words) says what each one brings.
