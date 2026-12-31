# KHAOS202: [CustomEvents] group has no events or more than 255

| Item     | Value          |
| :------- | :------------- |
| Category | Events         |
| Severity | Error          |
| Where    | Your game code |

## Cause

A struct marked `[CustomEvents]` lists no event, or more than 255.

## Why

The events of a group are the `readonly record struct` types listed in `[CustomEvents]`. A group with none gives
`OnEvent` nothing to match.

A group keeps which of its events it holds in one byte, and 0 means it holds none. That leaves room for 255 events.

## Reported

```csharp
[CustomEvents]
public readonly partial struct ShopEvents;
//                             ~~~~~~~~~~ KHAOS202: 'ShopEvents' is marked [CustomEvents] but lists no
//                                        events; list them as [CustomEvents(typeof(MyEvent))]
```

```csharp
[CustomEvents(typeof(LevelStarted), typeof(LevelFinished), /* ... 254 more */)]
public readonly partial struct GameEvents;
//                             ~~~~~~~~~~ KHAOS202: 'GameEvents' holds 256 events; a group holds at most 255,
//                                        so split it in two
```

## Fix

List the events of the group:

```csharp
public readonly record struct ItemBought(int ItemId, int Price);

[CustomEvents(typeof(ItemBought))]
public readonly partial struct ShopEvents;
```

For too many, split them in two groups that each hold the events that belong together, such as `LevelEvents` and
`ShopEvents`. `OnEvent` reads each group by its own name.

## Suppressing

Not possible: fix the list, or remove `[CustomEvents]`.
