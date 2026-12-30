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

internal sealed partial class RectTests
{
    [Test]
    public async Task ConstructorShouldTakeThePositionAndTheSize()
    {
        Rect rect = new(new Point(10f, 20f), new Size(30f, 40f));

        await rect.X.Should().BeEqualTo(10f);
        await rect.Y.Should().BeEqualTo(20f);
        await rect.Width.Should().BeEqualTo(30f);
        await rect.Height.Should().BeEqualTo(40f);
    }

    [Test]
    public async Task RightShouldBeTheLeftEdgePlusTheWidth()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        await rect.Right.Should().BeEqualTo(40f);
    }

    [Test]
    public async Task BottomShouldBeTheTopEdgePlusTheHeight()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        await rect.Bottom.Should().BeEqualTo(60f);
    }

    [Test]
    public async Task CenterShouldBeHalfwayBetweenTheEdges()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        await rect.Center.Should().BeEqualTo(new Point(25f, 40f));
    }

    [Test]
    public async Task PositionShouldBeTheTopLeftCorner()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        await rect.Position.Should().BeEqualTo(new Point(10f, 20f));
    }

    [Test]
    public async Task TopLeftShouldBeThePosition()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        await rect.TopLeft.Should().BeEqualTo(new Point(10f, 20f));
    }

    [Test]
    public async Task TopRightShouldBeOnTheRightEdge()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        await rect.TopRight.Should().BeEqualTo(new Point(40f, 20f));
    }

    [Test]
    public async Task BottomLeftShouldBeOnTheBottomEdge()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        await rect.BottomLeft.Should().BeEqualTo(new Point(10f, 60f));
    }

    [Test]
    public async Task BottomRightShouldBeOnBothFarEdges()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        await rect.BottomRight.Should().BeEqualTo(new Point(40f, 60f));
    }

    [Test]
    public async Task AreaShouldMultiplyTheDimensions()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        await rect.Area.Should().BeEqualTo(1200f);
    }

    [Test]
    [Arguments(0f, 0f, false)]
    [Arguments(0f, 5f, false)]
    [Arguments(-1f, 5f, true)]
    [Arguments(5f, -1f, true)]
    [Arguments(float.NaN, 5f, true)]
    [Arguments(5f, float.NaN, true)]
    public async Task IsEmptyShouldReturnTrueOnlyForANegativeOrNaNDimension(float width, float height, bool expected)
    {
        Rect rect = new(3f, 3f, width, height);

        await rect.IsEmpty.Should().BeEqualTo(expected);
    }

    [Test]
    [Arguments(0f, 0f)]
    [Arguments(0f, 5f)]
    [Arguments(-1f, 5f)]
    [Arguments(5f, -1f)]
    public async Task SizeIsEmptyShouldAgreeWithRectIsEmpty(float width, float height)
    {
        Rect rect = new(3f, 3f, width, height);

        await rect.Size.IsEmpty.Should().BeEqualTo(rect.IsEmpty);
    }

    [Test]
    [Arguments(0f, 0f)]
    [Arguments(9.999f, 0f)]
    [Arguments(0f, 9.999f)]
    [Arguments(5f, 5f)]
    public async Task ContainsShouldIncludeTheLeftAndTopEdges(float x, float y)
    {
        Rect rect = new(0f, 0f, 10f, 10f);

        bool contains = rect.Contains(new Point(x, y));

        await contains.Should().BeTrue();
    }

    [Test]
    [Arguments(20f, 25f)]
    [Arguments(15f, 30f)]
    [Arguments(20f, 30f)]
    public async Task ContainsShouldExcludeTheRightAndBottomEdges(float x, float y)
    {
        Rect rect = new(10f, 20f, 10f, 10f);

        bool contains = rect.Contains(new Point(x, y));

        await contains.Should().BeFalse();
    }

    [Test]
    [Arguments(10.001f, 5f)]
    [Arguments(5f, -0.001f)]
    public async Task ContainsShouldExcludePointsPastAnEdge(float x, float y)
    {
        Rect rect = new(0f, 0f, 10f, 10f);

        bool contains = rect.Contains(new Point(x, y));

        await contains.Should().BeFalse();
    }

    [Test]
    public async Task ContainsShouldPutAPointOnTheEdgeBetweenTwoRectsInOnlyOne()
    {
        Rect left = new(0f, 0f, 100f, 50f);
        Rect right = new(100f, 0f, 100f, 50f);
        Point mouse = new(100f, 25f);

        bool inLeft = left.Contains(mouse);
        bool inRight = right.Contains(mouse);

        await inLeft.Should().NotBeEqualTo(inRight);
    }

    [Test]
    public async Task ZeroWidthRectShouldContainNoPoint()
    {
        Rect line = new(5f, 0f, 0f, 10f);

        bool contains = line.Contains(new Point(5f, 5f));

        await contains.Should().BeFalse();
    }

    [Test]
    public async Task EmptyRectShouldContainNoPoint()
    {
        Rect empty = new(0f, 0f, -1f, 10f);

        bool contains = empty.Contains(new Point(0f, 0f));

        await contains.Should().BeFalse();
    }

    [Test]
    public async Task RectShouldContainItself()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        bool contains = rect.Contains(rect);

        await contains.Should().BeTrue();
    }

    [Test]
    public async Task RectShouldContainARectTouchingItsCorner()
    {
        Rect screen = new(0f, 0f, 1280f, 720f);
        Rect rect = new(1200f, 700f, 80f, 20f);

        bool contains = screen.Contains(rect);

        await contains.Should().BeTrue();
    }

    [Test]
    [Arguments(-1f, 700f, 80f, 20f)]
    [Arguments(1200f, -1f, 80f, 20f)]
    [Arguments(1200f, 700f, 81f, 20f)]
    [Arguments(1200f, 700f, 80f, 21f)]
    public async Task RectShouldNotContainARectCrossingAnEdge(float x, float y, float width, float height)
    {
        Rect screen = new(0f, 0f, 1280f, 720f);
        Rect rect = new(x, y, width, height);

        bool contains = screen.Contains(rect);

        await contains.Should().BeFalse();
    }

    [Test]
    public async Task RectShouldNotContainAnEmptyRect()
    {
        Rect screen = new(0f, 0f, 1280f, 720f);
        Rect rect = new(10f, 10f, -1f, 10f);

        bool contains = screen.Contains(rect);

        await contains.Should().BeFalse();
    }

    [Test]
    public async Task EmptyRectShouldContainNoRect()
    {
        Rect empty = new(1000f, 0f, -1e-6f, 10f);
        Rect rect = new(1000f, 0f, 0f, 10f);

        bool contains = empty.Contains(rect);

        await contains.Should().BeFalse();
    }

    [Test]
    public async Task ContainsAllShouldReturnTrueForNoPoint()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        bool containsAll = rect.ContainsAll([]);

        await containsAll.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAllShouldReturnTrueWhenEveryPointIsInside()
    {
        Rect rect = new(0f, 0f, 10f, 10f);

        bool containsAll = rect.ContainsAll([new Point(1f, 1f), new Point(9f, 9f)]);

        await containsAll.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAllShouldReturnFalseWhenOnePointIsOutside()
    {
        Rect rect = new(0f, 0f, 10f, 10f);

        bool containsAll = rect.ContainsAll([new Point(1f, 1f), new Point(20f, 20f)]);

        await containsAll.Should().BeFalse();
    }

    [Test]
    public async Task ContainsAnyShouldReturnFalseForNoPoint()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        bool containsAny = rect.ContainsAny([]);

        await containsAny.Should().BeFalse();
    }

    [Test]
    public async Task ContainsAnyShouldReturnTrueWhenOnePointIsInside()
    {
        Rect rect = new(0f, 0f, 10f, 10f);

        bool containsAny = rect.ContainsAny([new Point(20f, 20f), new Point(1f, 1f)]);

        await containsAny.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAnyShouldReturnFalseWhenEveryPointIsOutside()
    {
        Rect rect = new(0f, 0f, 10f, 10f);

        bool containsAny = rect.ContainsAny([new Point(20f, 20f), new Point(-1f, 5f)]);

        await containsAny.Should().BeFalse();
    }

    [Test]
    [Arguments(10f, 0f)]
    [Arguments(0f, 10f)]
    public async Task RectsSharingAnEdgeShouldNotIntersect(float x, float y)
    {
        Rect rect = new(0f, 0f, 10f, 10f);
        Rect other = new(x, y, 10f, 10f);

        bool intersects = rect.Intersects(other);

        await intersects.Should().BeFalse();
    }

    [Test]
    [Arguments(10f, 0f)]
    [Arguments(0f, 10f)]
    public async Task TryIntersectShouldReturnFalseForRectsSharingAnEdge(float x, float y)
    {
        bool found = Rect.TryIntersect(new Rect(0f, 0f, 10f, 10f), new Rect(x, y, 10f, 10f), out _);

        await found.Should().BeFalse();
    }

    [Test]
    public async Task TryIntersectShouldGiveZeroForRectsSharingAnEdge()
    {
        Rect.TryIntersect(new Rect(0f, 0f, 10f, 10f), new Rect(10f, 0f, 10f, 10f), out Rect intersection);

        await intersection.Should().BeEqualTo(Rect.Zero);
    }

    [Test]
    [Arguments(0f, 5f)]
    [Arguments(5f, 0f)]
    [Arguments(-2f, 5f)]
    [Arguments(5f, -2f)]
    public async Task ARectWithoutAnAreaShouldNotIntersectTheOneAroundIt(float width, float height)
    {
        Rect rect = new(0f, 0f, 10f, 10f);
        Rect flat = new(5f, 5f, width, height);

        bool intersects = flat.Intersects(rect);

        await intersects.Should().BeFalse();
    }

    [Test]
    [Arguments(0f, 5f)]
    [Arguments(5f, 0f)]
    [Arguments(-2f, 5f)]
    [Arguments(5f, -2f)]
    public async Task ARectShouldNotIntersectOneWithoutAnAreaInsideIt(float width, float height)
    {
        Rect rect = new(0f, 0f, 10f, 10f);
        Rect flat = new(5f, 5f, width, height);

        bool intersects = rect.Intersects(flat);

        await intersects.Should().BeFalse();
    }

    [Test]
    public async Task OverlappingRectsShouldIntersect()
    {
        Rect left = new(0f, 0f, 10f, 10f);

        bool intersects = left.Intersects(new Rect(5f, 5f, 10f, 10f));

        await intersects.Should().BeTrue();
    }

    [Test]
    public async Task TryIntersectShouldGiveTheOverlap()
    {
        Rect.TryIntersect(new Rect(0f, 0f, 10f, 10f), new Rect(5f, 5f, 10f, 10f), out Rect intersection);

        await intersection.Should().BeEqualTo(new Rect(5f, 5f, 5f, 5f));
    }

    [Test]
    public async Task TryIntersectShouldGiveTheSameOverlapInTheOtherOrder()
    {
        Rect.TryIntersect(new Rect(5f, 5f, 10f, 10f), new Rect(0f, 0f, 10f, 10f), out Rect intersection);

        await intersection.Should().BeEqualTo(new Rect(5f, 5f, 5f, 5f));
    }

    [Test]
    [Arguments(10.5f, 0f)]
    [Arguments(0f, 10.5f)]
    public async Task SeparateRectsShouldNotIntersect(float x, float y)
    {
        Rect rect = new(0f, 0f, 10f, 10f);
        Rect other = new(x, y, 10f, 10f);

        bool intersects = rect.Intersects(other);

        await intersects.Should().BeFalse();
    }

    [Test]
    [Arguments(10.5f, 0f)]
    [Arguments(0f, 10.5f)]
    public async Task TryIntersectShouldReturnFalseForSeparateRects(float x, float y)
    {
        bool found = Rect.TryIntersect(new Rect(0f, 0f, 10f, 10f), new Rect(x, y, 10f, 10f), out _);

        await found.Should().BeFalse();
    }

    [Test]
    public async Task TryIntersectShouldGiveZeroForSeparateRects()
    {
        Rect.TryIntersect(new Rect(0f, 0f, 10f, 10f), new Rect(10.5f, 0f, 10f, 10f), out Rect intersection);

        await intersection.Should().BeEqualTo(Rect.Zero);
    }

    [Test]
    public async Task UnionShouldCoverBothRects()
    {
        Rect union = Rect.Union(new Rect(0f, 0f, 10f, 10f), new Rect(20f, 5f, 10f, 10f));

        await union.Should().BeEqualTo(new Rect(0f, 0f, 30f, 15f));
    }

    [Test]
    public async Task UnionShouldGiveTheSameRectInTheOtherOrder()
    {
        Rect union = Rect.Union(new Rect(20f, 5f, 10f, 10f), new Rect(0f, 0f, 10f, 10f));

        await union.Should().BeEqualTo(new Rect(0f, 0f, 30f, 15f));
    }

    [Test]
    public async Task UnionShouldIgnoreAnEmptyFirstRect()
    {
        Rect rect = new(10f, 20f, 30f, 40f);
        Rect union = Rect.Union(new Rect(100f, 100f, -1f, -1f), rect);

        await union.Should().BeEqualTo(rect);
    }

    [Test]
    public async Task UnionShouldIgnoreAnEmptySecondRect()
    {
        Rect rect = new(10f, 20f, 30f, 40f);
        Rect union = Rect.Union(rect, new Rect(100f, 100f, -1f, -1f));

        await union.Should().BeEqualTo(rect);
    }

    [Test]
    public async Task UnionShouldStayEmptyForTwoEmptyRects()
    {
        Rect empty = new(100f, 100f, -1f, -1f);

        Rect union = Rect.Union(empty, empty);

        await union.IsEmpty.Should().BeTrue();
    }

    [Test]
    public async Task UnionShouldNotAddTheOriginAfterTwoEmptyRects()
    {
        Rect empty = new(100f, 100f, -1f, -1f);
        Rect rect = new(10f, 10f, 5f, 5f);

        Rect union = Rect.Union(Rect.Union(empty, empty), rect);

        await union.Should().BeEqualTo(rect);
    }

    [Test]
    public async Task UnionWithPointsShouldGrowABoundingBoxFromAnEmptyRect()
    {
        Rect bounds = new(0f, 0f, -1f, -1f);

        bounds = Rect.Union(bounds, new Point(5f, 5f));
        bounds = Rect.Union(bounds, new Point(1f, 9f));
        bounds = Rect.Union(bounds, new Point(9f, 1f));
        bounds = Rect.Union(bounds, new Point(4f, 4f));

        await bounds.Should().BeEqualTo(Rect.FromEdges(1f, 1f, 9f, 9f));
    }

    [Test]
    public async Task TryEncloseShouldGiveTheBoundsOfEveryPoint()
    {
        Rect.TryEnclose([new Point(5f, 5f), new Point(1f, 9f), new Point(9f, 1f), new Point(4f, 4f)], out Rect bounds);

        await bounds.Should().BeEqualTo(Rect.FromEdges(1f, 1f, 9f, 9f));
    }

    [Test]
    public async Task TryEncloseShouldGiveAZeroSizeRectForASinglePoint()
    {
        Rect.TryEnclose([new Point(4f, 2f)], out Rect bounds);

        await bounds.Should().BeEqualTo(new Rect(4f, 2f, 0f, 0f));
    }

    [Test]
    public async Task TryEncloseShouldReturnTrueWithPoints()
    {
        bool found = Rect.TryEnclose([new Point(4f, 2f)], out _);

        await found.Should().BeTrue();
    }

    [Test]
    public async Task TryEncloseShouldReturnFalseWithoutPoints()
    {
        bool found = Rect.TryEnclose([], out _);

        await found.Should().BeFalse();
    }

    [Test]
    public async Task TryEncloseShouldGiveZeroWithoutPoints()
    {
        Rect.TryEnclose([], out Rect bounds);

        await bounds.Should().BeEqualTo(Rect.Zero);
    }

    [Test]
    public async Task RoundShouldKeepTwoRectsSharingAnEdgeAdjacent()
    {
        Rect left = new(0.6f, 0f, 0.8f, 1f);
        Rect right = new(1.4f, 0f, 1f, 1f);

        RectI roundedLeft = left.Round();
        RectI roundedRight = right.Round();

        await roundedLeft.Right.Should().BeEqualTo(roundedRight.Left);
    }

    [Test]
    public async Task RoundShouldSendHalvesAwayFromZero()
    {
        RectI rounded = new Rect(0.5f, -0.5f, 1f, 1f).Round();

        await rounded.Should().BeEqualTo(RectI.FromEdges(1, -1, 2, 1));
    }

    [Test]
    public async Task RoundOutShouldCoverEveryTouchedCell()
    {
        RectI cells = new Rect(0.5f, 0.5f, 1f, 1f).RoundOut();

        await cells.Should().BeEqualTo(new RectI(0, 0, 2, 2));
    }

    [Test]
    public async Task RoundOutShouldCoverEveryTouchedCellBelowZero()
    {
        RectI cells = new Rect(-0.5f, -0.5f, 1f, 1f).RoundOut();

        await cells.Should().BeEqualTo(new RectI(-1, -1, 2, 2));
    }

    [Test]
    public async Task RoundOutShouldNotGrowARectOnWholeCells()
    {
        RectI cells = new Rect(1f, 2f, 3f, 4f).RoundOut();

        await cells.Should().BeEqualTo(new RectI(1, 2, 3, 4));
    }

    [Test]
    [Arguments(5f, 5f, 15f, 40f, 50f)]
    [Arguments(-5f, 15f, 25f, 20f, 30f)]
    public async Task GrowShouldMoveEachSideByTheAmount(float amount, float x, float y, float width, float height)
    {
        Rect grown = new Rect(10f, 20f, 30f, 40f).Grow(amount);

        await grown.Should().BeEqualTo(new Rect(x, y, width, height));
    }

    [Test]
    [Arguments(-18f, 25f, 38f, 0f, 4f)]
    [Arguments(-100f, 25f, 40f, 0f, 0f)]
    public async Task GrowShouldStopAtTheCenterForALargeNegativeAmount(float amount, float x, float y, float width, float height)
    {
        Rect shrunk = new Rect(10f, 20f, 30f, 40f).Grow(amount);

        await shrunk.Should().BeEqualTo(new Rect(x, y, width, height));
    }

    [Test]
    public async Task GrowShouldKeepAnEmptyRectUnchanged()
    {
        Rect empty = new(10f, 20f, -1f, 40f);

        Rect grown = empty.Grow(5f);

        await grown.Should().BeEqualTo(empty);
    }

    [Test]
    public async Task OffsetShouldMoveTheRect()
    {
        Rect moved = new Rect(10f, 10f, 5f, 5f).Offset(new Vector2(-10f, 2.5f));

        await moved.Should().BeEqualTo(new Rect(0f, 12.5f, 5f, 5f));
    }

    [Test]
    public async Task EqualsShouldReturnTrueForARectWithTheSameComponents()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        bool result = rect.Equals(new Rect(10f, 20f, 30f, 40f));

        await result.Should().BeTrue();
    }

    [Test]
    [Arguments(11f, 20f, 30f, 40f)]
    [Arguments(10f, 21f, 30f, 40f)]
    [Arguments(10f, 20f, 31f, 40f)]
    [Arguments(10f, 20f, 30f, 41f)]
    public async Task EqualsShouldReturnFalseForARectThatDiffersByOneComponent(float x, float y, float width, float height)
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        bool result = rect.Equals(new Rect(x, y, width, height));

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsShouldTreatNaNAsEqualToNaN()
    {
        Rect rect = new(float.NaN, 0f, 0f, 0f);

        bool result = rect.Equals(new Rect(float.NaN, 0f, 0f, 0f));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsShouldReturnTrueForNegativeZero()
    {
        Rect rect = new(0f, 0f, 0f, 0f);

        bool result = rect.Equals(new Rect(float.NegativeZero, 0f, 0f, 0f));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnTrueForTheSameRectBoxed()
    {
        Rect rect = new(10f, 20f, 30f, 40f);
        object boxed = new Rect(10f, 20f, 30f, 40f);

        bool result = rect.Equals(boxed);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForNull()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        bool result = rect.Equals(null);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForAnotherType()
    {
        Rect rect = new(10f, 20f, 30f, 40f);
        object cells = new RectI(10, 20, 30, 40);

        bool result = rect.Equals(cells);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task GetHashCodeShouldMatchForEqualRects()
    {
        int hash = new Rect(0f, 0f, 32f, 32f).GetHashCode();

        await hash.Should().BeEqualTo(new Rect(0f, 0f, 32f, 32f).GetHashCode());
    }

    [Test]
    public async Task GetHashCodeShouldMatchForZeroAndNegativeZero()
    {
        int hash = new Rect(0f, 0f, 0f, 0f).GetHashCode();

        await hash.Should().BeEqualTo(new Rect(float.NegativeZero, 0f, 0f, 0f).GetHashCode());
    }

    [Test]
    public async Task EqualityShouldReturnTrueForIdenticalRects()
    {
        Rect empty = new(5f, 5f, -1f, 10f);

        bool result = empty == new Rect(5f, 5f, -1f, 10f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualityShouldTellEmptyRectsApart()
    {
        bool result = new Rect(5f, 5f, -1f, 10f) == new Rect(0f, 0f, -1f, 10f);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualityShouldTreatNaNAsEqualToNaN()
    {
        Rect rect = new(float.NaN, 0f, 0f, 0f);

        bool result = rect == new Rect(float.NaN, 0f, 0f, 0f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityShouldReturnTrueForDifferentRects()
    {
        bool result = new Rect(10f, 20f, 30f, 40f) != new Rect(10f, 20f, 30f, 41f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityShouldReturnFalseForIdenticalRects()
    {
        Rect rect = new(10f, 20f, 30f, 40f);

        bool result = rect != new Rect(10f, 20f, 30f, 40f);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task IsApproximatelyShouldReturnTrueForARectWithinTheTolerance()
    {
        bool result = new Rect(0f, 0f, 10f, 10f).IsApproximately(new Rect(0.01f, 0f, 10f, 9.99f), 0.02f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task IsApproximatelyShouldReturnTrueForARectExactlyAtTheTolerance()
    {
        bool result = new Rect(0f, 0f, 10f, 10f).IsApproximately(new Rect(0.5f, -0.5f, 10.5f, 9.5f), 0.5f);

        await result.Should().BeTrue();
    }

    [Test]
    [Arguments(0.1f, 0f, 10f, 10f)]
    [Arguments(0f, 0.1f, 10f, 10f)]
    [Arguments(0f, 0f, 10.1f, 10f)]
    [Arguments(0f, 0f, 10f, 10.1f)]
    public async Task IsApproximatelyShouldReturnFalseForARectOutsideTheTolerance(float x, float y, float width, float height)
    {
        bool result = new Rect(0f, 0f, 10f, 10f).IsApproximately(new Rect(x, y, width, height), 0.02f);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task DeconstructShouldGiveEveryComponent()
    {
        Rect rect = new(10f, 20f, 30f, 40f);
        (float x, float y, float width, float height) = rect;

        await (x, y, width, height).Should().BeEqualTo((10f, 20f, 30f, 40f));
    }

    [Test]
    [Culture("fr-CA")]
    public async Task ToStringShouldUseTheCurrentCulture()
    {
        string result = new Rect(1.5f, 2.5f, 3f, 4f).ToString();

        await result.Should().BeEqualTo("(1,5; 2,5; 3; 4)");
    }

    [Test]
    public async Task TryFormatShouldWriteTheSameTextAsToString()
    {
        Rect value = new(1.5f, 2.5f, 3f, 4f);
        CultureInfo culture = CultureInfo.GetCultureInfo("fr-CA");
        char[] buffer = new char[64];

        value.TryFormat(buffer, out int written, default, culture);

        await new string(buffer, 0, written).Should().BeEqualTo(value.ToString(null, culture));
    }

    [Test]
    public async Task TryFormatShouldReturnFalseWhenTheDestinationIsTooSmall()
    {
        Rect value = new(1.5f, 2.5f, 3f, 4f);
        char[] buffer = new char[4];

        bool result = value.TryFormat(buffer, out int written, default, CultureInfo.InvariantCulture);

        await result.Should().BeFalse();
        await written.Should().BeZero();
    }

    [Test]
    public async Task TryFormatUtf8ShouldWriteTheSameTextAsToString()
    {
        Rect value = new(1.5f, 2.5f, 3f, 4f);
        CultureInfo culture = CultureInfo.GetCultureInfo("fr-CA");
        byte[] buffer = new byte[64];

        value.TryFormat(buffer, out int written, default, culture);

        await Encoding.UTF8.GetString(buffer, 0, written).Should().BeEqualTo(value.ToString(null, culture));
    }

    [Test]
    public async Task ToStringShouldSeparateWithCommasForTheInvariantCulture()
    {
        string result = new Rect(0.5f, 1f, 2.25f, 3f).ToString(null, CultureInfo.InvariantCulture);

        await result.Should().BeEqualTo("(0.5, 1, 2.25, 3)");
    }

    [Test]
    public async Task ToStringShouldSeparateWithSemicolonsWhenTheDecimalSeparatorIsAComma()
    {
        string result = new Rect(0.5f, 1f, 2.25f, 3f).ToString(null, CultureInfo.GetCultureInfo("fr-CA"));

        await result.Should().BeEqualTo("(0,5; 1; 2,25; 3)");
    }

    [Test]
    public async Task ContainsAllShouldReturnTrueForAListInside()
    {
        Rect area = new(0f, 0f, 10f, 10f);
        List<Point> points = [new Point(1f, 1f), new Point(9f, 9f)];

        bool containsAll = area.ContainsAll(points);

        await containsAll.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAllShouldReturnTrueForAnArrayPassedAsASequence()
    {
        Rect area = new(0f, 0f, 10f, 10f);

        Point[] array = [new Point(1f, 1f), new Point(9f, 9f)];
        IEnumerable<Point> points = array;

        bool containsAll = area.ContainsAll(points);

        await containsAll.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAllShouldReturnFalseForASequenceWithOnePointOutside()
    {
        Rect area = new(0f, 0f, 10f, 10f);

        bool containsAll = area.ContainsAll(Lazily(new Point(1f, 1f), new Point(20f, 20f)));

        await containsAll.Should().BeFalse();
    }

    [Test]
    public async Task ContainsAllShouldReturnTrueForAnEmptySequence()
    {
        Rect area = new(0f, 0f, 10f, 10f);

        bool containsAll = area.ContainsAll(Lazily());

        await containsAll.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAnyShouldReturnTrueForASequenceWithOnePointInside()
    {
        Rect area = new(0f, 0f, 10f, 10f);

        bool containsAny = area.ContainsAny(Lazily(new Point(20f, 20f), new Point(9f, 9f)));

        await containsAny.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAnyShouldReturnFalseForASequenceOutside()
    {
        Rect area = new(0f, 0f, 10f, 10f);

        bool containsAny = area.ContainsAny(Lazily(new Point(20f, 20f), new Point(-1f, 5f)));

        await containsAny.Should().BeFalse();
    }

    [Test]
    public async Task ContainsAnyShouldReturnFalseForAListOutside()
    {
        Rect area = new(0f, 0f, 10f, 10f);
        List<Point> points = [new Point(20f, 20f), new Point(-1f, 5f)];

        bool containsAny = area.ContainsAny(points);

        await containsAny.Should().BeFalse();
    }

    [Test]
    public async Task TryEncloseShouldGiveTheBoundsOfASequence()
    {
        Rect.TryEnclose(Lazily(new Point(5f, 5f), new Point(1f, 9f), new Point(9f, 1f), new Point(4f, 4f)), out Rect bounds);

        await bounds.Should().BeEqualTo(Rect.FromEdges(1f, 1f, 9f, 9f));
    }

    [Test]
    public async Task TryEncloseShouldGiveTheBoundsOfAList()
    {
        List<Point> points = [new Point(1f, 1f), new Point(5f, 5f), new Point(9f, 3f)];

        Rect.TryEnclose(points, out Rect bounds);

        await bounds.Should().BeEqualTo(Rect.FromEdges(1f, 1f, 9f, 5f));
    }

    [Test]
    public async Task TryEncloseShouldReturnFalseForAnEmptySequence()
    {
        bool found = Rect.TryEnclose(Lazily(), out _);

        await found.Should().BeFalse();
    }

    [Test]
    public async Task ContainsAllShouldThrowForANullSequence()
    {
        Rect area = new(0f, 0f, 10f, 10f);
        IEnumerable<Point> points = null!;

        await Assert.That(() => area.ContainsAll(points))
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    public async Task ContainsAnyShouldThrowForANullSequence()
    {
        Rect area = new(0f, 0f, 10f, 10f);
        IEnumerable<Point> points = null!;

        await Assert.That(() => area.ContainsAny(points))
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    public async Task TryEncloseShouldThrowForANullSequence()
    {
        IEnumerable<Point> points = null!;

        await Assert.That(() => Rect.TryEnclose(points, out _))
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    public async Task SerializeShouldWriteOnlyThePositionAndTheSize()
    {
        string json = JsonSerializer.Serialize(new Rect(1.5f, 2f, 3f, 4f), RectJsonContext.Default.Rect);

        await json.Should().BeEqualTo("""{"X":1.5,"Y":2,"Width":3,"Height":4}""");
    }

    [Test]
    public async Task DeserializeShouldGiveTheRectangleBack()
    {
        Rect rect = JsonSerializer.Deserialize("""{"X":1.5,"Y":2,"Width":3,"Height":4}""", RectJsonContext.Default.Rect);

        await rect.Should().BeEqualTo(new Rect(1.5f, 2f, 3f, 4f));
    }

    private static IEnumerable<Point> Lazily(params Point[] points)
    {
        foreach (Point point in points)
            yield return point;
    }

    [JsonSerializable(typeof(Rect))]
    private sealed partial class RectJsonContext : JsonSerializerContext;
}
