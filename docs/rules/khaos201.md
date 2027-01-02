# KHAOS201: The group of events needs three words

**Error**, when `[CustomEvents]` is on something else than a `readonly partial struct`.

Khaos completes this type for you, with the code that lets `OnEvent` read your events. These three words let it do so.

## Fix it

Put the cursor on the name, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor writes the words that are missing.

```csharp
public readonly record struct LanternLit(int Number);

[CustomEvents(typeof(LanternLit))]
public readonly partial struct PondEvents;
```

If the message is still there, look at where it is. The group cannot be inside another type, have a `<T>`, or start with `file`.

## What you see

```csharp
public readonly record struct LanternLit(int Number);

[CustomEvents(typeof(LanternLit))]
public readonly struct PondEvents;
```

```text
error KHAOS201: 'PondEvents' is marked [CustomEvents]; declare it as a readonly partial struct, not generic and not nested in another type
```

## Why

- **`partial`** lets Khaos write the rest of the type in a file of its own.
- **`readonly`** and **`struct`** make it a small value that never changes, like every event.

[Send your own event](../guides/events.md#send-your-own-event) shows how the group and its events work together.
