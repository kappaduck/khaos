# KHAOS204: Two events have the same name

**Error**, when the same event is twice in the list of `[CustomEvents]`, or when two events have the same name.

`OnEvent` could not tell which one you mean.

## Fix it

- **The same event is there twice.** Remove one. <kbd>Ctrl</kbd>+<kbd>.</kbd> does it for you.
- **Two events have the same name.** Give each one its own, such as `MenuOpened` and `GateOpened`.

```csharp
[CustomEvents(typeof(MenuOpened), typeof(GateOpened))]
public readonly partial struct PondEvents;
```

If both must keep their name, put them in two groups.

## What you see

```csharp
[CustomEvents(typeof(Menu.Opened), typeof(Gate.Opened))]
public readonly partial struct PondEvents;
```

```text
error KHAOS204: 'Pond.Gate.Opened' in 'PondEvents' has the same name as 'Pond.Menu.Opened'; rename one of them
```

## Why

The group keeps each event under its short name. Here, `Menu.Opened` and `Gate.Opened` would both be `Opened`.
