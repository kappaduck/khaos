# KHAOS104: The game does not wait for this method

**Warning**, when `Initialize`, `Update` or another method of your game is `async void`.

Khaos calls it and goes on without waiting. What comes after the `await` runs later, in a place where nothing of Khaos can be used.

## Fix it

Do the slow work in a method that returns a `Task`, and send the answer as an event. First, say what the event is.

```csharp
public readonly record struct ScoresLoaded(int Best);

[CustomEvents(typeof(ScoresLoaded))]
public readonly partial struct PondEvents;
```

Then send it, and receive it in `OnEvent`.

```csharp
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

[Wait for something slow](../guides/events.md#wait-for-something-slow) explains each line.

## What you see

```csharp
protected override async void Initialize()
{
    string text = await File.ReadAllTextAsync("scores.txt");
    _best = int.Parse(text);
}
```

```text
warning KHAOS104: 'Initialize' is async void, so what follows its first await leaves the thread of the game; do the work in a method that returns a Task, and send what it gives with EventQueue.TryPush
```

## Why

A game does everything in one line, one thing after the other. That line is a *thread*. After an `await`, your code goes on in another one, beside the game.
If both touch the window or the drawing at the same time, they break in ways that are hard to find.

While you make your game, Khaos sees it and stops with a message. Once you share it, nobody checks anymore. An error after the `await` also closes the
game.

## When to turn it off

When nothing after the `await` uses Khaos, and nothing there can fail.

[Turn one off](readme.md#turn-one-off) shows how.
