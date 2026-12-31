# KHAOS411: [AssetLoader] cannot be used

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Error          |
| Where    | Your game code |

## Cause

A class marked `[AssetLoader]` does not implement one `IAssetLoader<T>`, has no public constructor without a parameter, is `static`,
`abstract` or generic, or cannot be reached by the code that Khaos writes. Or its extension is not one.

## Why

Khaos makes the loader itself, once, and uses it for every file with its extension. The code it writes names the loader and the type that a
file gives, so it has to reach both.

## Reported

```csharp
[AssetLoader("pond")]
//~~~~~~~~~~~~~~~~~~ KHAOS411: 'PondLoader' reads 'pond'; write an extension with its dot, such as '.pond'
internal sealed class PondLoader : IAssetLoader<Pond>
{
    public Pond Load(Stream file) => new(file);
}
```

## Fix

Write the extension with its dot, which a quick action of your editor (<kbd>Ctrl</kbd>+<kbd>.</kbd>) adds, on a class that Khaos can make:

```csharp
[AssetLoader(".pond")]
internal sealed class PondLoader : IAssetLoader<Pond>
{
    public Pond Load(Stream file) => new(file);
}
```

## Suppressing

Not possible: the files would have no name.
