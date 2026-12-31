# KHAOS106: a hosted service never starts

| Item     | Value          |
| :------- | :------------- |
| Category | Hosting        |
| Severity | Warning        |
| Where    | Your game code |

## Cause

`AddHostedService` is called on the services of your game.

## Why

Khaos uses the services, the settings and the logs of `Microsoft.Extensions`, but not the Generic Host, which is what starts an
`IHostedService` or a `BackgroundService`. The service is registered, and nothing ever starts it.

## Reported

```csharp
KhaosApplicationBuilder builder = KhaosApplication.CreateBuilder(args);
builder.Services.AddHostedService<Presence>();
//               ~~~~~~~~~~~~~~~~~~~~~~~~~~ KHAOS106: Khaos does not start the hosted services, so nothing runs this one;
//                                          start its work from the game
```

## Fix

Register it as a plain service, and start its work from your game:

```csharp
builder.Services.AddSingleton<Presence>();
```

```csharp
internal sealed class PondGame(Presence presence) : Game2D(640, 360)
{
    protected override void Initialize() => presence.Start();
}
```

When the service is `IDisposable`, Khaos disposes it as your game ends.

## Suppressing

When a library asks for the registration and starts its work by itself.
