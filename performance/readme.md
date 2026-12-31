# Performance

How fast Khaos runs, and what it allocates. Allocations matter as much as time. The game loop should allocate
nothing, and a measurement proves it.

```bash
dotnet run -c Release --project performance/Engine.Benchmarks -- --filter '*'
```

```text
performance/
├─ Engine.Benchmarks/
│  ├─ Engine/      starts the engine for the benchmarks that need it, and measures nothing
│  ├─ Frames/      one folder per subject (Loop, Events, Input, Shapes, Sprites)
│  ├─ Micro/       one folder per namespace of Khaos
│  └─ assets/      the images and the files they load
└─ Analyzers.Benchmarks/
   ├─ Assets/      the names of the assets
   └─ Rules/       all the rules together, then one by one
```

To check that a benchmark works, run it once in the same process. The times mean nothing there, but it takes seconds.
A real run builds a program for each runtime first, so even a single benchmark takes about a minute.

```bash
dotnet run -c Release --project performance/Engine.Benchmarks -- --filter '*.Frames.*' --job Dry -i
```

## Three kinds of measurement

Each kind answers its own question. A measurement belongs to exactly one of them.

| Kind         | Measures                                    | It answers                                             | Lives in                               |
| :----------- | :------------------------------------------ | :----------------------------------------------------- | :------------------------------------- |
| **Micro**    | One call                                    | How fast is it, and does it allocate?                  | `Engine.Benchmarks/Micro/<Namespace>/` |
| **Frame**    | One whole frame, headless                   | What does Khaos cost in a frame?                       | `Engine.Benchmarks/Frames/<Subject>/`  |
| **Scenario** | A recorded game, replayed from start to end | How does a whole game behave over thousands of frames? | One project per demo, here (later)     |

**Micro** benchmarks cover the hot paths first, the code a game runs every frame. There, the expected result is
`Allocated = 0 B` (shown as `-`). A call made once, such as the load of an image, may allocate.

**Frame** benchmarks start the engine without a screen, with the offscreen video driver, and run one frame at a time.

Micro and Frame are BenchmarkDotNet benchmarks, in `Engine.Benchmarks/`. To run one kind only, filter on its folder:

```bash
dotnet run -c Release --project performance/Engine.Benchmarks -- --filter '*.Frames.*'
```

A **Scenario** replays a game someone recorded in a demo, headless and with VSync off, so every run plays exactly
the same game. Each run writes one JSON file with the time to the first frame, the frame times (p50, p95, p99, max),
the allocations and the GC pauses. The same scenario runs as JIT, NativeAOT and in the browser,
and a tool compares the three in one table.

### Why a frame has so few pixels

Without a screen, SDL fills the pixels with the processor. On an i7-12700K, an empty frame takes 75 µs at 1280 × 720 and
0.7 µs in a window of 16 × 16, so the pixels hid the loop. Every frame benchmark therefore runs in a window of 16 × 16,
without scaling. Khaos does the same work and makes the same calls, and SDL has almost nothing to fill.

Two things follow.

- **The time is what Khaos and its calls to SDL cost**, not the time of a frame in a real game.
- **A scene keeps its images out of the first 16 × 16 pixels when it can.** A single tile cut from a 640 × 360 image
  added almost a millisecond when it showed there, so the grid of `SheetScene` starts one tile further.

To measure on a screen instead, with the graphics card and the real size, set `KHAOS_BENCHMARKS_ON_SCREEN`. It is the
only way to compare what depends on the card, such as a change of texture.

```bash
KHAOS_BENCHMARKS_ON_SCREEN=1 dotnet run -c Release --project performance/Engine.Benchmarks -- --filter '*.Sprites.*'
```

```powershell
$env:KHAOS_BENCHMARKS_ON_SCREEN = '1'
dotnet run -c Release --project performance/Engine.Benchmarks -- --filter '*.Sprites.*'
Remove-Item Env:KHAOS_BENCHMARKS_ON_SCREEN
```

## The analyzers

`Analyzers.Benchmarks/` measures what the rules, the generator and the quick actions of Khaos cost in an editor, which
runs them for each key. It is a project of its own, since it compiles a game with Roslyn and never starts the engine.

```bash
dotnet run -c Release --project performance/Analyzers.Benchmarks -- --filter '*'
```

`AssetBenchmarks` compiles a game of 200 source files with 1,000 then 10,000 images. The benchmarks that end with
`WithoutKhaos` are the cost of the compiler alone, to subtract from the one beside it. With 1,000 images or 10,000, a
key should cost about the same as without Khaos.

`RuleBenchmarks` types a key in the class of a game, of 200 then 2,000 lines, that uses the engine and has no mistake.
`WithEveryRule` against `WithoutKhaos` is what a developer waits for, and `WithOneRule` finds the rule to blame. On an
i7-12700K, a key takes 4.7 ms without Khaos and 6.5 ms with every rule on 200 lines, then 33 ms and 46 ms on 2,000.

```bash
dotnet run -c Release --project performance/Analyzers.Benchmarks -- --filter '*RuleBenchmarks.With*Rule' '*RuleBenchmarks.WithoutKhaos'
```

A test guards the main cause of a slow key. `EditOfAnotherFileShouldNotReadTheListOfTheFiles` fails when a rule reads
the list of the assets for a file that does not need it.

## Allocation tests

Benchmarks report numbers but never fail. `tests/Khaos.Allocations.Tests` does. Each test measures one call with
`GC.GetAllocatedBytesForCurrentThread()` and fails when it allocates more than its budget, usually zero. The tests
run in milliseconds on every pull request, and on the native build too, since the project publishes with
`PublishAot`.

Add an allocation test with every hot path, and a benchmark here when its time matters too. Watch for two traps
when you write one.

- **A constant collection expression inside the measured lambda allocates in Debug.** Passed as a span,
  `[1.5f, 2.5f]` becomes static data read through `RuntimeHelpers.CreateSpan`, and its field token allocates a
  `RuntimeFieldInfoStub` (72 B) until the optimizing JIT expands the call (`impCreateSpanIntrinsic` in
  [importercalls.cpp]). The tests also run from the IDE, in Debug, so keep such data in a `static readonly` field.
- **`IEnumerable<T> points = [...]` is not an array.** For an interface target the compiler makes its own type, and
  "you can observe this difference if you use an `is` check or a cast" ([IDE0300]). A test of an array path builds a
  real array (`Point[] array = [...]`) and passes it as a sequence.

[importercalls.cpp]: https://github.com/dotnet/runtime/blob/main/src/coreclr/jit/importercalls.cpp
[IDE0300]: https://learn.microsoft.com/dotnet/fundamentals/code-analysis/style-rules/ide0300

## JIT and NativeAOT

BenchmarkDotNet runs the same benchmarks on both runtimes in one go:

```bash
dotnet run -c Release --project performance/Engine.Benchmarks -- --filter '*' --runtimes net11.0 nativeaot11.0
```

The first runtime listed is the baseline of the `Ratio` column. BenchmarkDotNet builds the native executable itself
and runs it as a child process.

**Without `--runtimes`, a run of `Engine.Benchmarks` measures NativeAOT.** `PublishAot` in its project turns on the
NativeAOT warnings at build time, and turns off `IsDynamicCodeSupported` in `runtimeconfig.json`, so BenchmarkDotNet
takes its own process for a native one. For the same reason, the `[Host]` line always says `NativeAOT`. Read the line of
the job instead, which says `RyuJIT` with `--runtimes net11.0`. With `-i`, the code runs on the JIT whatever the report
says.

NativeAOT needs its [prerequisites](https://learn.microsoft.com/dotnet/core/deploying/native-aot/#prerequisites)
installed, and the `DisassemblyDiagnoser` does not work with it.

## Writing a benchmark

- **One class answers one question**, and is named `<Subject>Benchmarks`. When two methods do not answer the same one,
  they go in two classes.
- **A baseline does the same work another way.** Mark it `[Benchmark(Baseline = true)]`. Without another way to compare
  with, a class has no baseline.
- **`[Params]` only when every method reads them**, or a method runs again for nothing. Pick the sizes that matter to a
  game, such as a handful of items, a screenful or a level.
- **The setup does the rest.** Build the inputs in `[GlobalSetup]`, with a fixed seed. The benchmark method only does the
  work being measured.
- **Return the whole result.** The JIT leaves out what nobody reads. `TryInvert` showed 0.6 ns while its result was
  dropped, and takes 2.3 ns. For a matrix, return the sum of the matrices, not one of its numbers.
- **A frame goes through the public API**, as a game does. It inherits `FrameBenchmark`, which stops the engine. A scene
  holds the data and has one method per way of drawing, and the setup of each benchmark picks its own with
  `[GlobalSetup(Target = nameof(...))]`.
- **A micro benchmark may measure internal code** when a frame would not show it. SDL costs far more per shape than the
  geometry of Khaos, so a slower `ShapeGeometry` would not be seen in a frame.
- **Start the engine with `Headless`.** It sets the video driver before each start, since SDL forgets it when a session
  ends, and leaves the diagnostics out, as in a published game.
- **Keep the full name of a benchmark** (namespace, class, method, parameters). It is how two versions are compared, and
  renaming one loses its history.

## Comparing two versions

Two runs on two machines cannot be compared, because a shared runner is too noisy. To know whether a version is
slower or faster than another, both are measured on the same machine, one after the other, and
`tools/benchmarks/compare.cs` compares the benchmarks they share. Time uses the same Mann–Whitney test as
BenchmarkDotNet's `--statisticalTest`, and a change under 5% counts as `Same`. Allocations are exact, so any
increase is reported.

A measurement takes 150 ms, not the 500 ms of BenchmarkDotNet, and a benchmark has 15 to 20 of them, as
[dotnet/performance] does with 250 ms. With both runtimes, the 302 cases should take about 45 minutes on an i7-12700K,
estimated from a part of them. The same code measured twice shows no change. The command line can still ask for more
(`--iterationTime 500`). With fewer than 10 measurements, the comparison only sees a time that changed by half or more,
and says so.

[dotnet/performance]: https://github.com/dotnet/performance/blob/main/src/harness/BenchmarkDotNet.Extensions/RecommendedConfig.cs

On GitHub, run *Benchmarks* with a `base` (a tag such as `v0.1.0`, or `main` for a pull request). The base runs with
its own benchmark code and its own SDK, so a changed API does not matter. The comparison shows on the run's summary,
and the run fails when an allocation went up (unless `strict` is off).

On your computer, which is quieter than a runner, to confirm a doubtful `Slower`:

```bash
git worktree add ../khaos-base v0.1.0
dotnet run -c Release --project ../khaos-base/performance/Engine.Benchmarks -- --filter '*.Frames.*'
dotnet run -c Release --project performance/Engine.Benchmarks -- --filter '*.Frames.*'
dotnet tools/benchmarks/compare.cs --base ../khaos-base/artifacts/benchmarks/results --diff artifacts/benchmarks/results --base-name 0.1.0 --diff-name local
```

### Processors with two kinds of cores

Some processors mix fast cores and efficient ones, such as the Intel Core i7-12700K. The system picks the cores, so two
runs of the same code can land on different ones. On that processor, the same frame of 1000 outlined circles took
28 ms on the fast cores and 45 ms on the efficient ones. Keep every run on the fast cores with BenchmarkDotNet's
`--affinity`, or the comparison measures the cores rather than the code.

```bash
dotnet run -c Release --project performance/Engine.Benchmarks -- --filter '*.Frames.*' --affinity 65535
```

The value is a mask with one bit per logical processor. On the i7-12700K, the fast cores are the logical processors 0
to 15, so the mask is `65535` (`0xFFFF` in decimal). Another processor needs its own mask. Give the same one to both
versions.

### Testing the comparison tool

`tests/Khaos.Tools.Tests/Data/Benchmarks/` holds fake data, two small reports in BenchmarkDotNet's format with
invented numbers, and the output they must give. They test the tool, not Khaos, so nothing reads them when the
benchmarks run. Real measurements would not work there, because they change a little on every run and a benchmark
near the threshold would flip between `Same` and `Slower`. Each invented case forces one answer instead.

| File          | What it holds                                                                                                                             |
| :------------ | :---------------------------------------------------------------------------------------------------------------------------------------- |
| `base.json`   | Five benchmarks, as measured in a made-up 0.1.0                                                                                           |
| `diff.json`   | The same benchmarks in a made-up 0.2.0. One slower and allocating more, one faster, one allocating less, one unchanged, one gone, one new |
| `expected.md` | The comparison the tool must print for these two files                                                                                    |

After a change to the tool, run its tests from the root of the repository. They compare the fake data, check that
the output matches `expected.md` (whatever the line endings) and that the extra allocation is counted, which fails
`--strict`. Then check that the tool still reads a real report, where a folder compared with itself shows no change.
Both commands work the same in bash and PowerShell.

```shell
dotnet test --project tests/Khaos.Tools.Tests --treenode-filter "/*/*/BenchmarkComparisonTests/*"
dotnet tools/benchmarks/compare.cs --base artifacts/benchmarks/results --diff artifacts/benchmarks/results --strict   # No change, exit code 0
```

The fake data changes only with the tool. To test a new case, add a benchmark to both files and write its expected
line in `expected.md` first. It never follows Khaos, so a new benchmark or a new version of Khaos leaves it as it is.

## Results

`Configuration` (in `Program.cs`) writes the reports to `artifacts/benchmarks/results`, as GitHub markdown and compressed JSON.
The memory diagnoser is on, so every table has an `Allocated` column. On GitHub, `.github/workflows/benchmarks.yml`
runs them:

- On demand (Actions > Benchmarks > Run workflow), with any branch, filter and runtimes. The tables show on the
  run's summary, and the reports are kept as the `benchmarks` artifact.
- On every stable release. The tables go into `docs/performance/index.md`, grouped by kind, after a comparison with
  the previous stable release, and are published with the documentation of that version. A regression there is
  shown but does not block, since the release is already on NuGet.
