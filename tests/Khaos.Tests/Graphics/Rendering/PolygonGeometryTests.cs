// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Graphics.Rendering;

internal sealed class PolygonGeometryTests
{
    private const float Tolerance = 1e-3f;

    private static readonly Point[] _arrow = [new(0f, -24f), new(16f, 20f), new(0f, 12f), new(-16f, 20f)];
    private static readonly Point[] _hourglass = [new(0f, 0f), new(20f, 0f), new(12f, 20f), new(20f, 40f), new(0f, 40f), new(8f, 20f)];
    private static readonly Point[] _square = [new(0f, 0f), new(10f, 0f), new(10f, 10f), new(0f, 10f)];

    [Test]
    public async Task BoundsOfShouldEncloseEveryPoint()
    {
        Rect bounds = PolygonGeometry.BoundsOf(_arrow);

        await bounds.Should().BeEqualTo(new Rect(-16f, -24f, 32f, 44f));
    }

    [Test]
    public async Task InsideOfShouldTellTheTwoWaysAroundApart()
    {
        int clockwise = PolygonGeometry.InsideOf(_square);
        int counterClockwise = PolygonGeometry.InsideOf([.. _square.Reverse()]);

        await clockwise.Should().BeEqualTo(1);
        await counterClockwise.Should().BeEqualTo(-1);
    }

    [Test]
    public async Task InsideOfShouldBeZeroForPointsOnOneLine()
    {
        int inside = PolygonGeometry.InsideOf([new Point(0f, 0f), new Point(5f, 5f), new Point(10f, 10f)]);

        await inside.Should().BeZero();
    }

    [Test]
    [Arguments(float.NaN)]
    [Arguments(float.PositiveInfinity)]
    public async Task InsideOfShouldBeZeroForAPointThatIsNowhere(float x)
    {
        int inside = PolygonGeometry.InsideOf([new Point(0f, 0f), new Point(x, 0f), new Point(10f, 10f)]);

        await inside.Should().BeZero();
    }

    [Test]
    public async Task InsetShouldMoveEachSideTowardTheInside()
    {
        Point[] inner = new Point[4];

        PolygonGeometry.Inset(_square, 1, 2f, inner, new Vector2[4], new int[4]);

        await inner.Should().BeEquivalentTo([new Point(2f, 2f), new Point(8f, 2f), new Point(8f, 8f), new Point(2f, 8f)], EqualityComparer<Point>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task InsetShouldMoveTheSameWayWhenThePointsTurnTheOtherWay()
    {
        Point[] square = [.. _square.Reverse()];
        Point[] inner = new Point[4];

        PolygonGeometry.Inset(square, -1, 2f, inner, new Vector2[4], new int[4]);

        await inner.Should().BeEquivalentTo([new Point(2f, 8f), new Point(8f, 8f), new Point(8f, 2f), new Point(2f, 2f)], EqualityComparer<Point>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task InsetShouldStopAtTheCenter()
    {
        Point[] inner = new Point[4];

        PolygonGeometry.Inset(_square, 1, 100f, inner, new Vector2[4], new int[4]);

        await inner.All(static point => Point.Distance(point, new Point(5f, 5f)) < 0.01f).Should().BeTrue();
    }

    [Test]
    public async Task InsetShouldStopWhereTheTwoHollowsMeet()
    {
        Point[] inner = new Point[6];

        PolygonGeometry.Inset(_hourglass, 1, 100f, inner, new Vector2[6], new int[6]);

        await Point.Distance(inner[2], inner[5]).Should().BeLessThan(0.01f);
    }

    [Test]
    public async Task InsetShouldStopWhereAHollowMeetsTheSideAcross()
    {
        Point[] notched = [new(0f, 0f), new(20f, 0f), new(40f, 0f), new(40f, 20f), new(22f, 20f), new(20f, 6f), new(18f, 20f), new(0f, 20f)];
        Point[] inner = new Point[8];

        PolygonGeometry.Inset(notched, 1, 100f, inner, new Vector2[8], new int[8]);

        await MathF.Abs(inner[5].Y - inner[0].Y).Should().BeLessThan(0.01f);
    }

    [Test]
    public async Task InsetShouldIgnoreAPointThatIsThereTwice()
    {
        Point[] closed = [.. _square, _square[0]];
        Point[] inner = new Point[5];

        PolygonGeometry.Inset(closed, 1, 2f, inner, new Vector2[5], new int[5]);

        await inner[0].Should().BeEqualTo(new Point(2f, 2f));
        await inner[4].Should().BeEqualTo(new Point(2f, 2f));
    }

    [Test]
    public async Task InsetShouldLeaveThePointsWithoutAThickness()
    {
        Point[] inner = new Point[4];

        PolygonGeometry.Inset(_arrow, 1, 0f, inner, new Vector2[4], new int[4]);

        await inner.Should().BeEquivalentTo(_arrow, EqualityComparer<Point>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task InsetShouldLeaveThePointsOfAShapeThatFoldsBackOnItself()
    {
        Point[] folded = [new(0f, 0f), new(10f, 0f), new(20f, 0f), new(10f, 0f), new(10f, 10f)];
        Point[] inner = new Point[5];

        PolygonGeometry.Inset(folded, 1, 2f, inner, new Vector2[5], new int[5]);

        await inner.All(static point => float.IsFinite(point.X) && float.IsFinite(point.Y)).Should().BeTrue();
    }

    [Test]
    [MethodDataSource(nameof(Polygons))]
    public async Task TriangulateShouldCoverThePolygonOnce(Point[] points)
    {
        int inside = PolygonGeometry.InsideOf(points);
        int[] indices = new int[PolygonGeometry.FillIndices(points.Length)];

        PolygonGeometry.Triangulate(points, inside, indices, new int[points.Length], new int[points.Length]);

        await MathF.Abs(AreaOf(points, indices, inside, out float smallest) - MathF.Abs(AreaOf(points))).Should().BeLessThan(Tolerance);
        await smallest.Should().BeGreaterThanOrEqualTo(0f);
    }

    [Test]
    [MethodDataSource(nameof(Polygons))]
    public async Task TriangulateShouldCoverWhatTheThickestOutlineLeaves(Point[] points)
    {
        int inside = PolygonGeometry.InsideOf(points);
        int[] indices = new int[PolygonGeometry.FillIndices(points.Length)];
        Point[] inner = new Point[points.Length];

        PolygonGeometry.Inset(points, inside, 1000f, inner, new Vector2[points.Length], new int[points.Length]);
        PolygonGeometry.Triangulate(inner, inside, indices, new int[points.Length], new int[points.Length]);

        await MathF.Abs(AreaOf(inner, indices, inside, out float smallest) - MathF.Abs(AreaOf(inner))).Should().BeLessThan(0.01f);
        await smallest.Should().BeGreaterThanOrEqualTo(-Tolerance);
    }

    [Test]
    public async Task TriangulateShouldEndWhenTwoSidesCross()
    {
        Point[] crossed = [new(0f, 0f), new(10f, 10f), new(10f, 0f), new(0f, 12f)];
        int[] indices = new int[PolygonGeometry.FillIndices(4)];

        PolygonGeometry.Triangulate(crossed, PolygonGeometry.InsideOf(crossed), indices, new int[4], new int[4]);

        await indices.All(static index => index is >= 0 and < 4).Should().BeTrue();
    }

    public static IEnumerable<Func<Point[]>> Polygons()
    {
        yield return static () => _square;
        yield return static () => [.. _square.Reverse()];
        yield return static () => _arrow;
        yield return static () => [.. _arrow.Reverse()];
        yield return static () => _hourglass;
        yield return static () => [.. _square, _square[0]];
        yield return static () => Star(5);
        yield return static () => Star(60);
        yield return static () => [new(0f, 0f), new(5f, 0f), new(10f, 0f), new(10f, 10f), new(0f, 10f)];
        yield return static () => [new(0f, 0f), new(30f, 0f), new(30f, 30f), new(0f, 30f), new(0f, 10f), new(20f, 10f), new(20f, 20f), new(10f, 20f), new(10f, 15f), new(5f, 15f), new(5f, 25f), new(25f, 25f), new(25f, 5f), new(0f, 5f)];
    }

    private static Point[] Star(int tips)
        => [.. Enumerable.Range(0, tips * 2).Select(i => (Point)(new Vector2(MathF.Cos(i * MathF.PI / tips), MathF.Sin(i * MathF.PI / tips)) * (i % 2 == 0 ? 20f : 8f)))];

    private static float AreaOf(Point[] points)
        => Enumerable.Range(0, points.Length).Sum(i => Vector2.Cross((Vector2)points[i], (Vector2)points[(i + 1) % points.Length])) / 2f;

    private static float AreaOf(Point[] points, int[] indices, int inside, out float smallest)
    {
        float[] areas = [.. indices.Chunk(3).Select(triangle => AreaOf([points[triangle[0]], points[triangle[1]], points[triangle[2]]]) * inside)];
        smallest = areas.Min();

        return areas.Sum();
    }
}
