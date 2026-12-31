# KHAOS104: a method of the game is async void

| Item     | Value          |
| :------- | :------------- |
| Category | Hosting        |
| Severity | Warning        |
| Where    | Your game code |

## Cause

Your game overrides a method such as `Initialize` or `Update` with `async void`.

## Why

Khaos calls the method and does not wait for it. The game goes on after the first `await`, and what follows runs later, on another thread.
Nothing of Khaos can be used there. While you develop, Khaos stops the game with a message. Once your game is published, that check is gone,
and the window or the drawing can break in a way that is hard to find. An exception there ends the program too.

## Reported

```csharp
protected override async void Initialize()
//                            ~~~~~~~~~~ KHAOS104: 'Initialize' is async void, so what follows its first await leaves the
//                                       thread of the game; do the work in a method that returns a Task, and send what it
//                                       gives with EventQueue.TryPush
{
    _scores = await LoadScoresAsync();
}
```

## Fix

Do the work in a method that returns a `Task`, and send the result to the game as an event. `EventQueue.TryPush` works from any thread, and
`OnEvent` runs on the one of the game:

```csharp
public readonly record struct ScoresLoaded(int Best);

[CustomEvents(typeof(ScoresLoaded))]
public readonly partial struct PondEvents;

protected override void Initialize() => _ = LoadScoresAsync();

protected override void OnEvent(Event e)
{
    if (e is CustomEvent { PondEvents: ScoresLoaded loaded })
        _best = loaded.Best;
}

private static async Task LoadScoresAsync()
{
    string text = await File.ReadAllTextAsync("scores.txt");
    EventQueue.TryPush(new ScoresLoaded(int.Parse(text)));
}
```

The [custom events example](../examples/events/custom-events/readme.md) shows it in a whole game.

## Not reported

An `async` method of your own.

## Suppressing

Only when nothing of Khaos is used after the `await`, and nothing there can fail.
