# KHAOS205: The name of the group is taken

**Warning**, when a group of events has the name of something that `CustomEvent` already has, such as `TryGet` or `Equals`.

Your game builds, and `OnEvent` never finds the events of this group.

## Fix it

Give the group a name that says what its events are about.

```csharp
public readonly record struct LanternLit(int Number);

[CustomEvents(typeof(LanternLit))]
public readonly partial struct PondEvents;
```

## What you see

```csharp
public readonly record struct LanternLit(int Number);

[CustomEvents(typeof(LanternLit))]
public readonly partial struct TryGet;
```

```text
warning KHAOS205: 'TryGet' has the name of a member of CustomEvent, so 'CustomEvent { TryGet: … }' reads that member instead of the group; rename the group
```

## Why

In `OnEvent`, you read a group by its name, as in `CustomEvent { PondEvents: LanternLit lit }`. When two things have that name, C# takes the one that was
there first, and it is not yours.
