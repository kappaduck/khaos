# KHAOS403: two files give the same name

| Item     | Value          |
| :------- | :------------- |
| Category | Assets         |
| Severity | Error          |
| Where    | Your game code |

## Cause

Two files, or a file and a folder, give the same name in one folder. Or a file gives the name of its class, or a name that the property `Assets` of
your game already has, such as `Load`.

## Why

A name is the one of the file without its extension, with the letters and the digits only. So `ball.png` and `ball.jpg` are both `Ball`,
and `water-lily.png` and `water_lily.png` are both `WaterLily`. C# also refuses a member with the name of its class.

In a class named `Assets`, your game reads the names from its property `Assets`, which already has `Load`, `LoadAsync`, `Equals`, `GetHashCode`,
`GetType`, `ReferenceEquals` and `ToString`. A file such as `assets/load.png` cannot have one of them. In a folder, such as
`assets/sprites/load.png`, it can.

## Reported

```csharp
// assets/ball.jpg
// assets/ball.png

[AssetFolder("assets")]
internal static partial class Assets;
//                            ~~~~~~ KHAOS403: 'assets/ball.png' gives the name 'Ball', as 'assets/ball.jpg' does; rename it
```

## Fix

Rename the file, or move it to another folder.

## Suppressing

Not possible: the file would have no name.
