# KHAOS021: two loaders read the same extension

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Error          |
| Where    | Your game code |

## Cause

Two classes marked `[AssetLoader]` have the same extension. Its upper and lower case do not count.

## Why

The extension of a file says which loader reads it, and what the file gives.

## Reported

```csharp
[AssetLoader(".json")]
internal sealed class LevelLoader() : JsonAssetLoader<Level>(GameJson.Default.Level);

[AssetLoader(".json")]
//~~~~~~~~~~~~~~~~~~~ KHAOS021: 'StoryLoader' reads '.json', as 'LevelLoader' does; keep one of the two
internal sealed class StoryLoader() : JsonAssetLoader<Story>(GameJson.Default.Story);
```

## Fix

Give each kind of file a longer extension. The longest one wins, so `harbor.level.json` is a level and `intro.story.json` a story:

```csharp
[AssetLoader(".level.json")]
internal sealed class LevelLoader() : JsonAssetLoader<Level>(GameJson.Default.Level);

[AssetLoader(".story.json")]
internal sealed class StoryLoader() : JsonAssetLoader<Story>(GameJson.Default.Story);
```

## Suppressing

Not possible: Khaos could not tell which loader to use.
