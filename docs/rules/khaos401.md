# KHAOS401: Khaos cannot complete this class

**Error**, when the class with `[AssetFolder]` is not written as Khaos needs it.

This is the class that holds the names of your files. Khaos writes them for you, and the end of the message says what stops it.

## Fix it

Most of the time, two words are missing, `static partial`. Put the cursor on the name, press <kbd>Ctrl</kbd>+<kbd>.</kbd>, and your editor writes them.

```csharp
[AssetFolder("assets")]
internal static partial class Assets;
```

| The message says | What to do |
| :--- | :--- |
| `is not a static partial class` | Press <kbd>Ctrl</kbd>+<kbd>.</kbd> |
| `names 'images'` | Start with `assets`, such as `[AssetFolder("assets/images")]` |
| `names 'assets', as 'Assets' does` | Two classes have the same folder. Keep one, or give the second another folder |
| `is inside another type` | Move the class out |
| `is generic` | Remove its `<T>` |
| `is a file class` | Write `internal` in place of `file` |

## What you see

```csharp
[AssetFolder("assets")]
internal static class Assets;
```

```text
error KHAOS401: 'Assets' is not a static partial class; declare it as one
```

## Why

`partial` lets Khaos write the rest of the class in a file of its own. `static` says that there is only one.

## Keep your files in another folder

Your game always loads a path that starts with `assets`. If the folder of your project has another name, say it in its `.csproj`, and leave
`[AssetFolder("assets")]` as it is.

```xml
<PropertyGroup>
  <KhaosAssetsDirectory>files/</KhaosAssetsDirectory>
</PropertyGroup>
```
