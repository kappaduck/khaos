// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TUnit.Core.Executors;

namespace KappaDuck.Khaos.Tests.Mathematics;

internal sealed partial class SizeTests
{
    [Test]
    [Arguments(10f, 5f, false)]
    [Arguments(0f, 5f, false)]
    [Arguments(0f, 0f, false)]
    [Arguments(-1f, 5f, true)]
    [Arguments(5f, -1f, true)]
    [Arguments(float.NaN, 5f, true)]
    [Arguments(5f, float.NaN, true)]
    public async Task IsEmptyShouldReturnTrueOnlyForANegativeOrNaNDimension(float width, float height, bool expected)
    {
        Size size = new(width, height);

        bool empty = size.IsEmpty;

        await empty.Should().BeEqualTo(expected);
    }

    [Test]
    public async Task AreaShouldMultiplyTheDimensions()
    {
        Size size = new(2.5f, 4f);

        float area = size.Area;

        await area.Should().BeEqualTo(10f);
    }

    [Test]
    public async Task CeilingShouldGiveASizeTheContentFitsIn()
    {
        SizeI texture = new Size(120.2f, 18.7f).Ceiling();

        await texture.Should().BeEqualTo(new SizeI(121, 19));
    }

    [Test]
    public async Task FloorShouldRoundEachDimensionDown()
    {
        SizeI floored = new Size(7.5f, 2.6f).Floor();

        await floored.Should().BeEqualTo(new SizeI(7, 2));
    }

    [Test]
    public async Task RoundShouldSendHalvesAwayFromZero()
    {
        SizeI rounded = new Size(7.5f, 2.4f).Round();

        await rounded.Should().BeEqualTo(new SizeI(8, 2));
    }

    [Test]
    public async Task TruncateShouldRoundEachDimensionTowardZero()
    {
        SizeI truncated = new Size(7.9f, 2.6f).Truncate();

        await truncated.Should().BeEqualTo(new SizeI(7, 2));
    }

    [Test]
    public async Task MultiplyingByAScalarShouldScaleBothDimensions()
    {
        Size result = new Size(16f, 24f) * 2f;

        await result.Should().BeEqualTo(new Size(32f, 48f));
    }

    [Test]
    public async Task MultiplyingAScalarByASizeShouldScaleBothDimensions()
    {
        Size result = 0.5f * new Size(16f, 24f);

        await result.Should().BeEqualTo(new Size(8f, 12f));
    }

    [Test]
    public async Task DivisionShouldDivideBothDimensions()
    {
        Size result = new Size(16f, 24f) / 4f;

        await result.Should().BeEqualTo(new Size(4f, 6f));
    }

    [Test]
    public async Task EqualsShouldReturnTrueForASizeWithTheSameDimensions()
    {
        Size size = new(640f, 360f);

        bool result = size.Equals(new Size(640f, 360f));

        await result.Should().BeTrue();
    }

    [Test]
    [Arguments(641f, 360f)]
    [Arguments(640f, 361f)]
    public async Task EqualsShouldReturnFalseForASizeThatDiffersByOneDimension(float width, float height)
    {
        Size size = new(640f, 360f);

        bool result = size.Equals(new Size(width, height));

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsShouldTreatNaNAsEqualToNaN()
    {
        Size size = new(float.NaN, 0f);

        bool result = size.Equals(new Size(float.NaN, 0f));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsShouldReturnTrueForNegativeZero()
    {
        Size size = new(0f, 0f);

        bool result = size.Equals(new Size(float.NegativeZero, 0f));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnTrueForTheSameSizeBoxed()
    {
        Size size = new(640f, 360f);
        object boxed = new Size(640f, 360f);

        bool result = size.Equals(boxed);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForNull()
    {
        Size size = new(640f, 360f);

        bool result = size.Equals(null);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForAnotherType()
    {
        Size size = new(640f, 360f);
        object extent = new Vector2(640f, 360f);

        bool result = size.Equals(extent);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task GetHashCodeShouldMatchForEqualSizes()
    {
        int hash = new Size(640f, 360f).GetHashCode();

        await hash.Should().BeEqualTo(new Size(640f, 360f).GetHashCode());
    }

    [Test]
    public async Task GetHashCodeShouldMatchForZeroAndNegativeZero()
    {
        int hash = new Size(0f, 0f).GetHashCode();

        await hash.Should().BeEqualTo(new Size(float.NegativeZero, 0f).GetHashCode());
    }

    [Test]
    public async Task EqualityShouldReturnTrueForIdenticalSizes()
    {
        Size size = new(1f, 1f);

        bool result = size == new Size(1f, 1f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualityShouldReturnFalseForSizesThatDifferByTheSmallestAmount()
    {
        bool result = new Size(1f, 1f) == new Size(1f + 1e-6f, 1f);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualityShouldTreatNaNAsEqualToNaN()
    {
        Size size = new(float.NaN, 0f);

        bool result = size == new Size(float.NaN, 0f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityShouldReturnTrueForDifferentSizes()
    {
        bool result = new Size(640f, 360f) != new Size(640f, 480f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityShouldReturnFalseForIdenticalSizes()
    {
        Size size = new(640f, 360f);

        bool result = size != new Size(640f, 360f);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task IsApproximatelyShouldReturnTrueForASizeWithinTheTolerance()
    {
        bool result = new Size(1f, 1f).IsApproximately(new Size(1f + 1e-6f, 1f), 1e-5f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task IsApproximatelyShouldReturnTrueForASizeExactlyAtTheTolerance()
    {
        bool result = new Size(1.5f, 0.5f).IsApproximately(new Size(1f, 1f), 0.5f);

        await result.Should().BeTrue();
    }

    [Test]
    [Arguments(1.1f, 1f)]
    [Arguments(1f, 1.1f)]
    public async Task IsApproximatelyShouldReturnFalseForASizeOutsideTheTolerance(float width, float height)
    {
        bool result = new Size(1f, 1f).IsApproximately(new Size(width, height), 1e-5f);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task ExplicitOperatorShouldConvertToVector2()
    {
        Vector2 extent = (Vector2)new Size(640f, 360f);

        await extent.Should().BeEqualTo(new Vector2(640f, 360f));
    }

    [Test]
    public async Task DeconstructShouldGiveBothDimensions()
    {
        (float width, float height) = new Size(640f, 360f);

        await (width, height).Should().BeEqualTo((640f, 360f));
    }

    [Test]
    [Culture("fr-CA")]
    public async Task ToStringShouldUseTheCurrentCulture()
    {
        string result = new Size(1280.5f, 720f).ToString();

        await result.Should().BeEqualTo("(1280,5; 720)");
    }

    [Test]
    public async Task TryFormatShouldWriteTheSameTextAsToString()
    {
        Size value = new(1.5f, 2.5f);
        CultureInfo culture = CultureInfo.GetCultureInfo("fr-CA");
        char[] buffer = new char[64];

        value.TryFormat(buffer, out int written, default, culture);

        await new string(buffer, 0, written).Should().BeEqualTo(value.ToString(null, culture));
    }

    [Test]
    public async Task TryFormatShouldReturnFalseWhenTheDestinationIsTooSmall()
    {
        Size value = new(1.5f, 2.5f);
        char[] buffer = new char[4];

        bool result = value.TryFormat(buffer, out int written, default, CultureInfo.InvariantCulture);

        await result.Should().BeFalse();
        await written.Should().BeZero();
    }

    [Test]
    public async Task TryFormatUtf8ShouldWriteTheSameTextAsToString()
    {
        Size value = new(1280.5f, 720f);
        CultureInfo culture = CultureInfo.GetCultureInfo("fr-CA");
        byte[] buffer = new byte[64];

        value.TryFormat(buffer, out int written, default, culture);

        await Encoding.UTF8.GetString(buffer, 0, written).Should().BeEqualTo(value.ToString(null, culture));
    }

    [Test]
    public async Task ToStringShouldWriteBothDimensions()
    {
        string result = new Size(1280.5f, 720f).ToString(null, CultureInfo.InvariantCulture);

        await result.Should().BeEqualTo("(1280.5, 720)");
    }

    [Test]
    public async Task SerializeShouldWriteOnlyTheDimensions()
    {
        string json = JsonSerializer.Serialize(new Size(1.5f, 2f), SizeJsonContext.Default.Size);

        await json.Should().BeEqualTo("""{"Width":1.5,"Height":2}""");
    }

    [Test]
    public async Task DeserializeShouldGiveTheSizeBack()
    {
        Size size = JsonSerializer.Deserialize("""{"Width":1.5,"Height":2}""", SizeJsonContext.Default.Size);

        await size.Should().BeEqualTo(new Size(1.5f, 2f));
    }

    [JsonSerializable(typeof(Size))]
    private sealed partial class SizeJsonContext : JsonSerializerContext;
}
