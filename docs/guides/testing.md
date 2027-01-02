# Test your game

Two stones fall side by side, and Kosmos loses two lives at once. It is not fair. After a stone, a shield should protect it for a second.

![Kosmos is in a golden ring, and a stone goes through it. Two lives are left](../images/guides/shield.webp)

On this page, you add this shield to the game of [When your game grows](growing.md), and you write its tests first. A *test* is a small piece of code that
checks a rule of your game. It helps you twice. Today it tells you when the shield is done, and in a month it tells you if you have just broken it.

## Red, green, clean

![Red, say what you want, and the test fails. Green, write what it asks, and the test passes. Clean, make the code nicer, and the test still passes. Then comes the next idea](../images/guides/test.svg)

You write what you want before you write the code. At first the test fails, since nothing exists yet. Then you write enough code for it to pass, and no more.
Many people work this way, and call it
[test-driven development](https://learn.microsoft.com/visualstudio/test/quick-start-test-driven-development-with-test-explorer), or TDD.

## Add a project for the tests

The tests have their own project, so the players never download them. They use [TUnit](https://tunit.dev/), which finds the tests and runs them. Its version goes
in `Directory.Packages.props`, beside the one of Khaos.

```xml
<PackageVersion Include="TUnit" Version="1.96.0" />
```

Create a folder `Pond.Tests` beside the others, with this file, `Pond.Tests.csproj`.

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="../Pond/Pond.csproj" />
    <PackageReference Include="TUnit" />
  </ItemGroup>
</Project>
```

Then add it to the solution, so your editor shows it.

```bash
dotnet sln add Pond.Tests
```

## The shield protects

What is a shield, for the game? Something that you start, and that is active after. Write it as if it existed, in `Pond.Tests/ShieldTests.cs`.

```csharp
namespace Pond.Tests;

public sealed class ShieldTests
{
    [Test]
    public async Task StartShouldProtect()
    {
        Shield shield = new();

        shield.Start(1f);

        await Assert.That(shield.Active).IsTrue();
    }
}
```

You have just decided the names, and how the game will use them, before any code. The check needs
[`await`](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/), so the method is `async Task`.

Run the tests like a game.

```bash
dotnet run --project Pond.Tests
```

```text
error CS0246: The type or namespace name 'Shield' could not be found
```

**Red.** There is no `Shield` yet, so write one, in `Pond/Shield.cs`.

```csharp
public sealed class Shield
{
    public bool Active { get; private set; }

    public void Start(float seconds) => Active = true;
}
```

```text
Test run summary: Passed!
  total: 1
  failed: 0
  succeeded: 1
```

**Green.** It never ends, and that is fine. No test asks for it yet.

## It ends after a second

Ask for it now, with a second test under the first one. `Step` tells the shield how much time has passed.

```csharp
[Test]
public async Task StepShouldEndShield()
{
    Shield shield = new();
    shield.Start(1f);

    shield.Step(1f);

    await Assert.That(shield.Active).IsFalse();
}
```

**Red**, since `Step` does not exist. The shield has to remember how much time is left.

```csharp
public sealed class Shield
{
    private float _left;

    public bool Active => _left > 0f;

    public void Start(float seconds) => _left = seconds;

    public void Step(float seconds) => _left -= seconds;
}
```

**Green**, for both. Look at `Active`. You wrote it again in another way, and the first test says that it still does its work. This is what the tests give you, a
net under you when you change something.

## Two shields at once

Later, a golden berry will protect Kosmos for three seconds. What if it eats one, then starts a shield of one second right after? It should keep the longest. Say
so.

```csharp
[Test]
public async Task StartShouldKeepLongestTime()
{
    Shield shield = new();
    shield.Start(3f);

    shield.Start(1f);
    shield.Step(2f);

    await Assert.That(shield.Active).IsTrue();
}
```

```text
failed StartShouldKeepLongestTime
  Expected to be true
  but found False
```

**Red.** The second shield took the place of the first one, and the player would lose two seconds without knowing why. One line changes in `Shield`.

```csharp
public void Start(float seconds) => _left = MathF.Max(_left, seconds);
```

**Green**, for the three of them. You found this mistake before it was in the game.

## Put it in the game

`Shield` works, and the game needs only a few lines in `Round.cs`.

```csharp
private readonly Shield _shield = new();
```

```csharp
// In Step, after Drop
_shield.Step(seconds);
```

```csharp
// In Catch, before _falling.RemoveAt(i), a stone goes through the shield
if (!thing.Good && _shield.Active)
    continue;
```

```csharp
// In Catch, where a stone takes a life
if (thing.Good)
{
    Berries++;
}
else
{
    Lives--;
    _shield.Start(1f);
}
```

```csharp
// In Draw, after Kosmos
if (_shield.Active)
    canvas.Draw(new Circle(_kosmos.Position, 62f), Color.Gold, 4f);
```

Now play. The tests know that the shield lasts one second, and only you can tell whether one second is enough.

## What to test

A test runs without your game. There is no window, no keyboard and no image, so it checks the rules, and you check the rest when you play.

| Test it | Play it |
| :--- | :--- |
| A rule with a number or a time, such as a shield, a combo or a price | What it looks like |
| A mistake that you have just fixed, so it never comes back | Whether the jump feels good |
| A small class of its own, such as `Shield` | What needs an image, a key or the mouse |

Your editor can also run the tests with a click. TUnit says [which setting to turn on](https://tunit.dev/docs/getting-started/running-your-tests) in Visual
Studio, Rider and Visual Studio Code.

> [!NOTE]
> You already know [xUnit](https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-xunit),
> [NUnit](https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-nunit) or
> [MSTest](https://learn.microsoft.com/dotnet/core/testing/unit-testing-csharp-with-mstest)? They work too. Put their versions in `Directory.Packages.props`, since
> the project that `dotnet new` makes for them has the versions in its own file, and stops with the error `NU1008`.
