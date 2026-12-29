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

internal sealed partial class PointITests
{
    [Test]
    public async Task SubtractingTwoPointsShouldGiveAVector2()
    {
        PointI cursor = new(640, 360);
        PointI anchor = new(600, 400);

        Vector2 drag = cursor - anchor;

        await drag.Should().BeEqualTo(new Vector2(40f, -40f));
    }

    [Test]
    public async Task SubtractingFarApartPointsShouldNotOverflow()
    {
        Vector2 span = new PointI(int.MaxValue, 0) - new PointI(int.MinValue, 0);

        await span.X.Should().BeEqualTo(4_294_967_295f);
    }

    [Test]
    public async Task DistanceShouldNotOverflowForLargeCoordinates()
    {
        float distance = PointI.Distance(new PointI(0, 0), new PointI(50_000, 0));

        await distance.Should().BeEqualTo(50_000f);
    }

    [Test]
    public async Task DistanceSquaredShouldBeTheSquareOfTheDistance()
    {
        long distance = PointI.DistanceSquared(new PointI(1, 2), new PointI(4, 6));

        await distance.Should().BeEqualTo(25L);
    }

    [Test]
    public async Task DistanceSquaredShouldNotOverflowForPointsFarApart()
    {
        long distance = PointI.DistanceSquared(new PointI(-1_000_000_000, 0), new PointI(1_000_000_000, 0));

        await distance.Should().BeEqualTo(4_000_000_000_000_000_000L);
    }

    [Test]
    public async Task DistanceSquaredShouldStayExactAboveTheFloatPrecision()
    {
        long distance = PointI.DistanceSquared(new PointI(0, 0), new PointI(16_777_217, 0));

        await distance.Should().BeEqualTo(281_475_010_265_089L);
    }

    [Test]
    public async Task ClampShouldKeepACellInside()
    {
        PointI clamped = new PointI(15, 25).Clamp(new RectI(10, 20, 30, 40));

        await clamped.Should().BeEqualTo(new PointI(15, 25));
    }

    [Test]
    [Arguments(5, 25, 10, 25)]
    [Arguments(40, 25, 39, 25)]
    [Arguments(15, 5, 15, 20)]
    [Arguments(15, 60, 15, 59)]
    public async Task ClampShouldMoveACellOutsideToTheNearestCell(int x, int y, int expectedX, int expectedY)
    {
        PointI clamped = new PointI(x, y).Clamp(new RectI(10, 20, 30, 40));

        await clamped.Should().BeEqualTo(new PointI(expectedX, expectedY));
    }

    [Test]
    [Arguments(0, 40)]
    [Arguments(30, 0)]
    public async Task ClampShouldThrowForAnEmptyRect(int width, int height)
    {
        RectI empty = new(10, 20, width, height);

        await Assert.That(() => new PointI(15, 25).Clamp(empty))
                    .ThrowsExactly<ArgumentException>()
                    .WithParameterName("bounds");
    }

    [Test]
    [Arguments(1, 0, 5, 7)]
    [Arguments(0, -1, 4, 6)]
    public async Task OffsetShouldStepToANeighboringCell(int dx, int dy, int expectedX, int expectedY)
    {
        PointI neighbor = new PointI(4, 7).Offset(dx, dy);

        await neighbor.Should().BeEqualTo(new PointI(expectedX, expectedY));
    }

    [Test]
    public async Task AddingADisplacementShouldGiveAFloatingPointLocation()
    {
        Point result = new PointI(10, 10) + new Vector2(0.5f, -0.25f);

        await result.Should().BeEqualTo(new Point(10.5f, 9.75f));
    }

    [Test]
    public async Task SubtractingADisplacementShouldGiveAFloatingPointLocation()
    {
        Point result = new PointI(10, 10) - new Vector2(0.5f, -0.25f);

        await result.Should().BeEqualTo(new Point(9.5f, 10.25f));
    }

    [Test]
    public async Task ImplicitOperatorShouldConvertToPoint()
    {
        Point point = new PointI(3, -4);

        await point.Should().BeEqualTo(new Point(3f, -4f));
    }

    [Test]
    public async Task ExplicitOperatorShouldConvertToVector2()
    {
        Vector2 vector = (Vector2)new PointI(3, -4);

        await vector.Should().BeEqualTo(new Vector2(3f, -4f));
    }

    [Test]
    public async Task SubtractingAPointIFromAPointShouldGiveADisplacement()
    {
        Vector2 result = new Point(10.5f, 3f) - new PointI(10, 1);

        await result.Should().BeEqualTo(new Vector2(0.5f, 2f));
    }

    [Test]
    public async Task EqualsShouldReturnTrueForAPointWithTheSameCoordinates()
    {
        PointI point = new(2, 3);

        bool result = point.Equals(new PointI(2, 3));

        await result.Should().BeTrue();
    }

    [Test]
    [Arguments(3, 3)]
    [Arguments(2, 4)]
    public async Task EqualsShouldReturnFalseForAPointThatDiffersByOneCoordinate(int x, int y)
    {
        PointI point = new(2, 3);

        bool result = point.Equals(new PointI(x, y));

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsObjectShouldReturnTrueForTheSamePointBoxed()
    {
        PointI point = new(2, 3);
        object boxed = new PointI(2, 3);

        bool result = point.Equals(boxed);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForNull()
    {
        PointI point = new(2, 3);

        bool result = point.Equals(null);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForAnotherType()
    {
        PointI point = new(2, 3);
        object size = new SizeI(2, 3);

        bool result = point.Equals(size);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task GetHashCodeShouldMatchForEqualPoints()
    {
        int hash = new PointI(2, 3).GetHashCode();

        await hash.Should().BeEqualTo(new PointI(2, 3).GetHashCode());
    }

    [Test]
    public async Task EqualityShouldReturnTrueForIdenticalPoints()
    {
        PointI point = new(2, 3);

        bool result = point == new PointI(2, 3);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualityShouldReturnFalseForSwappedCoordinates()
    {
        bool result = new PointI(2, 3) == new PointI(3, 2);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task InequalityShouldReturnTrueForDifferentPoints()
    {
        bool result = new PointI(2, 3) != new PointI(2, 4);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityShouldReturnFalseForIdenticalPoints()
    {
        PointI point = new(2, 3);

        bool result = point != new PointI(2, 3);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task DeconstructShouldGiveBothCoordinates()
    {
        (int x, int y) = new PointI(3, 4);

        await (x, y).Should().BeEqualTo((3, 4));
    }

    [Test]
    [Culture("fr-CA")]
    public async Task ToStringShouldUseTheCurrentCulture()
    {
        string result = new PointI(3, -4).ToString();

        await result.Should().BeEqualTo("(3; -4)");
    }

    [Test]
    public async Task TryFormatShouldWriteTheSameTextAsToString()
    {
        PointI value = new(3, -4);
        CultureInfo culture = CultureInfo.GetCultureInfo("fr-CA");
        char[] buffer = new char[64];

        value.TryFormat(buffer, out int written, default, culture);

        await new string(buffer, 0, written).Should().BeEqualTo(value.ToString(null, culture));
    }

    [Test]
    public async Task TryFormatShouldReturnFalseWhenTheDestinationIsTooSmall()
    {
        PointI value = new(3, -4);
        char[] buffer = new char[4];

        bool result = value.TryFormat(buffer, out int written, default, CultureInfo.InvariantCulture);

        await result.Should().BeFalse();
        await written.Should().BeZero();
    }

    [Test]
    public async Task TryFormatUtf8ShouldWriteTheSameTextAsToString()
    {
        PointI value = new(3, -4);
        CultureInfo culture = CultureInfo.GetCultureInfo("fr-CA");
        byte[] buffer = new byte[64];

        value.TryFormat(buffer, out int written, default, culture);

        await Encoding.UTF8.GetString(buffer, 0, written).Should().BeEqualTo(value.ToString(null, culture));
    }

    [Test]
    public async Task ToStringShouldWriteBothCoordinates()
    {
        string result = new PointI(3, -4).ToString(null, CultureInfo.InvariantCulture);

        await result.Should().BeEqualTo("(3, -4)");
    }

    [Test]
    public async Task SerializeShouldWriteOnlyTheCoordinates()
    {
        string json = JsonSerializer.Serialize(new PointI(1, 2), PointIJsonContext.Default.PointI);

        await json.Should().BeEqualTo("""{"X":1,"Y":2}""");
    }

    [Test]
    public async Task DeserializeShouldGiveThePointBack()
    {
        PointI point = JsonSerializer.Deserialize("""{"X":1,"Y":2}""", PointIJsonContext.Default.PointI);

        await point.Should().BeEqualTo(new PointI(1, 2));
    }

    [JsonSerializable(typeof(PointI))]
    private sealed partial class PointIJsonContext : JsonSerializerContext;
}
