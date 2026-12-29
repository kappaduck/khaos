// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TUnit.Core.Executors;

namespace KappaDuck.Khaos.Tests.Mathematics;

internal sealed partial class CircleTests
{
    private readonly Circle _circle = new(new Point(10f, 20f), 30f);

    [Test]
    public async Task ConstructorShouldTakeTheCenterAndTheRadius()
    {
        Circle circle = new(new Point(10f, 20f), 30f);

        await circle.Center.Should().BeEqualTo(new Point(10f, 20f));
        await circle.Radius.Should().BeEqualTo(30f);
    }

    [Test]
    public async Task BoundsShouldEncloseTheCircle()
    {
        Rect bounds = _circle.Bounds;

        await bounds.Should().BeEqualTo(new Rect(-20f, -10f, 60f, 60f));
    }

    [Test]
    [Arguments(10f, 20f)]
    [Arguments(39f, 20f)]
    [Arguments(31f, 41f)]
    public async Task ContainsShouldReturnTrueForAPointInside(float x, float y)
    {
        bool result = _circle.Contains(new Point(x, y));

        await result.Should().BeTrue();
    }

    [Test]
    [Arguments(40f, 20f)]
    [Arguments(41f, 20f)]
    [Arguments(39f, 49f)]
    [Arguments(float.NaN, 20f)]
    public async Task ContainsShouldReturnFalseForAPointOnTheEdgeOrOutside(float x, float y)
    {
        bool result = _circle.Contains(new Point(x, y));

        await result.Should().BeFalse();
    }

    [Test]
    [Arguments(0f)]
    [Arguments(-30f)]
    [Arguments(float.NaN)]
    public async Task ContainsShouldReturnFalseWithoutARadius(float radius)
    {
        Circle circle = new(new Point(10f, 20f), radius);

        bool contains = circle.Contains(new Point(10f, 20f));

        await contains.Should().BeFalse();
    }

    [Test]
    [Arguments(10f, 20f)]
    [Arguments(49f, 20f)]
    public async Task IntersectsShouldReturnTrueForCirclesThatOverlap(float x, float y)
    {
        Circle other = new(new Point(x, y), 10f);

        bool intersects = _circle.Intersects(other);

        await intersects.Should().BeTrue();
    }

    [Test]
    [Arguments(50f, 20f)]
    [Arguments(60f, 20f)]
    [Arguments(39f, 49f)]
    public async Task IntersectsShouldReturnFalseForCirclesThatOnlyTouchOrAreApart(float x, float y)
    {
        Circle other = new(new Point(x, y), 10f);

        bool intersects = _circle.Intersects(other);

        await intersects.Should().BeFalse();
    }

    [Test]
    [Arguments(0f)]
    [Arguments(-5f)]
    [Arguments(float.NaN)]
    public async Task IntersectsShouldReturnFalseForACircleWithoutARadius(float radius)
    {
        Circle other = new(new Point(10f, 20f), radius);

        bool intersects = _circle.Intersects(other);

        await intersects.Should().BeFalse();
    }

    [Test]
    [Arguments(49f, 10f)]
    [Arguments(50f, 10f)]
    [Arguments(10f, 0f)]
    [Arguments(10f, -5f)]
    [Arguments(10f, float.NaN)]
    public async Task IntersectsShouldGiveTheSameAnswerFromTheOtherCircle(float x, float radius)
    {
        Circle other = new(new Point(x, 20f), radius);
        bool expected = _circle.Intersects(other);

        bool intersects = other.Intersects(_circle);

        await intersects.Should().BeEqualTo(expected);
    }

    [Test]
    [Arguments(5f, 15f, 10f, 10f)]
    [Arguments(-100f, -100f, 200f, 200f)]
    [Arguments(39f, 0f, 20f, 40f)]
    [Arguments(30f, 40f, 20f, 20f)]
    public async Task IntersectsShouldReturnTrueForARectThatOverlaps(float x, float y, float width, float height)
    {
        Rect rectangle = new(x, y, width, height);

        bool intersects = _circle.Intersects(rectangle);

        await intersects.Should().BeTrue();
    }

    [Test]
    [Arguments(40f, 0f, 20f, 40f)]
    [Arguments(60f, 0f, 20f, 40f)]
    [Arguments(35f, 45f, 20f, 20f)]
    [Arguments(5f, 15f, 0f, 10f)]
    [Arguments(5f, 15f, 10f, -10f)]
    [Arguments(5f, 15f, float.NaN, 10f)]
    public async Task IntersectsShouldReturnFalseForARectThatOnlyTouchesIsApartOrHasNoSize(float x, float y, float width, float height)
    {
        Rect rectangle = new(x, y, width, height);

        bool intersects = _circle.Intersects(rectangle);

        await intersects.Should().BeFalse();
    }

    [Test]
    [Arguments(39f, 0f, 20f, 40f)]
    [Arguments(30f, 40f, 20f, 20f)]
    [Arguments(40f, 0f, 20f, 40f)]
    [Arguments(35f, 45f, 20f, 20f)]
    [Arguments(5f, 15f, 0f, 10f)]
    [Arguments(5f, 15f, 10f, -10f)]
    [Arguments(5f, 15f, float.NaN, 10f)]
    public async Task IntersectsShouldGiveTheSameAnswerFromTheRect(float x, float y, float width, float height)
    {
        Rect rectangle = new(x, y, width, height);
        bool expected = _circle.Intersects(rectangle);

        bool intersects = rectangle.Intersects(_circle);

        await intersects.Should().BeEqualTo(expected);
    }

    [Test]
    public async Task EqualsShouldReturnTrueForACircleWithTheSameComponents()
    {
        bool result = _circle.Equals(new Circle(new Point(10f, 20f), 30f));

        await result.Should().BeTrue();
    }

    [Test]
    [Arguments(11f, 20f, 30f)]
    [Arguments(10f, 21f, 30f)]
    [Arguments(10f, 20f, 31f)]
    public async Task EqualsShouldReturnFalseForACircleThatDiffersByOneComponent(float x, float y, float radius)
    {
        bool result = _circle.Equals(new Circle(new Point(x, y), radius));

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsShouldTreatNaNAsEqualToNaN()
    {
        Circle circle = new(Point.Zero, float.NaN);

        bool result = circle.Equals(new Circle(Point.Zero, float.NaN));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnTrueForTheSameCircleBoxed()
    {
        object boxed = new Circle(new Point(10f, 20f), 30f);

        bool result = _circle.Equals(boxed);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForAnotherType()
    {
        object center = new Point(10f, 20f);

        bool result = _circle.Equals(center);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task GetHashCodeShouldMatchForEqualCircles()
    {
        int hash = _circle.GetHashCode();

        await hash.Should().BeEqualTo(new Circle(new Point(10f, 20f), 30f).GetHashCode());
    }

    [Test]
    public async Task EqualityShouldReturnTrueForIdenticalCircles()
    {
        bool result = _circle == new Circle(new Point(10f, 20f), 30f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityShouldReturnTrueForDifferentCircles()
    {
        bool result = _circle != new Circle(new Point(10f, 20f), 31f);

        await result.Should().BeTrue();
    }

    [Test]
    [Culture("fr-CA")]
    public async Task ToStringShouldUseTheCurrentCulture()
    {
        string result = new Circle(new Point(1.5f, 2.5f), 3f).ToString();

        await result.Should().BeEqualTo("(1,5; 2,5; 3)");
    }

    [Test]
    public async Task TryFormatShouldWriteTheSameTextAsToString()
    {
        CultureInfo culture = CultureInfo.GetCultureInfo("fr-CA");
        char[] buffer = new char[64];

        _circle.TryFormat(buffer, out int written, default, culture);

        await new string(buffer, 0, written).Should().BeEqualTo(_circle.ToString(null, culture));
    }

    [Test]
    public async Task TryFormatShouldReturnFalseWhenTheDestinationIsTooSmall()
    {
        char[] buffer = new char[4];

        bool result = _circle.TryFormat(buffer, out int written, default, CultureInfo.InvariantCulture);

        await result.Should().BeFalse();
        await written.Should().BeZero();
    }

    [Test]
    public async Task TryFormatUtf8ShouldWriteTheSameTextAsToString()
    {
        CultureInfo culture = CultureInfo.GetCultureInfo("fr-CA");
        byte[] buffer = new byte[64];

        _circle.TryFormat(buffer, out int written, default, culture);

        await Encoding.UTF8.GetString(buffer, 0, written).Should().BeEqualTo(_circle.ToString(null, culture));
    }

    [Test]
    public async Task SerializeShouldWriteTheCenterAndTheRadius()
    {
        string json = JsonSerializer.Serialize(new Circle(new Point(1.5f, 2f), 3f), CircleJsonContext.Default.Circle);

        await json.Should().BeEqualTo("""{"Center":{"X":1.5,"Y":2},"Radius":3}""");
    }

    [Test]
    public async Task DeserializeShouldGiveTheCircleBack()
    {
        Circle circle = JsonSerializer.Deserialize("""{"Center":{"X":1.5,"Y":2},"Radius":3}""", CircleJsonContext.Default.Circle);

        await circle.Should().BeEqualTo(new Circle(new Point(1.5f, 2f), 3f));
    }

    [JsonSerializable(typeof(Circle))]
    private sealed partial class CircleJsonContext : JsonSerializerContext;
}
