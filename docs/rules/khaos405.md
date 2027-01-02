# KHAOS405: This file has a name

**Suggestion**, when you write the path of a file that already has a name.

Your game works. The name is only safer. You see this one in your editor, and never when you build.

## Fix it

Use the name. Put the cursor on the path, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor does it for you, for one path or for all of them.

```csharp
_kosmos = new Sprite(Assets.Load(Assets.Kosmos));
```

## What you see

```csharp
_kosmos = new Sprite(Assets.Load(Asset.Image("assets/kosmos.png")));
```

```text
KHAOS405: 'assets/kosmos.png' has a name that the compiler checks; use 'Assets.Kosmos'
```

## Why

Rename the file one day, and the path still looks right. Your game builds, then stops when it loads it. With the name, the build tells you.

A path that your code puts together, such as `$"assets/cards/{_number}.png"`, is fine. That is what `Asset.Image` is for.

## When to turn it off

When you prefer paths. Your game works the same way.

[Turn one off](readme.md#turn-one-off) shows how.
