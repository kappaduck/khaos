# KHAOS501: color of six digits has no alpha

| Item     | Value          |
| :------- | :------------- |
| Category | Graphics       |
| Severity | Warning        |
| Where    | Your game code |

## Cause

`Color.FromHex` is given a number of six digits, such as `0xFF0000`.

## Why

The number is read as `0xRRGGBBAA`, with the alpha at its end. With six digits, each channel takes the place of the next one, so the red
that you copied from a paint program becomes a green that nobody sees.

| You write | You get |
| :-------- | :------ |
| `0xFF0000` | Red 0, green 255, blue 0, alpha 0 |
| `0xFFFFFF` | Red 0, green 255, blue 255, alpha 255 |

## Reported

```csharp
canvas.Clear(Color.FromHex(0xFF0000));
//                         ~~~~~~~~ KHAOS501: '0xFF0000' has no alpha, so each channel takes the place of the next one;
//                                  write '0xFF0000FF' for an opaque color
```

## Fix

Add the alpha, `FF` for an opaque color. A quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) does it for you:

```csharp
canvas.Clear(Color.FromHex(0xFF0000FF));
```

The text form takes six digits, as in CSS:

```csharp
canvas.Clear(Color.FromHex("#FF0000"));
```

## Not reported

A number of eight digits, whatever its value, such as `0x00FF00FF`. A number that comes from a variable.

## Suppressing

When the first channel really is 0, write its two digits instead: `0x00FF0000`.
