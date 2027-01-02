# KHAOS411: Khaos cannot use this loader

**Error**, when something is wrong in a class with `[AssetLoader]`.

A loader reads a kind of file that Khaos does not know. The end of the message says what is missing.

## Fix it

Most of the time, it is the dot of the extension. Put the cursor on the line, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor adds it.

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

| The message says | What to do |
| :--- | :--- |
| `write an extension with its dot` | Press <kbd>Ctrl</kbd>+<kbd>.</kbd> |
| `does not implement one IAssetLoader<T>` | Add `IAssetLoader<Level>` after the name of the class, with what a file gives |
| `has no public constructor without a parameter` | Remove what the constructor asks for |
| `cannot be created` | Remove `static` or `abstract` |
| `is generic` | Remove its `<T>` |
| `cannot be reached`, or `cannot reach` | Write `internal` in place of `private` or `file` |

## What you see

```csharp
[AssetLoader("pond")]
internal sealed class PondLoader : IAssetLoader<Level>
{
    public Level Load(Stream file)
    {
        using StreamReader reader = new(file);
        return new Level(reader.ReadToEnd());
    }
}
```

```text
error KHAOS411: 'PondLoader' reads 'pond'; write an extension with its dot, such as '.pond'
```

## Why

Khaos creates the loader by itself, once, and uses it for each file with this extension. So it must be able to create it with nothing, and to know what it
gives.

[Files of your own](../guides/assets.md#files-of-your-own) shows a loader from the start.
