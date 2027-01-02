# KHAOS202: The group has no event, or too many

**Error**, when `[CustomEvents]` has an empty list, or more than 255 events.

An empty group gives `OnEvent` nothing to read.

## Fix it

Put each event in the list, with `typeof`.

```csharp
public readonly record struct LanternLit(int Number);

[CustomEvents(typeof(LanternLit))]
public readonly partial struct PondEvents;
```

If you have more than 255, make two groups, such as `LevelEvents` and `ShopEvents`. `OnEvent` reads each one by its name.

## What you see

```csharp
[CustomEvents]
public readonly partial struct PondEvents;
```

```text
error KHAOS202: 'PondEvents' is marked [CustomEvents] but lists no events; list them as [CustomEvents(typeof(MyEvent))]
```

With too many, it says how many there are.

## Why

A group remembers which event it carries with a small number, from 0 to 255. The 0 means that it carries none, so 255 are left.
