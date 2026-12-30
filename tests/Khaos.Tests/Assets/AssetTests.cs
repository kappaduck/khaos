// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Tests.Fixtures.Ponds;

namespace KappaDuck.Khaos.Tests.Assets;

internal sealed class AssetTests
{
    [Test]
    public async Task ImageShouldKeepThePath()
    {
        Asset<Texture> duck = Asset.Image("assets/duck.png");

        await duck.Path.Should().BeEqualTo("assets/duck.png");
    }

    [Test]
    public async Task ImageShouldThrowWhenThePathIsNull()
    {
        await Assert.That(static () => Asset.Image(null!))
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    [Arguments("")]
    [Arguments(" ")]
    public async Task ImageShouldThrowWhenThePathIsEmptyOrOnlySpaces(string path)
    {
        await Assert.That(() => Asset.Image(path))
                    .ThrowsExactly<ArgumentException>()
                    .WithParameterName("path");
    }

    [Test]
    [Arguments("")]
    [Arguments(" ")]
    public async Task CustomShouldThrowWhenThePathIsEmptyOrOnlySpaces(string path)
    {
        await Assert.That(() => Asset.Custom<Pond, PondLoader>(path))
                    .ThrowsExactly<ArgumentException>()
                    .WithParameterName("path");
    }

    [Test]
    [Arguments(0, 64)]
    [Arguments(64, 0)]
    [Arguments(-1, 64)]
    public async Task PlaceholderImageShouldThrowForASizeBelowOne(int width, int height)
    {
        await Assert.That(() => Asset.PlaceholderImage("assets/boss.png", width, height))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    [Arguments("")]
    [Arguments(" ")]
    public async Task PlaceholderImageShouldThrowWhenThePathIsEmptyOrOnlySpaces(string path)
    {
        await Assert.That(() => Asset.PlaceholderImage(path, 64, 64))
                    .ThrowsExactly<ArgumentException>()
                    .WithParameterName("path");
    }

    [Test]
    public async Task PathShouldBeEmptyByDefault()
    {
        Asset<Texture> asset = default;

        await asset.Path.Should().BeEmpty();
    }

    [Test]
    public async Task EqualsShouldReturnTrueForTheSamePath()
    {
        Asset<Texture> duck = Asset.Image("assets/duck.png");
        Asset<Texture> sameDuck = Asset.Image("assets/duck.png");

        bool equal = duck.Equals(sameDuck);

        await equal.Should().BeTrue();
    }

    [Test]
    public async Task EqualsShouldReturnFalseForAnotherPath()
    {
        Asset<Texture> duck = Asset.Image("assets/duck.png");
        Asset<Texture> frog = Asset.Image("assets/frog.png");

        bool equal = duck.Equals(frog);

        await equal.Should().BeFalse();
    }

    [Test]
    public async Task EqualsShouldReturnFalseWhenOnlyTheCaseOfThePathDiffers()
    {
        Asset<Texture> lowerCase = Asset.Image("assets/duck.png");
        Asset<Texture> upperCase = Asset.Image("assets/Duck.png");

        bool equal = lowerCase.Equals(upperCase);

        await equal.Should().BeFalse();
    }

    [Test]
    public async Task EqualsShouldReturnTrueForTheSameLoader()
    {
        Asset<Pond> harbor = Asset.Custom<Pond, PondLoader>("assets/harbor.pond");
        Asset<Pond> sameHarbor = Asset.Custom<Pond, PondLoader>("assets/harbor.pond");

        bool equal = harbor.Equals(sameHarbor);

        await equal.Should().BeTrue();
    }

    [Test]
    public async Task EqualsShouldReturnFalseForAnotherLoader()
    {
        Asset<Pond> harbor = Asset.Custom<Pond, PondLoader>("assets/harbor.pond");
        Asset<Pond> otherLoader = Asset.Custom<Pond, EmptyPondLoader>("assets/harbor.pond");

        bool equal = harbor.Equals(otherLoader);

        await equal.Should().BeFalse();
    }

    [Test]
    public async Task EqualsShouldReturnTrueForAnObjectWithTheSamePath()
    {
        Asset<Texture> duck = Asset.Image("assets/duck.png");
        object sameDuck = Asset.Image("assets/duck.png");

        bool equal = duck.Equals(sameDuck);

        await equal.Should().BeTrue();
    }

    [Test]
    public async Task EqualsShouldReturnFalseForAnObjectThatIsNotAnAsset()
    {
        Asset<Texture> duck = Asset.Image("assets/duck.png");
        object path = "assets/duck.png";

        bool equal = duck.Equals(path);

        await equal.Should().BeFalse();
    }

    [Test]
    public async Task EqualityOperatorShouldReturnTrueForTheSamePath()
    {
        Asset<Texture> duck = Asset.Image("assets/duck.png");
        Asset<Texture> sameDuck = Asset.Image("assets/duck.png");

        bool equal = duck == sameDuck;

        await equal.Should().BeTrue();
    }

    [Test]
    public async Task InequalityOperatorShouldReturnTrueForAnotherPath()
    {
        Asset<Texture> duck = Asset.Image("assets/duck.png");
        Asset<Texture> frog = Asset.Image("assets/frog.png");

        bool different = duck != frog;

        await different.Should().BeTrue();
    }

    [Test]
    public async Task GetHashCodeShouldBeTheSameForTheSamePath()
    {
        Asset<Texture> duck = Asset.Image("assets/duck.png");
        Asset<Texture> sameDuck = Asset.Image("assets/duck.png");

        int hash = duck.GetHashCode();

        await hash.Should().BeEqualTo(sameDuck.GetHashCode());
    }

    [Test]
    public async Task ToStringShouldGiveThePath()
    {
        Asset<Texture> duck = Asset.Image("assets/duck.png");

        string text = duck.ToString();

        await text.Should().BeEqualTo("assets/duck.png");
    }
}
