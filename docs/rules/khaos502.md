# KHAOS502: This line does nothing

**Warning**, when you call a method that gives a new value, and you do not keep it.

You think that something moved or changed color, and it did not.

## Fix it

Put the result somewhere, often where the value was. Put the cursor on the line, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor does it for you when it can.

```csharp
_area = _area.Offset(new Vector2(5f, 0f));
```

If you do not need the line, remove it.

## What you see

```csharp
_area.Offset(new Vector2(5f, 0f));
```

```text
warning KHAOS502: 'Offset' changes nothing by itself, it gives a new Rect; keep what it gives
```

## Why

A `Rect`, a `Point`, a `Color` or an `Angle` never changes, like a number. When you write `5 + 1`, the 5 is still a 5. In the same way, `Offset` leaves the
rectangle where it is, and gives you another one.
