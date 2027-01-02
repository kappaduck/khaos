# KHAOS106: Nothing starts this service

**Warning**, when you call `AddHostedService` on the services of your game.

A hosted service is something that ASP.NET Core starts by itself. Khaos does not, so the service is there and never runs.

## Fix it

Add it as a normal service.

```csharp
builder.Services.AddSingleton<Presence>();
```

Then start its work from your game.

```csharp
internal sealed class PondGame(Presence presence) : Game2D(640, 360)
{
    protected override void Initialize() => presence.Start();
}
```

If the service is [`IDisposable`](https://learn.microsoft.com/dotnet/standard/garbage-collection/implementing-dispose), Khaos calls its `Dispose` when your
game ends.

## What you see

```csharp
builder.Services.AddHostedService<Presence>();
```

```text
warning KHAOS106: Khaos does not start the hosted services, so nothing runs this one; start its work from the game
```

## Why

Khaos uses the services, the settings and the logs of .NET. What starts an `IHostedService` or a `BackgroundService` is another part, the
[Generic Host](https://learn.microsoft.com/dotnet/core/extensions/generic-host), and a game does not have it.

## When to turn it off

When a library asks you to write this line, and starts its work in another way.

[Turn one off](readme.md#turn-one-off) shows how.
