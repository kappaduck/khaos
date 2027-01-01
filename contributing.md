# Contributing to Khaos

This page takes you from a clone of the repository to a pull request that is ready to merge.

## Get it running

You need Git and the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0). The browser also needs one
workload, installed once.

```bash
dotnet workload install wasm-tools

git clone https://github.com/kappaduck/khaos.git
cd khaos

dotnet build khaos.slnx
dotnet test --solution tests.slnf
```

There is no C or C++ to compile. SDL, the native library under Khaos, comes ready from NuGet.

> [!TIP]
> On Windows, clone into a short path such as `C:\dev\khaos`. Some test files have long names, and Windows limits the length
> of a path.

## Try your change

The sandbox is a small game of your own, to play with the engine while you change it.

```bash
dotnet run --project sandbox/Desktop
dotnet run --project sandbox/Web        # prints an address to open in your browser
```

The first build creates `sandbox/Program.cs`. Write what you want in that folder, and put your images in
`sandbox/assets/`. Git ignores both.

## Find your way

| Folder | What is inside | Read first |
| :--- | :--- | :--- |
| `src/Khaos/` | The engine | [The API reference](docs/api/index.md) |
| `src/Khaos.Templates/` | What `dotnet new khaos` creates | |
| `analyzers/` | The errors and suggestions that appear while you type | [Add a rule](analyzers/readme.md) |
| `tests/` | The tests | [Write a test](tests/readme.md) |
| `performance/` | The benchmarks | [Measure a change](performance/readme.md) |
| `docs/` | The website, the examples and the designs | [Write the docs](docs/readme.md) |
| `demo/` | Whole games made with Khaos | [Add a demo](demo/readme.md) |
| `native/` | The scripts that build SDL | [Native libraries](native/readme.md) |
| `tools/` | The scripts of the repository | [The tools](tools/readme.md), [publish a version](tools/release/readme.md) |

## Write the code

The build is the first reviewer. It checks the style, the namespaces, the async code and the calls to SDL, and it tells
you what to fix. A warning on your machine is an error on GitHub.

What the build cannot check is below.

### Names

No article in a name. Write `HasGame`, not `HasAGame`.

### Comments

Internal and private code has no comment that says what it does, since a good name says it better. Write one only for a
*why* that the code cannot show.

```csharp
// SDL answers 0 for a screen that is gone.
if (display is 0)
    return false;
```

Public code has XML comments. They appear in the editor of the person who makes a game, so keep them to a sentence or two.

### The order of a type

1. Constants and fields
2. Constructors
3. Properties
4. Operators
5. Methods
6. Nested types

In each group, public comes before private, and static before instance. Public and internal members go from A to Z.
Private methods stay near the first method that calls them.

Two types have an order of their own.

- **A struct** starts with the properties that hold its data, such as `X`, `Y`, `Width` and `Height`.
- **A game**, in a demo or an example, follows the life of a frame: `Initialize`, `OnEvent`, `FixedUpdate`, `Update`, `Draw`.

### Speed

Code that runs every frame allocates nothing. When you change it, add a test in `tests/Khaos.Allocations.Tests`, and a
[benchmark](performance/readme.md) when its time matters too.

A public method takes a struct by value. Use `in` there only when a benchmark shows that a game gets faster.

### How an object ends

| Who ends it | Write | Example |
| :--- | :--- | :--- |
| The person who makes the game | `Dispose` | The scope of `Canvas.Push` |
| Khaos, and the type is public | An internal method, the opposite of how it starts | `Load` and `Unload` for `Texture` |
| Khaos, and the type is internal | `Dispose` | `Renderer` |
| Khaos, and the container creates it | `Start` and `Stop` | `KhaosEngine` |

A public type that Khaos ends is never `IDisposable`. Otherwise a game could dispose an image that its other sprites
still use. Ending an object twice does nothing the second time.

### Calls to SDL

They all live in `src/Khaos/Interop/`, and nothing from that folder is public. A new call goes in the file of its SDL
header, such as `SDL3.video.cs`. The [`KHI` rules](docs/rules) explain each mistake the build finds there.

### When a warning is wrong

1. Fix the code, if you can.
2. Otherwise, turn the rule off for the folder in its `.editorconfig`, with the reason on the line above.
3. Otherwise, add `[SuppressMessage]` with its `Justification` on the member.

Never use `#pragma warning disable`.

## Open a pull request

A bug or a new feature starts with an issue, so we agree on it before you write it.

- [ ] It is about one topic, and its title says what it did, such as `Added gamepads`.
- [ ] Each change of behavior has a test. A bug fix has the test that failed before it.
- [ ] You ran it on the desktop and in the browser.
- [ ] A new public member has its XML comment, and its guide says how to use it.
- [ ] `changelog.md` has a line, when someone who makes a game can see the change.
- [ ] A commit with text written by an AI has a `Co-Authored-By` line. The code is written by hand.

GitHub then builds everything on Windows and Linux, runs the tests, and comments on your pull request.
