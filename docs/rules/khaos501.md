# KHAOS501: This color is not the one you think

**Warning**, when you give six digits to `Color.FromHex`, such as `0xFF0000`.

It looks red, and it is a green that nobody sees.

## Fix it

Add `FF` at the end. Put the cursor on the number, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor does it for you.

```csharp
Background = Color.FromHex(0xFF0000FF);
```

Or write it as in a paint program, as a text with a `#`. Six digits are fine there.

```csharp
Background = Color.FromHex("#FF0000");
```

## What you see

```csharp
Background = Color.FromHex(0xFF0000);
```

```text
warning KHAOS501: '0xFF0000' has no alpha, so each channel takes the place of the next one; write '0xFF0000FF' for an opaque color
```

## Why

A color has four parts of two digits, red, green, blue and *alpha*. The alpha says how much you see through it. `FF` is solid, and `00` is invisible.

A number starts to fill them from the end. With two digits missing, everything moves by one place.

| You write | Red | Green | Blue | Alpha |
| :--- | :--- | :--- | :--- | :--- |
| `0xFF0000` | `00` | `FF` | `00` | `00` |
| `0xFF0000FF` | `FF` | `00` | `00` | `FF` |

If you do want a color without red, write its zeros too, such as `0x00FF0000`. With eight digits, the warning goes away.
