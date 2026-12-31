# Contributing

Khaos is built in the open at [kappaduck/khaos](https://github.com/kappaduck/khaos). This page sets up a clone of the
repository, then says what a pull request needs and which conventions the code follows. Publishing a version is in
[Releasing](releasing.md).

## What you need

The [installation](installation.md) of a game, plus Git. `global.json` pins the .NET 11 SDK the repository builds
with. SDL is never built on your machine: every build, the repository's included, takes it from the published
`KappaDuck.Khaos.Native` package.

## Build and test

```bash
git clone https://github.com/kappaduck/khaos.git
cd khaos

dotnet build khaos.slnx
dotnet test --solution tests.slnf                                             # headless
dotnet test --solution tests.slnf -- --test-parameter video-driver=default    # with real windows
```

Tests run headless by default, on SDL's `offscreen` video driver. A change to windowing or input also needs a run
with real windows. The test parameter replaces any `SDL_VIDEO_DRIVER` variable for the run, and `default` removes it.

Pull requests also measure line coverage on Linux and on Windows, then merge both runs into one report, so a line
counts as covered when either platform runs it. The check fails below 85%. A comment on the pull request sums up
the coverage of each assembly, and the full report is in the run's `coverage-report` artifact. To measure coverage
on your machine, add `--coverage`.

```bash
dotnet test --solution tests.slnf -- --coverage --coverage-output-format cobertura
```

A pull request that touches `analyzers/` or `src/Khaos/` also runs [Stryker.NET] on the code it changes. It makes
small changes to that code, called mutants, and runs the tests against each one. A mutant that every test still passes
on shows a line the tests run without checking it: either a test is missing, or the change makes no difference a test
can see. Each surviving mutant shows on its line in *Files changed*, a comment on the pull request sums up the score,
and the full report is in the run's `mutation-*` artifacts. The run never fails the pull request. To run it on your
machine, from the test project, with `tests/stryker-config.json` for the settings and `-p` for the project to mutate:

```bash
dotnet tool restore
cd tests/Khaos.Analyzers.Tests
dotnet stryker -f ../stryker-config.json -p Khaos.Internal.Analyzers.csproj                # every file
dotnet stryker -f ../stryker-config.json -p Khaos.Internal.Analyzers.csproj --since:main   # what changed since main
```

The report is in `StrykerOutput/`. `src/Khaos` is not mutated yet, because the code that Stryker.NET 5.2.0 adds to
the mutated assembly calls a member that the updated memory safety rules of the engine mark `unsafe`.

[Stryker.NET]: https://stryker-mutator.io/docs/stryker-net/introduction/

## The sandbox

`sandbox/` is a scratch game compiled by a desktop app and a browser app. Your code (any `.cs` file in `sandbox/`,
subfolders included) and your assets (`sandbox/assets/`) are git-ignored, so what you write there stays on your
machine. When the folder holds no source at all, the first build drops a starter `Program.cs` in from
`Program.cs.template`.

```bash
dotnet run --project sandbox/Desktop
dotnet run --project sandbox/Web
```

## Examples and demos

The [examples](../examples/readme.md) and the [demos](../../demo/readme.md) build against `src/` directly, with the
package's own build files (`IsKhaosGame=true`, set by their `Directory.Build.props`), so a change to the framework
shows in them without packing anything:

```bash
dotnet docs/examples/rendering/background/background.cs
dotnet run --project docs/examples/Web -p:Example=rendering/background
dotnet run --project demo/Brickfall/Brickfall.Web
```

### Adding an example

```text
docs/examples/<category>/<name>/
├─ <name>.cs      the whole example, in one file: its game and its entry point
├─ readme.md      a title, one sentence, the iframe on /examples/<category>/<name>/play/, what to look at
└─ assets/        only when the example needs some
```

An example is a [file-based app](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps):
`dotnet docs/examples/<category>/<name>/<name>.cs` runs it on the desktop, and `docs/examples/Web` compiles it for the
browser with `-p:Example=<category>/<name>`.

The example starts as soon as its page loads. One with sound or input points its iframe at `play/?click` instead,
so it waits for Play: the browser needs a click before it lets a page play sound or read the keyboard.

Add it to `docs/examples/toc.yml`, in the order to read them. The page includes the `.cs` file the CI compiles
(`[!code-csharp[](...)]`), so the code on the page cannot drift from the code that runs.

### Adding a demo

A demo is a whole game, where an example shows one feature. It joins the others when it has a genre and features that none
of them shows. Otherwise, improve one that exists.

It has the shape that `dotnet new khaos` creates, under `demo/<Name>/`, with `<Name>/` for the game, `<Name>.Desktop/` and
`<Name>.Web/`, plus a `readme.md` with the iframe on `/demo/<Name>/play/`. List it in `demo/toc.yml` and in
`demo/demo.slnx`, the solution of the demos.

`khaos.slnx` does not hold the demos, so building the engine never builds them. After a change to the public API, build
them yourself. A pull request does it too.

```bash
dotnet build demo/demo.slnx
```

### How the pages play them

When the documentation is deployed, `docs.yml` publishes the browser app of each demo and example that has code, into
the `play/` folder next to its page. One without code gets `docs/play/coming-soon.html` instead. A pull request
builds the pages without the games, so the iframes are empty there and in `docfx --serve`.

## This documentation

The site is built with [DocFX](https://dotnet.github.io/docfx/), a local tool of the repository:

```bash
dotnet build src/Khaos/Khaos.csproj -c Release    # the API reference is generated from the assemblies
dotnet tool restore
dotnet docfx docs/docfx.json --serve
```

The site is then at `http://localhost:8080`. Guides are Markdown files in `docs/guides/`, listed in
`docs/guides/toc.yml`. The theme is in `docs/templates/kappaduck/`: `kappaduck.min.css` is the KappaDuck brand
stylesheet as it is, and `main.css` maps DocFX's template onto it.

## Try the packages locally

To use the code of your clone in a game of your own, as a game would from NuGet:

```bash
dotnet tools/packages/pack-local.cs
```

It packs every package under a local version into `artifacts/local-feed`, installs the template from it, and prints
the commands that create a game using that feed.

A game finds these packages in one of two ways:

- **For one game**, run the commands that `pack-local.cs` prints. They create a `nuget.config` beside the solution.
- **For every game on your machine**, add the feed once to your own NuGet configuration. Games created in Visual Studio
  then find it too.

  ```bash
  dotnet nuget add source "<path of your clone>/artifacts/local-feed" --name khaos-local
  ```

  Run it outside the clone, in a folder without a `nuget.config`. Inside the clone, it changes the `nuget.config` of
  the repository.

Once you are done, remove the feed from your machine with `dotnet nuget remove source khaos-local`, also outside the
clone. If `artifacts/` is deleted while the feed is still there, a restore can fail in your other projects.

To check the template without installing it on your machine, as the pull request does:

```bash
dotnet tools/packages/check-template.cs --platform all
```

It packs the packages, installs the template in a folder of its own, then creates and builds a game of each kind
(`both`, `desktop`, `browser`) in your temporary folder. The browser game needs the `wasm-tools` workload. With `all`, it
also tries a name with a dash, a title with `&` and `<`, `--empty` and `--aot`, and publishes one of these games. Then it
builds the sample of each readme (`readme.md` and `assets/nuget/readme.md`): each `csharp` block under "Usage" starts
with the path it belongs to (`// Pong/PongGame.cs`), and the tool writes it there in a game from the template.

## Pull requests

Work happens on `main`, and the patches of a released version on `release/x.y` (see
[Patch releases](releasing.md#patch-releases)). Every change arrives by pull request, with the template in `.github/`.

**Before you start.** A bug starts from an issue. A new public API starts from an issue too; when its use is not
obvious (several ways to write it, several platforms), a design in `docs/design/` discusses it before the code.

**The pull request.**

- Up to date with `main`, and about one topic.
- A short title in the past tense, such as `Added gamepads`. It becomes the commit message.

**What it brings.**

- Tests for every change of behavior. A bug fix comes with the test that failed before it.
- On a hot path, an allocation test in `tests/Khaos.Allocations.Tests`, and a benchmark in `performance/Engine.Benchmarks/`
  when the time matters too.
- XML documentation on every public member, the guide that describes the feature, and the example when there is one.
- A line in `changelog.md` for every change players or game authors can see, a breaking change included. The line of
  `KappaDuck.Khaos.Native` under `### Changed` is the one exception: `update-sdl.yml` rewrites it at each SDL update.

**What it is checked for.**

| Check | Where |
| :--- | :--- |
| No warning | The build on CI (a warning fails it) |
| Line coverage of 85% | The coverage job of the pull request |
| Mutants that survive in the changed code of the analyzers and the engine | The mutation workflow, without failing; by you, with `dotnet stryker` |
| The template and the readme samples build | The template job |
| The desktop and the browser | By you |
| A real video driver, for windowing and input | By you, with `--test-parameter video-driver=default` |

**AI.** A commit with AI-written changes carries a `Co-Authored-By` line (see the readme's AI disclosure).

## Conventions

Each rule says where it is checked. A rule the build checks needs no reviewer.

### Style

- `.editorconfig` and the files in `rules/` hold the style, and the build enforces it (`EnforceCodeStyleInBuild`).
  Explicit types rather than `var`, file-scoped namespaces, and the copyright header on every `.cs` file.
- A public type is in one of the namespaces of [the API reference](../api/index.md), and nowhere else. The fewer there are, the less a game
  has to remember, so a new one is decided in a design. A namespace below them is internal by default, and groups types by topic, such as
  `Graphics.Rendering` or `Input.Gamepads`. It is public when a game goes there for a need apart, to pick from a family whose names are too
  short to stand alone, as `System.IO.Compression` in .NET. Checked by KHI201. A folder has the name of its namespace, checked by IDE0130.
- Modifiers in .NET's default order, with the accessibility always written: `private static readonly`. Checked by
  IDE0036 and IDE0040.
- An `if` with an `else` or an `else if` has braces on every branch. An `if` alone, with one line, has none. Checked by
  RCS1126 and IDE0011.
- No article in a name, `HasGame` rather than `HasAGame`, and `EmitGameNames` rather than `EmitNamesOfTheGame`. The name
  of a test keeps its articles, since it reads as a sentence. Checked in review.
- A struct goes by value in the public API. `in` is accepted there only when a benchmark proves that it makes a game faster,
  and the pull request shows it. Inside Khaos, `in` is for a `readonly struct` over 16 bytes that goes through
  several calls on a hot path, such as an event, for the constructor of an event (KHI103), and for a P/Invoke that wants an
  address. Checked in review.
- Members in this order, checked in review: constants and fields, constructors, properties, operators, methods, then
  nested types. Within each, public first and private last, static before instance. Public and internal properties and
  methods are sorted A–Z. Private methods come in the order they are needed, each one near the first that calls it. In a
  struct, the properties that hold its data come first and keep their declaration order, since it sets the layout. The
  class of a game, in a demo or an example, is the exception. What it overrides follows the order the engine calls it,
  `Initialize`, `OnEvent`, `FixedUpdate`, `Update`, then `Draw`, so that it reads as the life of a frame.
- Internal and private code has no comment that says what the code does, since a good name says it better. A comment only
  says why, when the code cannot, such as what SDL answers when it fails, or a measure that explains an attribute.
- Internal and private code has no XML documentation. Two exceptions: the `/// <safety>` contract of an `unsafe` member
  says what its caller must guarantee, and the XML documentation of a test attribute that names an environment says what
  it offers. A member that uses a pointer it receives without being able to check it is `unsafe`.
- A question about the platform is asked in place or in an expression-bodied property, never kept in a field nor in
  `{ get; } =`, checked by KHI202: `static bool PlacedByTheSystem => OperatingSystem.IsBrowser();`. .NET knows the
  answer when it publishes for a platform, and removes the code of the others. Behind a field, the trimmer of the
  browser and of Android's CoreCLR keeps it. The property is named after its reason, not after the platform.

### Warnings and suggestions

- The analyzers are .NET's at `latest-all`, Microsoft's VS Threading analyzers and Roslynator.
- No warning and no suggestion in a file you touch. `dotnet format khaos.slnx --verify-no-changes --severity info
  --exclude-diagnostics CS8618` lists them. It does not apply the suppressors, so it would report the fields that KHS101 takes care of. The build does.
- To silence a rule, in this order:
  1. fix the code;
  2. else turn the rule off for a folder in `.editorconfig`, with its reason on the line above;
  3. else put `[SuppressMessage]` with its `Justification` on the member.

  Never `#pragma warning disable`.

### Async

- In `src/`, every `await` says where the code resumes, with `ConfigureAwait(true)` or `ConfigureAwait(false)`
  (CA2007). The games of the repository (the sandbox, the demos, the examples) turn CA2007 off, as application code.
- Never wait for a task with `.Wait()`, `.Result` or `GetAwaiter().GetResult()` (VSTHRD002).
- A method that returns a task ends with `Async`, and one that does not, never does (VSTHRD200, RCS1047).

### How an object ends

The word says who holds the object.

| The object | The word | Such as |
| :--- | :--- | :--- |
| Internal, so only Khaos holds it | `Dispose`, with `IDisposable` | `Renderer`, `NativeSession` |
| Internal, and created by the container | `Start` and `Stop`, without `IDisposable`. The container would dispose it before the services of the game | `KhaosEngine` |
| Internal, and what ends is the run of a game | `Start` and `End` | `GameRunner`, `GameLoop` |
| Public, and Khaos ends it | An `internal` method, the opposite of how it starts | `Open` and `Close` for `Window`, `Load` and `Unload` for `Texture` |
| A place given back, and the object goes on | `Release` | The slot of a custom event |
| A native function | The word of SDL | `SDL3.DestroyRenderer` |

- A public type that Khaos ends is never `IDisposable`. A game could dispose a texture that its other sprites share.
- A public type has a `Dispose` when the game ends it itself, such as the scope of `Canvas.Push`.
- Ending an object twice does nothing the second time.

### Interop

- Nothing from `src/Khaos/Interop/` reaches the public API. KHI005 (a type in Interop is not `internal`) and KHI008
  (a raw pointer on the public surface) fail the build.
- Read the `KHI` rules in [`docs/rules/`](https://github.com/kappaduck/khaos/tree/main/docs/rules) before touching
  `src/Khaos/Interop/`. A new binding goes in the partial class of its SDL header.

### Tests

- Writing the test first is welcome, not required. In a test class, the tests read as a story: the simplest case
  first, then each case that extends it. They are not sorted A–Z.
- A test is named after the member it tests, then what it does in that case, in PascalCase:
  `FromDegreesShouldStoreTheAngleInRadians`. A `bool` result reads `…ShouldReturnTrue…` or `…ShouldReturnFalse…`.
- One type per file, in the tests too, named after the type. When a test needs several small types that go together,
  such as a loader and what it gives, they share a folder of `Fixtures/`. A type that only one test class uses can be
  nested in it, and a group of events keeps its events beside it.
- When a test class covers several subjects, each subject has its own class, named after the type and the subject:
  `AssetLibraryPathTests` beside `AssetLibraryTests`.
- One case per test, with one act. A generator's output is one test (its snapshot with `Verify`), its diagnostics
  another. `Equals`, `==` and `!=` are three tests.
- Each input and the result of the act are variables, whose names say what they are for. The act is a line of its own,
  and the assertion only reads the result:

  ```csharp
  Asset<Texture> duck = Asset.Image("assets/duck.png");
  Asset<Texture> frog = Asset.Image("assets/frog.png");

  bool equal = duck.Equals(frog);

  await equal.Should().BeFalse();
  ```

- When the act throws, it stays in the lambda of `Assert.That`, with `ThrowsExactly`, since `Throws` also accepts a
  class that inherits from the one it names. Each call of the chain goes on its own line, aligned under `.That`, even
  when there is only one:

  ```csharp
  await Assert.That(() => Asset.Image(path))
              .ThrowsExactly<ArgumentException>()
              .WithParameterName("path");
  ```

- Many inputs for one behavior use `[Arguments]` or `[MethodDataSource]`. A test has no `if`, `for`, `foreach` or
  `while`; what holds for every element is one `All(…)` or `SequenceEqual`. A loop stays only when it is the act,
  such as the `foreach` of a type that gives its own enumerator.
- The object under test is a field of the test class, created where it is declared or in the constructor, and each
  test changes it for its case. TUnit creates a new instance of the class for every test, so the field starts the
  same every time.
- The constructor of the test class prepares each test, and `Dispose` cleans up after it. `[Before(Test)]` and
  `[After(Test)]` are for an `async` setup, or for several cleanups that must all run even when one of them fails.
  `Dispose` never runs when the constructor throws, so after a failed setup, read the first error.
- A case and its twin are both tested: X and Y, left and right, the press and the release, the keyboard, the mouse and
  the gamepad. Coverage does not show the missing one, since the same line often runs for both.
- A setup that several test classes repeat is a class of `tests/Shared/Engine`, such as `TestInput` for the devices
  and `TestGraphics` for the window and the renderer. It never creates the object under test.
- What is costly or shared is a fixture: `[ClassDataSource<T>]` with a `Shared` scope. A test never changes a shared
  fixture, since tests run at the same time.
- A test double the test asserts on is a mock; one that only feeds the code is a stub. Its name says which.
- A test that runs only under a condition says so with an attribute on the method: `[RunOn]` for an operating
  system, `[OffscreenOnly]`, `[RealScreenOnly]` or `[MultipleScreensOnly]` for the screen. Never a skip or an early
  `return` in its body.
- On the offscreen driver, a test asserts exact values: one screen of 1024 × 768 at (0, 0), a pixel density of 1, a
  refresh rate of 0, its whole area usable. On a real screen, it asserts what holds on any screen.
- The offscreen driver draws with SDL's software renderer, and Vulkan stays out of the process: SDL would try it for
  every renderer, and NVIDIA's driver sometimes crashes when that attempt ends. A test about the choice of the render
  driver unsets `SDL_RENDER_DRIVER` first, and its `Dispose` calls `VideoDriverSetup.RestoreRenderDriver()`.
- Allocation tests pass in Debug too. Keep constant data in a `static readonly` field outside the lambda of
  `Allocated.By`.
- A `[Test]` method always has a block body, never `=>`.

### Diagnostics

Khaos has two analyzer assemblies, with their own prefixes and numbering:

| Prefix  | Assembly                             | Runs for                 | Shipped                              |
| :------ | :----------------------------------- | :----------------------- | :----------------------------------- |
| `KHI`   | `KappaDuck.Khaos.Internal.Analyzers` | The source code of Khaos and its tests | Never                  |
| `KHAOS` | `KappaDuck.Khaos.Analyzers`          | Games using Khaos        | Inside the `KappaDuck.Khaos` package |

The first digit of a number is its topic. A new rule takes the next number of its topic, and a rule that leaves takes its
number with it. `DescriptorsTests` fails for a rule in the hundred of another topic.

| Codes | Topic |
| :---- | :---- |
| `KHAOS0xx` | Your project, reported by the MSBuild targets of the package and not by an analyzer |
| `KHAOS1xx` | The game |
| `KHAOS2xx` | Events |
| `KHAOS3xx` | Input |
| `KHAOS4xx` | Assets |
| `KHAOS5xx` | Drawing and mathematics |
| `KHAOS6xx` | Sound, kept for later |
| `KHAOS7xx` | Menus and interface, kept for later |
| `KHAOS8xx` | Files, languages and network, kept for later |
| `KHAOS9xx` | Tools for the developer, kept for later |
| `KHSxxx` | A warning of the compiler that a suppressor takes away, with the hundreds of `KHAOS` |
| `KHI0xx` | The interop |
| `KHI1xx` | The events, inside the engine |
| `KHI2xx` | The shape of the engine |
| `KHI3xx` | The tests |

The `KHI` pages are left out of the site's menu, since games never see them.

To add a rule:

1. Add the `DiagnosticDescriptor`, with a `helpLinkUri` pointing at `docs/rules/<id>.md`.
2. Add the row to `AnalyzerReleases.Unshipped.md`, or the build fails (RS2000).
3. Write the page: cause, why, reported, fix, not reported, suppressing. A `KHAOS` page is read by game authors:
   write it for them, and add it to its topic in `docs/rules/toc.yml` and `docs/rules/readme.md`.
   A suppressor (`KHS`) is in `Suppressions.cs` and not in the releases, and its page is listed apart in `docs/rules/readme.md`.
4. Write the tests, including one with the shape the code has **after** the source generators have run: a test
   compilation runs no generator.
