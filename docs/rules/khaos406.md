# KHAOS406: There is no file at this path

**Warning**, when you write a path in `assets`, and nothing is there.

Your game builds, and would stop when it loads the file.

## Fix it

Look at the path, letter by letter. Capital letters count too. Better, use the name of the file, and it is always right.

```csharp
_kosmos = new Sprite(Assets.Load(Assets.Kosmos));
```

If the image is not drawn yet, [give it a placeholder](../guides/assets.md#use-an-image-before-it-is-drawn).

## What you see

```csharp
_kosmos = new Sprite(Assets.Load(Asset.Image("assets/kosmo.png")));
```

```text
warning KHAOS406: there is no file 'assets/kosmo.png'; add it, or correct its path
```

## Why

Khaos looks in your `assets` folder while you type. Here, the file is `kosmos.png`, with an *s* at the end.

## When to turn it off

When the file arrives later, for example because your game writes it itself, or because another project brings it.

[Turn one off](readme.md#turn-one-off) shows how.
