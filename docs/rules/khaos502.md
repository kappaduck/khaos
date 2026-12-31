# KHAOS502: result of a value is dropped

| Item     | Value          |
| :------- | :------------- |
| Category | Mathematics    |
| Severity | Warning        |
| Where    | Your game code |

## Cause

A method of a `Point`, a `Rect`, an `Angle`, a `Color` or another value of Khaos is called, and nothing keeps what it gives. The methods
that Khaos adds to `Vector2` are the same.

## Why

These values never change. `Offset` does not move the rectangle, it gives a new one that is moved. A call whose result goes nowhere does
nothing at all.

## Reported

```csharp
_area.Offset(new Vector2(5f, 0f));
//    ~~~~~~ KHAOS502: 'Offset' changes nothing by itself, it gives a new Rect; keep what it gives
```

## Fix

Keep the result. A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) writes it when it can go back where the value was:

```csharp
_area = _area.Offset(new Vector2(5f, 0f));
```

## Not reported

A method that gives its result with `out`, such as `Color.TryFromHex`. A result that you drop on purpose with `_ =`.

## Suppressing

There is no reason to: remove the line instead.
