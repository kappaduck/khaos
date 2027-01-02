# KHAOS413: Khaos does not know this kind of file

**Warning**, when the `assets` folder has files that Khaos cannot read, and you have no loader for them.

They have no name in your code. Your game still carries them, which makes it larger for nothing.

## Fix it

- **The file only helps you**, such as the `.psd` or the `.aseprite` of a drawing. Move it out of `assets`.
- **Your game needs it.** Write a loader, which says how to read it.

```csharp
[AssetLoader(".pond")]
internal sealed class PondLoader : IAssetLoader<Level>
{
    public Level Load(Stream file)
    {
        using StreamReader reader = new(file);
        return new Level(reader.ReadToEnd());
    }
}
```

[Files of your own](../guides/assets.md#files-of-your-own) explains it.

## What you see

There are two levels in the folder, `harbor.pond` and `marsh.pond`.

```text
warning KHAOS413: 'assets/levels/harbor.pond' and 1 more have no name, since no loader reads '.pond'; write one with [AssetLoader], or move it out of the assets
```

You see it once for each kind of file, and not once for each file.

## Why

Khaos gives a name to a file when it knows what is inside, such as an image or a text. [Which images to use](../guides/assets.md#which-images-to-use) has
the list of the images.

## When to turn it off

When your game opens these files with its own code, or with another library.

[Turn one off](readme.md#turn-one-off) shows how.
