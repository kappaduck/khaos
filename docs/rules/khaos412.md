# KHAOS412: Two loaders read the same files

**Error**, when two classes have the same extension in `[AssetLoader]`.

Khaos cannot know which one to use.

## Fix it

Give each kind of file a longer extension.

```csharp
[AssetLoader(".level.json")]
internal sealed class LevelLoader() : JsonAssetLoader<Level>(GameJson.Default.Level);

[AssetLoader(".story.json")]
internal sealed class StoryLoader() : JsonAssetLoader<Story>(GameJson.Default.Story);
```

Then rename your files, such as `harbor.level.json` and `intro.story.json`.

## What you see

```csharp
[AssetLoader(".json")]
internal sealed class LevelLoader() : JsonAssetLoader<Level>(GameJson.Default.Level);

[AssetLoader(".json")]
internal sealed class StoryLoader() : JsonAssetLoader<Story>(GameJson.Default.Story);
```

```text
error KHAOS412: 'StoryLoader' reads '.json', as 'LevelLoader' does; keep one of the two
```

## Why

The end of its name is all that Khaos knows about a file before it opens it. When two extensions fit, the longest one wins. So you can keep `.json` for one
loader, and take `.level.json` for another. Capital letters do not count.
