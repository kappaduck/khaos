# Tests

```bash
dotnet test --solution tests.slnf                                             # without a window
dotnet test --solution tests.slnf -- --test-parameter video-driver=default    # with real windows
```

The first command is enough for most changes. Run the second one too after a change to the window or the input.

| Project | What it tests |
| :--- | :--- |
| `Khaos.Tests` | The engine |
| `Khaos.Allocations.Tests` | That what runs every frame allocates nothing |
| `Khaos.Analyzers.Tests` | The rules, their fixes and the code generators |
| `Khaos.Tools.Tests` | The scripts of `tools/` |
| `Shared/` | What several projects use, such as a fake keyboard |

They use [TUnit](https://tunit.dev/).

## Write a test

A test checks one thing. Its name says the member, then what it does.

```csharp
[Test]
public async Task EqualsShouldReturnFalseForAnotherImage()
{
    Asset<Texture> duck = Asset.Image("assets/duck.png");
    Asset<Texture> frog = Asset.Image("assets/frog.png");

    bool equal = duck.Equals(frog);

    await equal.Should().BeFalse();
}
```

- **Prepare, act, check.** The act has its own line, and its result has a name.
- **No `if` and no loop.** For many inputs, use `[Arguments]` or `[MethodDataSource]`.
- **Test the twins.** X and Y, left and right, pressed and released. The coverage does not show the one you forgot.
- **Go from the simplest case to the hardest**, so the class reads as a story.
- **A block body**, never `=>`.

### An exception

```csharp
await Assert.That(() => Asset.Image(path))
            .ThrowsExactly<ArgumentException>()
            .WithParameterName("path");
```

`Throws` also accepts a class that inherits from the one you name, so use `ThrowsExactly`.

### Setup

- The object you test is a field of the class. TUnit creates the class again for each test, so it is always new.
- The constructor prepares the test, and `Dispose` cleans up. Use `[Before(Test)]` and `[After(Test)]` when it is `async`.
- When several classes need the same setup, look in `Shared/Engine` first. `TestInput` gives the devices, and
  `TestGraphics` the window and the renderer.
- What is slow to create is shared with `[ClassDataSource<T>]`. Never change it in a test, since tests run at the same time.

### A test that cannot run everywhere

Put an attribute on it, never an `if` in its body.

| Attribute | It runs |
| :--- | :--- |
| `[RunOn]` | On one operating system |
| `[OffscreenOnly]` | Without a window |
| `[RealScreenOnly]` | With real windows |
| `[MultipleScreensOnly]` | With at least two screens |

Without a window, there is one screen of 1024 × 768 at (0, 0), so check exact values. With real windows, check what is true
on any screen.

> [!WARNING]
> Drawing without a window never uses Vulkan, since NVIDIA's driver sometimes crashes there. A test that chooses the render
> driver unsets `SDL_RENDER_DRIVER`, then calls `VideoDriverSetup.RestoreRenderDriver()` in its `Dispose`.

## Coverage

A pull request fails when the tests run less than 85% of the lines. To see the number on your machine:

```bash
dotnet test --solution tests.slnf -- --coverage --coverage-output-format cobertura
```

## Mutation testing

A line that runs is not always a line that is checked. [Stryker.NET](https://stryker-mutator.io/docs/stryker-net/introduction/)
breaks the code on purpose, a little at a time, and runs the tests. When they still pass, a test is missing. It comments on
the pull request, and never fails it.

```bash
dotnet tool restore
cd tests/Khaos.Analyzers.Tests
dotnet stryker -f ../stryker-config.json -p Khaos.Analyzers.csproj --since:main
```

It works on the analyzers. Stryker.NET 5.2.0 cannot build the engine yet, because of its memory safety rules.
