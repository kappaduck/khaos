# Performance

At 60 pictures per second, a game has 16 milliseconds for each one. This page says how much of them Khaos takes, and how much is left for you.

It is measured again at each version, so an update that makes your game slower shows here first.

## How to read a table

| Column | What it says |
| :--- | :--- |
| `Method` | What is measured |
| `Events`, `Shapes` and others | How many of them there are |
| `.NET 11.0` | How long it takes in the usual game, on average |
| `NativeAOT 11.0` | The same for a game published as [one native program](../guides/publishing.md#make-it-one-native-program) |
| `Allocated` | How much memory it asks for. A `-` means none |

The times are very short, and each unit is a thousand times smaller than the one before. 1 ms is 1,000 μs, and 1 μs is 1,000 ns. So you can do something
that takes 100 ns about 160,000 times in one picture.

`Allocated` counts as much as the time. What a game asks for in each picture, .NET has to clean up later, and the player can feel it. For what runs in each
picture, Khaos aims at `-`.

## What these numbers are not

- **They are not your computer.** They come from a server of GitHub, slower than most computers that people play on. Compare two lines of a table, not a line
  with your game.
- **They are not the graphics card.** They count the work of Khaos and its calls to the system, and a server has no card to fill the screen.
- **They do not say why your game is slow.** [Keep your game smooth](../guides/smooth.md) shows how to find it.

## Measure on your computer

Get [the code of Khaos](https://github.com/kappaduck/khaos), and run this in its folder. It measures one whole picture, in several games.

```bash
dotnet run -c Release --project performance/Engine.Benchmarks -- --filter '*.Frames.*'
```

It takes a few minutes, so get a coffee and leave the computer alone. With `'*'` in place of `'*.Frames.*'`, it measures everything, and it can take an hour.

> [!NOTE]
> The results appear here with each version of Khaos. This one has none yet.
