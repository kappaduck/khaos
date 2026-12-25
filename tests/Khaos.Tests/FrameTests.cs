// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using TUnit.Core.Executors;

namespace KappaDuck.Khaos.Tests;

internal sealed class FrameTests
{
    private static readonly GameTime _second = new(0.25f, 0.5, 2);

    private readonly Frame _halfway = new(0.5f, in _second);

    [Test]
    public async Task EqualsShouldReturnTrueForTheSameFrame()
    {
        bool result = _halfway.Equals(new Frame(0.5f, in _second));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsShouldReturnFalseForAnotherAlpha()
    {
        bool result = _halfway.Equals(new Frame(0.25f, in _second));

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsObjectShouldReturnTrueForTheSameFrameBoxed()
    {
        object boxed = new Frame(0.5f, in _second);

        bool result = _halfway.Equals(boxed);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualityOperatorShouldReturnTrueForTheSameFrame()
    {
        bool result = _halfway == new Frame(0.5f, in _second);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityOperatorShouldReturnTrueForAnotherAlpha()
    {
        bool result = _halfway != new Frame(0.25f, in _second);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task GetHashCodeShouldMatchForTheSameFrame()
    {
        int hash = _halfway.GetHashCode();

        await hash.Should().BeEqualTo(new Frame(0.5f, in _second).GetHashCode());
    }

    [Test]
    [Culture("en-US")]
    public async Task ToStringShouldGiveTheAlphaAndTheTime()
    {
        string text = _halfway.ToString();

        await text.Should().BeEqualTo("Frame { Alpha = 0.5, Time = GameTime { Delta = 0.25, Total = 0.5, Tick = 2 } }");
    }

    [Test]
    public async Task EqualsShouldReturnFalseForAnotherTime()
    {
        GameTime third = new(0.25f, 0.75, 3);

        bool result = _halfway.Equals(new Frame(0.5f, in third));

        await result.Should().BeFalse();
    }
}
