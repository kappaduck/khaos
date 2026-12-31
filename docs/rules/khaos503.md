# KHAOS503: one part of a value is set alone

| Item     | Value          |
| :------- | :------------- |
| Category | Mathematics    |
| Severity | Error          |
| Where    | Your game code |

## Cause

The code sets `X`, `Y`, `Width`, `R` or another part of a value, and the value cannot change in place. The compiler reports CS8852 or CS1612
at the same place.

## Why

`Point`, `Size`, `Rect` and `Color` never change. And a property such as `Scale` gives a copy of its value, so changing that copy would
change nothing. Give the property a whole new value.

## Reported

```csharp
_duck.Position.X += 5f;
//~~~~~~~~~~~~~~ KHAOS503: '_duck.Position.X' cannot be set alone; give '_duck.Position' a whole new value
```

## Fix

To move something, add a `Vector2`:

```csharp
_duck.Position += new Vector2(5f, 0f);
```

To set one part and keep the others, use `with`:

```csharp
_duck.Position = _duck.Position with { X = 5f };
```

A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) writes the right one.

## Not reported

A `Vector2` that you keep in a field or a variable. It can change in place, so `_speed.X += 5f` is fine.

## Suppressing

Not possible: the code does not compile.
