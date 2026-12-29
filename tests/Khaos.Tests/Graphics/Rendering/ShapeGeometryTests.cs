// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Graphics.Rendering;

internal sealed class ShapeGeometryTests
{
    private const float Tolerance = 1e-4f;

    private static readonly Point[] _corners = [new(0f, 0f), new(30f, 0f), new(0f, 30f)];
    private static readonly Point[] _innerCorners = [new(5f, 5f), new(15f, 5f), new(5f, 15f)];
    private static readonly SDL_FColor _teal = new(Color.Teal);

    private readonly int[] _indices = new int[64];
    private readonly SDL_Vertex[] _vertices = new SDL_Vertex[32];

    [Test]
    public async Task WriteRectangleShouldPutTheCornersClockwiseFromTheTopLeft()
    {
        ShapeGeometry.WriteRectangle(new Rect(10f, 20f, 30f, 40f), _teal, _vertices, _indices);

        await _vertices[0].Position.Should().BeEqualTo(new Point(10f, 20f));
        await _vertices[1].Position.Should().BeEqualTo(new Point(40f, 20f));
        await _vertices[2].Position.Should().BeEqualTo(new Point(40f, 60f));
        await _vertices[3].Position.Should().BeEqualTo(new Point(10f, 60f));
    }

    [Test]
    public async Task WriteRectangleShouldGiveTheColorToEveryCorner()
    {
        ShapeGeometry.WriteRectangle(new Rect(10f, 20f, 30f, 40f), _teal, _vertices, _indices);

        await _vertices.Take(4).All(static vertex => (vertex.Color.R, vertex.Color.G, vertex.Color.B, vertex.Color.A) == (_teal.R, _teal.G, _teal.B, _teal.A)).Should().BeTrue();
    }

    [Test]
    public async Task WriteRectangleShouldMakeTwoTrianglesThatShareADiagonal()
    {
        int[] expected = [0, 1, 2, 0, 2, 3];

        ShapeGeometry.WriteRectangle(new Rect(10f, 20f, 30f, 40f), _teal, _vertices, _indices);

        await _indices[..6].Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task WriteRectangleShouldCountItsIndicesFromTheFirstVertex()
    {
        int[] expected = [8, 9, 10, 8, 10, 11];

        ShapeGeometry.WriteRectangle(new Rect(10f, 20f, 30f, 40f), _teal, _vertices, _indices, 8);

        await _indices[..6].Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task WriteRectangleOutlineShouldPutTheOuterCornersFirst()
    {
        ShapeGeometry.WriteRectangleOutline(new Rect(10f, 20f, 30f, 40f), 2f, _teal, _vertices, _indices);

        await _vertices[0].Position.Should().BeEqualTo(new Point(10f, 20f));
        await _vertices[1].Position.Should().BeEqualTo(new Point(40f, 20f));
        await _vertices[2].Position.Should().BeEqualTo(new Point(40f, 60f));
        await _vertices[3].Position.Should().BeEqualTo(new Point(10f, 60f));
    }

    [Test]
    public async Task WriteRectangleOutlineShouldPutTheInnerCornersOneThicknessInside()
    {
        ShapeGeometry.WriteRectangleOutline(new Rect(10f, 20f, 30f, 40f), 2f, _teal, _vertices, _indices);

        await _vertices[4].Position.Should().BeEqualTo(new Point(12f, 22f));
        await _vertices[5].Position.Should().BeEqualTo(new Point(38f, 22f));
        await _vertices[6].Position.Should().BeEqualTo(new Point(38f, 58f));
        await _vertices[7].Position.Should().BeEqualTo(new Point(12f, 58f));
    }

    [Test]
    public async Task WriteRectangleOutlineShouldStopAtTheMiddleWhenTheThicknessIsTooLarge()
    {
        ShapeGeometry.WriteRectangleOutline(new Rect(10f, 20f, 30f, 40f), 100f, _teal, _vertices, _indices);

        await _vertices[4].Position.Should().BeEqualTo(new Point(25f, 35f));
        await _vertices[5].Position.Should().BeEqualTo(new Point(25f, 35f));
        await _vertices[6].Position.Should().BeEqualTo(new Point(25f, 45f));
        await _vertices[7].Position.Should().BeEqualTo(new Point(25f, 45f));
    }

    [Test]
    public async Task WriteRectangleOutlineShouldMakeOneQuadPerSide()
    {
        int[] expected = [0, 1, 5, 0, 5, 4, 1, 2, 6, 1, 6, 5, 2, 3, 7, 2, 7, 6, 3, 0, 4, 3, 4, 7];

        ShapeGeometry.WriteRectangleOutline(new Rect(10f, 20f, 30f, 40f), 2f, _teal, _vertices, _indices);

        await _indices[..24].Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task WriteRectangleOutlineShouldCountItsIndicesFromTheFirstVertex()
    {
        ShapeGeometry.WriteRectangleOutline(new Rect(10f, 20f, 30f, 40f), 2f, _teal, _vertices, _indices, 4);

        await (_indices.Take(24).Min(), _indices.Take(24).Max()).Should().BeEqualTo((4, 11));
    }

    [Test]
    public async Task WriteDiscShouldPutTheCenterFirst()
    {
        ShapeGeometry.WriteDisc(new Point(50f, 60f), 10f, 8, _teal, _vertices, _indices);

        await _vertices[0].Position.Should().BeEqualTo(new Point(50f, 60f));
    }

    [Test]
    public async Task WriteDiscShouldStartTheRimOnTheRight()
    {
        ShapeGeometry.WriteDisc(new Point(50f, 60f), 10f, 8, _teal, _vertices, _indices);

        await _vertices[1].Position.Should().BeEqualTo(new Point(60f, 60f));
    }

    [Test]
    public async Task WriteDiscShouldTurnClockwiseOnTheScreen()
    {
        ShapeGeometry.WriteDisc(new Point(50f, 60f), 10f, 8, _teal, _vertices, _indices);

        await _vertices[3].Position.IsApproximately(new Point(50f, 70f), Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task WriteDiscShouldPutEveryRimPointOneRadiusFromTheCenter()
    {
        Point center = new(50f, 60f);

        ShapeGeometry.WriteDisc(center, 10f, 8, _teal, _vertices, _indices);

        await _vertices[1..9].All(vertex => MathF.Abs(Point.Distance(center, vertex.Position) - 10f) < Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task WriteDiscShouldMakeOneTrianglePerSegmentAroundTheCenter()
    {
        int[] expected = [0, 1, 2, 0, 2, 3, 0, 3, 4, 0, 4, 1];

        ShapeGeometry.WriteDisc(new Point(50f, 60f), 10f, 4, _teal, _vertices, _indices);

        await _indices[..12].Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task WriteDiscShouldCountItsIndicesFromTheFirstVertex()
    {
        int[] expected = [5, 6, 7, 5, 7, 8, 5, 8, 9, 5, 9, 6];

        ShapeGeometry.WriteDisc(new Point(50f, 60f), 10f, 4, _teal, _vertices, _indices, 5);

        await _indices[..12].Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task WriteDiscShouldGiveTheColorToEveryVertex()
    {
        ShapeGeometry.WriteDisc(new Point(50f, 60f), 10f, 8, _teal, _vertices, _indices);

        await _vertices.Take(9).All(static vertex => (vertex.Color.R, vertex.Color.G, vertex.Color.B, vertex.Color.A) == (_teal.R, _teal.G, _teal.B, _teal.A)).Should().BeTrue();
    }

    [Test]
    public async Task WriteRingShouldPairEachOuterPointWithAnInnerOne()
    {
        ShapeGeometry.WriteRing(new Point(50f, 60f), 10f, 3f, 8, _teal, _vertices, _indices);

        await _vertices[0].Position.Should().BeEqualTo(new Point(60f, 60f));
        await _vertices[1].Position.Should().BeEqualTo(new Point(57f, 60f));
    }

    [Test]
    public async Task WriteRingShouldPutTheInnerPointsOneThicknessInside()
    {
        Point center = new(50f, 60f);

        ShapeGeometry.WriteRing(center, 10f, 3f, 8, _teal, _vertices, _indices);

        await _vertices[..16].Where(static (_, index) => index % 2 == 1).All(vertex => MathF.Abs(Point.Distance(center, vertex.Position) - 7f) < Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task WriteRingShouldStopAtTheCenterWhenTheThicknessIsTooLarge()
    {
        Point center = new(50f, 60f);

        ShapeGeometry.WriteRing(center, 10f, 100f, 8, _teal, _vertices, _indices);

        await _vertices[..16].Where(static (_, index) => index % 2 == 1).All(vertex => vertex.Position == center).Should().BeTrue();
    }

    [Test]
    public async Task WriteRingShouldMakeOneQuadPerSegment()
    {
        int[] expected = [0, 2, 3, 0, 3, 1, 2, 4, 5, 2, 5, 3, 4, 6, 7, 4, 7, 5, 6, 0, 1, 6, 1, 7];

        ShapeGeometry.WriteRing(new Point(50f, 60f), 10f, 3f, 4, _teal, _vertices, _indices);

        await _indices[..24].Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task WriteRingShouldCountItsIndicesFromTheFirstVertex()
    {
        ShapeGeometry.WriteRing(new Point(50f, 60f), 10f, 3f, 4, _teal, _vertices, _indices, 5);

        await (_indices.Take(24).Min(), _indices.Take(24).Max()).Should().BeEqualTo((5, 12));
    }

    [Test]
    public async Task WritePolygonShouldKeepTheOrderOfThePoints()
    {
        ShapeGeometry.WritePolygon(_corners, [0, 1, 2], _teal, _vertices, _indices);

        await _vertices[0].Position.Should().BeEqualTo(_corners[0]);
        await _vertices[1].Position.Should().BeEqualTo(_corners[1]);
        await _vertices[2].Position.Should().BeEqualTo(_corners[2]);
    }

    [Test]
    public async Task WritePolygonShouldGiveTheColorToEveryPoint()
    {
        ShapeGeometry.WritePolygon(_corners, [0, 1, 2], _teal, _vertices, _indices);

        await _vertices.Take(3).All(static vertex => (vertex.Color.R, vertex.Color.G, vertex.Color.B, vertex.Color.A) == (_teal.R, _teal.G, _teal.B, _teal.A)).Should().BeTrue();
    }

    [Test]
    public async Task WritePolygonShouldCountItsIndicesFromTheFirstVertex()
    {
        int[] expected = [10, 8, 9];

        ShapeGeometry.WritePolygon(_corners, [2, 0, 1], _teal, _vertices, _indices, 8);

        await _indices[..3].Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task WritePolygonOutlineShouldPairEachOuterCornerWithItsInnerOne()
    {
        Point[] expected = [_corners[0], _innerCorners[0], _corners[1], _innerCorners[1], _corners[2], _innerCorners[2]];

        ShapeGeometry.WritePolygonOutline(_corners, _innerCorners, _teal, _vertices, _indices);

        Point[] positions = [.. _vertices.Take(6).Select(static vertex => vertex.Position)];

        await positions.Should().BeEquivalentTo(expected, EqualityComparer<Point>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task WritePolygonOutlineShouldMakeOneQuadPerSide()
    {
        int[] expected = [0, 2, 3, 0, 3, 1, 2, 4, 5, 2, 5, 3, 4, 0, 1, 4, 1, 5];

        ShapeGeometry.WritePolygonOutline(_corners, _innerCorners, _teal, _vertices, _indices);

        await _indices[..ShapeGeometry.PolygonOutlineIndices(3)].Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task WritePolygonOutlineShouldCountItsIndicesFromTheFirstVertex()
    {
        ShapeGeometry.WritePolygonOutline(_corners, _innerCorners, _teal, _vertices, _indices, 5);

        await (_indices.Take(18).Min(), _indices.Take(18).Max()).Should().BeEqualTo((5, 10));
    }

    [Test]
    public async Task WriteLineShouldPutHalfTheThicknessOnEachSideOfTheSegment()
    {
        ShapeGeometry.WriteLine(new Point(10f, 50f), new Point(40f, 50f), 4f, _teal, _vertices, _indices);

        await _vertices[0].Position.Should().BeEqualTo(new Point(10f, 48f));
        await _vertices[1].Position.Should().BeEqualTo(new Point(40f, 48f));
        await _vertices[2].Position.Should().BeEqualTo(new Point(40f, 52f));
        await _vertices[3].Position.Should().BeEqualTo(new Point(10f, 52f));
    }

    [Test]
    public async Task WriteLineShouldFollowASegmentThatGoesDown()
    {
        ShapeGeometry.WriteLine(new Point(60f, 10f), new Point(60f, 40f), 4f, _teal, _vertices, _indices);

        await _vertices[0].Position.Should().BeEqualTo(new Point(62f, 10f));
        await _vertices[1].Position.Should().BeEqualTo(new Point(62f, 40f));
        await _vertices[2].Position.Should().BeEqualTo(new Point(58f, 40f));
        await _vertices[3].Position.Should().BeEqualTo(new Point(58f, 10f));
    }

    [Test]
    public async Task WriteLineShouldMakeTwoTriangles()
    {
        int[] expected = [0, 1, 2, 0, 2, 3];

        ShapeGeometry.WriteLine(new Point(10f, 50f), new Point(40f, 50f), 4f, _teal, _vertices, _indices);

        await _indices[..6].Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task TextureCoordinatesShouldGoFromZeroToOneForTheWholeImage()
    {
        Rect coordinates = ShapeGeometry.TextureCoordinates(new RectI(0, 0, 64, 32), new SizeI(64, 32));

        await coordinates.Should().BeEqualTo(new Rect(0f, 0f, 1f, 1f));
    }

    [Test]
    public async Task TextureCoordinatesShouldBeTheShareOfTheImageTheRegionCovers()
    {
        Rect coordinates = ShapeGeometry.TextureCoordinates(new RectI(16, 8, 32, 16), new SizeI(64, 32));

        await coordinates.Should().BeEqualTo(new Rect(0.25f, 0.25f, 0.5f, 0.5f));
    }

    [Test]
    public async Task StretchImageShouldGiveEachVertexItsPlaceInTheImage()
    {
        ShapeGeometry.WritePolygon([new Point(10f, 20f), new Point(40f, 60f), new Point(25f, 40f)], [0, 1, 2], _teal, _vertices, _indices);

        ShapeGeometry.StretchImage(_vertices.AsSpan(0, 3), new Rect(10f, 20f, 30f, 40f), new Rect(0.25f, 0.5f, 0.5f, 0.5f));

        await _vertices[0].TextureCoordinates.Should().BeEqualTo(new Point(0.25f, 0.5f));
        await _vertices[1].TextureCoordinates.Should().BeEqualTo(new Point(0.75f, 1f));
        await _vertices[2].TextureCoordinates.Should().BeEqualTo(new Point(0.5f, 0.75f));
    }

    [Test]
    public async Task StretchImageShouldKeepThePositionAndTheColor()
    {
        ShapeGeometry.WritePolygon(_corners, [0, 1, 2], _teal, _vertices, _indices);

        ShapeGeometry.StretchImage(_vertices.AsSpan(0, 3), new Rect(0f, 0f, 30f, 30f), new Rect(0f, 0f, 1f, 1f));

        SDL_FColor color = _vertices[1].Color;

        await _vertices[1].Position.Should().BeEqualTo(_corners[1]);
        await (color.R, color.G, color.B, color.A).Should().BeEqualTo((_teal.R, _teal.G, _teal.B, _teal.A));
    }

    [Test]
    public async Task WriteImageShouldPutTheCornersClockwiseFromTheTopLeft()
    {
        ShapeGeometry.WriteImage(new Rect(10f, 20f, 30f, 40f), new Rect(0f, 0f, 1f, 1f), _teal, _vertices, _indices);

        await _vertices[0].Position.Should().BeEqualTo(new Point(10f, 20f));
        await _vertices[1].Position.Should().BeEqualTo(new Point(40f, 20f));
        await _vertices[2].Position.Should().BeEqualTo(new Point(40f, 60f));
        await _vertices[3].Position.Should().BeEqualTo(new Point(10f, 60f));
    }

    [Test]
    public async Task WriteImageShouldGiveEachCornerItsPlaceInTheImage()
    {
        ShapeGeometry.WriteImage(new Rect(10f, 20f, 30f, 40f), new Rect(0.25f, 0.5f, 0.5f, 0.5f), _teal, _vertices, _indices);

        await _vertices[0].TextureCoordinates.Should().BeEqualTo(new Point(0.25f, 0.5f));
        await _vertices[1].TextureCoordinates.Should().BeEqualTo(new Point(0.75f, 0.5f));
        await _vertices[2].TextureCoordinates.Should().BeEqualTo(new Point(0.75f, 1f));
        await _vertices[3].TextureCoordinates.Should().BeEqualTo(new Point(0.25f, 1f));
    }

    [Test]
    public async Task WriteImageShouldGiveTheColorToEveryCorner()
    {
        ShapeGeometry.WriteImage(new Rect(10f, 20f, 30f, 40f), new Rect(0f, 0f, 1f, 1f), _teal, _vertices, _indices);

        await _vertices.Take(4).All(static vertex => (vertex.Color.R, vertex.Color.G, vertex.Color.B, vertex.Color.A) == (_teal.R, _teal.G, _teal.B, _teal.A)).Should().BeTrue();
    }

    [Test]
    public async Task WriteImageShouldMakeTwoTrianglesThatShareADiagonal()
    {
        int[] expected = [0, 1, 2, 0, 2, 3];

        ShapeGeometry.WriteImage(new Rect(10f, 20f, 30f, 40f), new Rect(0f, 0f, 1f, 1f), _teal, _vertices, _indices);

        await _indices[..6].Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task WriteImageShouldCountItsIndicesFromTheFirstVertex()
    {
        int[] expected = [8, 9, 10, 8, 10, 11];

        ShapeGeometry.WriteImage(new Rect(10f, 20f, 30f, 40f), new Rect(0f, 0f, 1f, 1f), _teal, _vertices, _indices, 8);

        await _indices[..6].Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task CanBeSeenShouldAcceptARectangleWithAnArea()
    {
        Rect rectangle = new(10f, 20f, 30f, 40f);

        bool seen = ShapeGeometry.CanBeSeen(rectangle);

        await seen.Should().BeTrue();
    }

    [Test]
    public async Task CanBeSeenShouldRefuseARectangleWithAWidthOfZero()
    {
        Rect rectangle = new(10f, 20f, 0f, 40f);

        bool seen = ShapeGeometry.CanBeSeen(rectangle);

        await seen.Should().BeFalse();
    }

    [Test]
    public async Task CanBeSeenShouldRefuseARectangleWithAHeightOfZero()
    {
        Rect rectangle = new(10f, 20f, 30f, 0f);

        bool seen = ShapeGeometry.CanBeSeen(rectangle);

        await seen.Should().BeFalse();
    }

    [Test]
    public async Task CanBeSeenShouldRefuseARectangleWithAWidthThatIsNotANumber()
    {
        Rect rectangle = new(10f, 20f, float.NaN, 40f);

        bool seen = ShapeGeometry.CanBeSeen(rectangle);

        await seen.Should().BeFalse();
    }
}
