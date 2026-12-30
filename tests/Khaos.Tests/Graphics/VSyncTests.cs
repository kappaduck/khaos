// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;

namespace KappaDuck.Khaos.Tests.Graphics;

internal sealed class VSyncTests
{
    public static IEnumerable<Func<(VSync VSync, string Name)>> Names()
    {
        yield return static () => (VSync.Disabled, "Disabled");
        yield return static () => (VSync.Enabled, "Enabled");
        yield return static () => (VSync.Adaptive, "Adaptive");
        yield return static () => (VSync.Every(3), "Every(3)");
    }

    [Test]
    public async Task DefaultShouldBeDisabled()
    {
        VSync vsync = default;

        await vsync.Should().BeEqualTo(VSync.Disabled);
    }

    [Test]
    public async Task EveryShouldGiveEnabledForEveryRefresh()
    {
        VSync vsync = VSync.Every(1);

        await vsync.Should().BeEqualTo(VSync.Enabled);
    }

    [Test]
    public async Task EveryShouldKeepTheNumberOfRefreshes()
    {
        VSync vsync = VSync.Every(2);

        await vsync.Should().BeEqualTo(VSync.Every(2));
    }

    [Test]
    public async Task EveryShouldNotBeEnabledForMoreThanOneRefresh()
    {
        VSync vsync = VSync.Every(2);

        await vsync.Should().NotBeEqualTo(VSync.Enabled);
    }

    [Test]
    [Arguments(0)]
    [Arguments(-1)]
    [Arguments(5)]
    public async Task EveryShouldRejectWhatIsNotFrom1To4(int refreshes)
    {
        ArgumentOutOfRangeException exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => VSync.Every(refreshes));

        await exception.ParamName.Should().BeEqualTo("refreshes");
    }

    [Test]
    public async Task EqualsObjectShouldReturnTrueForTheSameVSyncBoxed()
    {
        object boxed = VSync.Every(2);

        bool result = VSync.Every(2).Equals(boxed);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForNull()
    {
        bool result = VSync.Enabled.Equals(null);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForAnotherType()
    {
        object interval = VSync.Enabled.Interval;

        bool result = VSync.Enabled.Equals(interval);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualityOperatorShouldReturnTrueForTheSameVSync()
    {
        bool result = VSync.Every(2) == VSync.Every(2);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityOperatorShouldReturnTrueForAnotherVSync()
    {
        bool result = VSync.Every(2) != VSync.Every(3);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityOperatorShouldReturnFalseForTheSameVSync()
    {
        bool result = VSync.Every(2) != VSync.Every(2);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task GetHashCodeShouldMatchForEqualVSyncs()
    {
        int expected = VSync.Every(3).GetHashCode();

        int hash = VSync.Every(3).GetHashCode();

        await hash.Should().BeEqualTo(expected);
    }

    [Test]
    [MethodDataSource(nameof(Names))]
    public async Task ToStringShouldNameTheVSync(VSync vsync, string name)
    {
        string text = vsync.ToString();

        await text.Should().BeEqualTo(name);
    }

    [Test]
    [Arguments("true", 1)]
    [Arguments("True", 1)]
    [Arguments("false", 0)]
    [Arguments("adaptive", -1)]
    [Arguments("ADAPTIVE", -1)]
    [Arguments("0", 0)]
    [Arguments("1", 1)]
    [Arguments("2", 2)]
    [Arguments("4", 4)]
    [Arguments(" 2 ", 2)]
    public async Task TryParseShouldReadASettingsValue(string value, int expected)
    {
        bool parsed = VSync.TryParse(value, out VSync vsync);

        await parsed.Should().BeTrue();
        await vsync.Interval.Should().BeEqualTo(expected);
    }

    [Test]
    [Arguments("maybe")]
    [Arguments("-1")]
    [Arguments("")]
    [Arguments("1.5")]
    [Arguments("5")]
    [Arguments("60")]
    public async Task TryParseShouldReturnFalseForAnUnknownValue(string value)
    {
        bool parsed = VSync.TryParse(value, out _);

        await parsed.Should().BeFalse();
    }
}
