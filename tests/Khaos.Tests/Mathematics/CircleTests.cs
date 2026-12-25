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
