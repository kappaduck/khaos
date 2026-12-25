// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;

namespace KappaDuck.Khaos.Tests.Graphics.Rendering;

internal sealed class CircleSegmentsTests
{
    private static readonly float[] _radii = [0.5f, 3f, 12f, 40f, 75f, 150f, 300f];

    [Test]
    public async Task ForShouldUseTheMinimumForATinyCircle()
    {
        int segments = CircleSegments.For(1f);

        await segments.Should().BeEqualTo(8);
    }

    [Test]
    public async Task ForShouldUseMoreSegmentsForALargerCircle()
    {
        int small = CircleSegments.For(10f);
        int large = CircleSegments.For(100f);

        await (large > small).Should().BeTrue();
    }

    [Test]
    public async Task ForShouldKeepThePolygonWithinAQuarterOfAPixelOfTheCircle()
    {
        bool close = _radii.All(static radius => radius * (1f - MathF.Cos(MathF.PI / CircleSegments.For(radius))) <= 0.25f);

        await close.Should().BeTrue();
    }

    [Test]
    public async Task ForShouldGiveAMultipleOfFourSoTheCircleTouchesItsBoundingBox()
    {
        bool multiples = _radii.All(static radius => CircleSegments.For(radius) % 4 == 0);

        await multiples.Should().BeTrue();
    }

    [Test]
    public async Task ForShouldStopAtTheMaximumForAHugeCircle()
    {
        int segments = CircleSegments.For(100_000f);

        await segments.Should().BeEqualTo(128);
    }

    [Test]
    public async Task ForShouldUseTheMinimumForANegativeRadius()
    {
        int segments = CircleSegments.For(-40f);

        await segments.Should().BeEqualTo(8);
    }

    [Test]
    public async Task ForShouldUseTheMinimumForARadiusThatIsNotANumber()
    {
        int segments = CircleSegments.For(float.NaN);

        await segments.Should().BeEqualTo(8);
    }

    [Test]
    public async Task ForShouldUseTheMaximumForAnInfiniteRadius()
    {
        int segments = CircleSegments.For(float.PositiveInfinity);

        await segments.Should().BeEqualTo(128);
    }
}
