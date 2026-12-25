// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using TUnit.Core.Executors;

namespace KappaDuck.Khaos.Tests;

internal sealed class GameTimeTests
{
    private readonly GameTime _third = new(0.5f, 1.5, 3);

    [Test]
    public async Task EqualsShouldReturnTrueForTheSameTick()
    {
        bool result = _third.Equals(new GameTime(0.5f, 1.5, 3));

        await result.Should().BeTrue();
    }

    [Test]
    [Arguments(0.25f, 1.5, 3L)]
    [Arguments(0.5f, 2.0, 3L)]
    [Arguments(0.5f, 1.5, 4L)]
    public async Task EqualsShouldReturnFalseForATickThatDiffersByOneValue(float delta, double total, long tick)
    {
        GameTime other = new(delta, total, tick);

        bool result = _third.Equals(other);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsObjectShouldReturnTrueForTheSameTickBoxed()
    {
        object boxed = new GameTime(0.5f, 1.5, 3);

        bool result = _third.Equals(boxed);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualityOperatorShouldReturnTrueForTheSameTick()
    {
        bool result = _third == new GameTime(0.5f, 1.5, 3);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityOperatorShouldReturnTrueForAnotherTick()
    {
        bool result = _third != new GameTime(0.5f, 2.0, 4);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task GetHashCodeShouldMatchForTheSameTick()
    {
        int hash = _third.GetHashCode();

        await hash.Should().BeEqualTo(new GameTime(0.5f, 1.5, 3).GetHashCode());
    }

    [Test]
    [Culture("en-US")]
    public async Task ToStringShouldListTheDeltaTheTotalAndTheTick()
    {
        string text = _third.ToString();

        await text.Should().BeEqualTo("GameTime { Delta = 0.5, Total = 1.5, Tick = 3 }");
    }

    [Test]
    public async Task EqualsShouldReturnTrueForATickMadeByAGame()
    {
        GameTime made = new() { Delta = 0.5f, Total = 1.5, Tick = 3 };

        bool result = _third.Equals(made);

        await result.Should().BeTrue();
    }

    [Test]
    [Arguments(0.25f, 1.5)]
    [Arguments(0.5f, 2.0)]
    public async Task EqualsShouldReturnFalseForAnotherRealTime(float realDelta, double realTotal)
    {
        GameTime other = new(0.5f, 1.5, 3, realDelta, realTotal);

        bool result = _third.Equals(other);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task GetHashCodeShouldMatchForATickMadeByAGame()
    {
        GameTime made = new() { Delta = 0.5f, Total = 1.5, Tick = 3 };

        int hash = made.GetHashCode();

        await hash.Should().BeEqualTo(_third.GetHashCode());
    }

    [Test]
    public async Task RealShouldGiveTheTimeWithoutTheSpeedOfTheClock()
    {
        GameTime slowed = new(0.25f, 1.5, 3, 0.5f, 2.0);

        GameTime real = slowed.Real;

        await real.Should().BeEqualTo(new GameTime(0.5f, 2.0, 3));
    }

    [Test]
    public async Task RealShouldBeTheTickItselfWhenAGameMakesIt()
    {
        GameTime made = new() { Delta = 0.5f };

        GameTime real = made.Real;

        await real.Should().BeEqualTo(made);
    }

    [Test]
    public async Task RealShouldStayTheSameWhenAGameChangesTheDelta()
    {
        GameTime slowed = _third with { Delta = 0.25f };

        GameTime real = slowed.Real;

        await real.Should().BeEqualTo(_third);
    }
}
