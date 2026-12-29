// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TUnit.Core.Executors;

namespace KappaDuck.Khaos.Tests.Mathematics;

internal sealed partial class RectITests
{
    [Test]
    public async Task ConstructorShouldTakeThePositionAndTheSize()
    {
        RectI rect = new(new PointI(10, 20), new SizeI(30, 40));

        await rect.X.Should().BeEqualTo(10);
        await rect.Y.Should().BeEqualTo(20);
        await rect.Width.Should().BeEqualTo(30);
        await rect.Height.Should().BeEqualTo(40);
    }

    [Test]
    public async Task RightShouldBeTheLeftEdgePlusTheWidth()
    {
        RectI rect = new(10, 20, 30, 40);

        await rect.Right.Should().BeEqualTo(40);
    }

    [Test]
    public async Task BottomShouldBeTheTopEdgePlusTheHeight()
    {
        RectI rect = new(10, 20, 30, 40);

        await rect.Bottom.Should().BeEqualTo(60);
    }

    [Test]
    public async Task CenterShouldBeHalfwayBetweenTheEdges()
    {
        RectI rect = new(10, 20, 30, 40);

        await rect.Center.Should().BeEqualTo(new Point(25f, 40f));
    }

    [Test]
    public async Task CenterShouldFallBetweenCellsForAnOddSize()
    {
        RectI rect = new(0, 0, 3, 5);

        await rect.Center.Should().BeEqualTo(new Point(1.5f, 2.5f));
    }

    [Test]
    public async Task AreaShouldMultiplyTheDimensions()
    {
        RectI rect = new(10, 20, 30, 40);

        await rect.Area.Should().BeEqualTo(1200L);
    }

    [Test]
    public async Task AreaShouldNotOverflowForLargeRects()
    {
        RectI rect = new(0, 0, 50_000, 50_000);

        await rect.Area.Should().BeEqualTo(2_500_000_000L);
    }

    [Test]
    [Arguments(10, 5, false)]
    [Arguments(0, 5, true)]
    [Arguments(5, 0, true)]
    [Arguments(-1, 5, true)]
    public async Task IsEmptyShouldReturnTrueForAZeroOrNegativeDimension(int width, int height, bool expected)
    {
        RectI rect = new(3, 3, width, height);

        await rect.IsEmpty.Should().BeEqualTo(expected);
    }

    [Test]
    [Arguments(10, 5)]
    [Arguments(0, 5)]
    [Arguments(5, 0)]
    [Arguments(-1, 5)]
    public async Task SizeIsEmptyShouldAgreeWithRectIsEmpty(int width, int height)
    {
        RectI rect = new(3, 3, width, height);

        await rect.Size.IsEmpty.Should().BeEqualTo(rect.IsEmpty);
    }

    [Test]
    [Arguments(0, 0)]
    [Arguments(9, 0)]
    [Arguments(0, 9)]
    [Arguments(9, 9)]
    [Arguments(5, 5)]
    public async Task ContainsShouldIncludeEveryCellInside(int x, int y)
    {
        RectI rect = new(0, 0, 10, 10);

        bool contains = rect.Contains(new PointI(x, y));

        await contains.Should().BeTrue();
    }

    [Test]
    [Arguments(10, 0)]
    [Arguments(0, 10)]
    [Arguments(-1, 5)]
    [Arguments(5, -1)]
    public async Task ContainsShouldExcludeTheRightAndBottomEdges(int x, int y)
    {
        RectI rect = new(0, 0, 10, 10);

        bool contains = rect.Contains(new PointI(x, y));

        await contains.Should().BeFalse();
    }

    [Test]
    public async Task ZeroWidthRectShouldContainNoCell()
    {
        RectI line = new(5, 0, 0, 10);

        bool contains = line.Contains(new PointI(5, 5));

        await contains.Should().BeFalse();
    }

    [Test]
    public async Task EmptyRectShouldContainNoCell()
    {
        RectI empty = new(0, 0, -1, 10);

        bool contains = empty.Contains(new PointI(0, 0));

        await contains.Should().BeFalse();
    }

    [Test]
    public async Task RectShouldContainItself()
    {
        RectI rect = new(10, 20, 30, 40);

        bool contains = rect.Contains(rect);

        await contains.Should().BeTrue();
    }

    [Test]
    public async Task RectShouldContainARectTouchingItsCorner()
    {
        RectI screen = new(0, 0, 1280, 720);
        RectI rect = new(1200, 700, 80, 20);

        bool contains = screen.Contains(rect);

        await contains.Should().BeTrue();
    }

    [Test]
    [Arguments(-1, 700, 80, 20)]
    [Arguments(1200, -1, 80, 20)]
    [Arguments(1200, 700, 81, 20)]
    [Arguments(1200, 700, 80, 21)]
    public async Task RectShouldNotContainARectCrossingAnEdge(int x, int y, int width, int height)
    {
        RectI screen = new(0, 0, 1280, 720);
        RectI rect = new(x, y, width, height);

        bool contains = screen.Contains(rect);

        await contains.Should().BeFalse();
    }

    [Test]
    public async Task RectShouldNotContainAnEmptyRect()
    {
        RectI screen = new(0, 0, 1280, 720);
        RectI rect = new(10, 10, 0, 10);

        bool contains = screen.Contains(rect);

        await contains.Should().BeFalse();
    }

    [Test]
    public async Task EmptyRectShouldContainNoRect()
    {
        RectI empty = new(0, 0, 0, 10);
        RectI rect = new(0, 0, 1, 10);

        bool contains = empty.Contains(rect);

        await contains.Should().BeFalse();
    }

    [Test]
    public async Task ContainsAllShouldReturnTrueForNoCell()
    {
        RectI rect = new(10, 20, 30, 40);

        bool containsAll = rect.ContainsAll([]);

        await containsAll.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAllShouldReturnTrueWhenEveryCellIsInside()
    {
        RectI rect = new(0, 0, 10, 10);

        bool containsAll = rect.ContainsAll([new PointI(1, 1), new PointI(9, 9)]);

        await containsAll.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAllShouldReturnFalseWhenOneCellIsOutside()
    {
        RectI rect = new(0, 0, 10, 10);

        bool containsAll = rect.ContainsAll([new PointI(1, 1), new PointI(10, 10)]);

        await containsAll.Should().BeFalse();
    }

    [Test]
    public async Task ContainsAnyShouldReturnFalseForNoCell()
    {
        RectI rect = new(10, 20, 30, 40);

        bool containsAny = rect.ContainsAny([]);

        await containsAny.Should().BeFalse();
    }

    [Test]
    public async Task ContainsAnyShouldReturnTrueWhenOneCellIsInside()
    {
        RectI rect = new(0, 0, 10, 10);

        bool containsAny = rect.ContainsAny([new PointI(20, 20), new PointI(1, 1)]);

        await containsAny.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAnyShouldReturnFalseWhenEveryCellIsOutside()
    {
        RectI rect = new(0, 0, 10, 10);

        bool containsAny = rect.ContainsAny([new PointI(20, 20), new PointI(10, 5)]);

        await containsAny.Should().BeFalse();
    }

    [Test]
    [Arguments(10, 0)]
    [Arguments(0, 10)]
    public async Task RectsSharingAnEdgeShouldNotIntersect(int x, int y)
    {
        RectI rect = new(0, 0, 10, 10);
        RectI other = new(x, y, 10, 10);

        bool intersects = rect.Intersects(other);

        await intersects.Should().BeFalse();
    }

    [Test]
    [Arguments(10, 0)]
    [Arguments(0, 10)]
    public async Task TryIntersectShouldReturnFalseForRectsSharingAnEdge(int x, int y)
    {
        bool found = RectI.TryIntersect(new RectI(0, 0, 10, 10), new RectI(x, y, 10, 10), out _);

        await found.Should().BeFalse();
    }

    [Test]
    public async Task TryIntersectShouldGiveZeroForRectsSharingAnEdge()
    {
        RectI.TryIntersect(new RectI(0, 0, 10, 10), new RectI(10, 0, 10, 10), out RectI intersection);

        await intersection.Should().BeEqualTo(RectI.Zero);
    }

    [Test]
    public async Task OverlappingRectsShouldIntersect()
    {
        RectI left = new(0, 0, 10, 10);
        RectI right = new(5, 5, 10, 10);

        bool intersects = left.Intersects(right);

        await intersects.Should().BeTrue();
    }

    [Test]
    public async Task TryIntersectShouldGiveTheOverlap()
    {
        RectI.TryIntersect(new RectI(0, 0, 10, 10), new RectI(5, 5, 10, 10), out RectI intersection);

        await intersection.Should().BeEqualTo(new RectI(5, 5, 5, 5));
    }

    [Test]
    public async Task TryIntersectShouldGiveTheSameOverlapInTheOtherOrder()
    {
        RectI.TryIntersect(new RectI(5, 5, 10, 10), new RectI(0, 0, 10, 10), out RectI intersection);

        await intersection.Should().BeEqualTo(new RectI(5, 5, 5, 5));
    }

    [Test]
    [Arguments(11, 0)]
    [Arguments(0, 11)]
    public async Task SeparateRectsShouldNotIntersect(int x, int y)
    {
        RectI rect = new(0, 0, 10, 10);
        RectI other = new(x, y, 10, 10);

        bool intersects = rect.Intersects(other);

        await intersects.Should().BeFalse();
    }

    [Test]
    [Arguments(11, 0)]
    [Arguments(0, 11)]
    public async Task TryIntersectShouldReturnFalseForSeparateRects(int x, int y)
    {
        bool found = RectI.TryIntersect(new RectI(0, 0, 10, 10), new RectI(x, y, 10, 10), out _);

        await found.Should().BeFalse();
    }

    [Test]
    public async Task TryIntersectShouldGiveZeroForSeparateRects()
    {
        RectI.TryIntersect(new RectI(0, 0, 10, 10), new RectI(11, 0, 10, 10), out RectI intersection);

        await intersection.Should().BeEqualTo(RectI.Zero);
    }

    [Test]
    public async Task UnionShouldCoverBothRects()
    {
        RectI union = RectI.Union(new RectI(0, 0, 10, 10), new RectI(20, 5, 10, 10));

        await union.Should().BeEqualTo(new RectI(0, 0, 30, 15));
    }

    [Test]
    public async Task UnionShouldGiveTheSameRectInTheOtherOrder()
    {
        RectI union = RectI.Union(new RectI(20, 5, 10, 10), new RectI(0, 0, 10, 10));

        await union.Should().BeEqualTo(new RectI(0, 0, 30, 15));
    }

    [Test]
    public async Task UnionShouldIgnoreAnEmptyFirstRect()
    {
        RectI rect = new(10, 20, 30, 40);
        RectI union = RectI.Union(new RectI(100, 100, 0, 0), rect);

        await union.Should().BeEqualTo(rect);
    }

    [Test]
    public async Task UnionShouldIgnoreAnEmptySecondRect()
    {
        RectI rect = new(10, 20, 30, 40);
        RectI union = RectI.Union(rect, new RectI(100, 100, 0, 0));

        await union.Should().BeEqualTo(rect);
    }

    [Test]
    public async Task UnionOfTwoEmptyRectsShouldBeZero()
    {
        RectI empty = new(100, 100, 0, 0);

        RectI union = RectI.Union(empty, empty);

        await union.Should().BeEqualTo(RectI.Zero);
    }

    [Test]
    public async Task UnionWithCellsShouldGrowABoundingBoxFromAnEmptyRect()
    {
        RectI bounds = RectI.Zero;

        bounds = RectI.Union(bounds, new PointI(5, 5));
        bounds = RectI.Union(bounds, new PointI(1, 9));
        bounds = RectI.Union(bounds, new PointI(9, 1));
        bounds = RectI.Union(bounds, new PointI(4, 4));

        await bounds.Should().BeEqualTo(RectI.FromEdges(1, 1, 10, 10));
    }

    [Test]
    public async Task UnionWithACellShouldContainThatCell()
    {
        RectI room = new(4, 4, 8, 6);
        PointI cell = new(9, 3);

        RectI bounds = RectI.Union(room, cell);

        bool contains = bounds.Contains(cell);

        await contains.Should().BeTrue();
    }

    [Test]
    public async Task TryEncloseShouldCoverEveryCell()
    {
        RectI.TryEnclose([new PointI(5, 5), new PointI(1, 9), new PointI(9, 1), new PointI(4, 4)], out RectI bounds);

        await bounds.Should().BeEqualTo(RectI.FromEdges(1, 1, 10, 10));
    }

    [Test]
    public async Task TryEncloseShouldGiveOneCellForASingleCell()
    {
        RectI.TryEnclose([new PointI(4, 2)], out RectI bounds);

        await bounds.Should().BeEqualTo(new RectI(4, 2, 1, 1));
    }

    [Test]
    public async Task TryEncloseShouldReturnTrueWithCells()
    {
        bool found = RectI.TryEnclose([new PointI(4, 2)], out _);

        await found.Should().BeTrue();
    }

    [Test]
    public async Task TryEncloseShouldReturnFalseWithoutCells()
    {
        bool found = RectI.TryEnclose([], out _);

        await found.Should().BeFalse();
    }

    [Test]
    public async Task TryEncloseShouldGiveZeroWithoutCells()
    {
        RectI.TryEnclose([], out RectI bounds);

        await bounds.Should().BeEqualTo(RectI.Zero);
    }

    [Test]
    [Arguments(5, 5, 15, 40, 50)]
    [Arguments(-5, 15, 25, 20, 30)]
    public async Task GrowShouldMoveEachSideByTheAmount(int amount, int x, int y, int width, int height)
    {
        RectI grown = new RectI(10, 20, 30, 40).Grow(amount);

        await grown.Should().BeEqualTo(new RectI(x, y, width, height));
    }

    [Test]
    [Arguments(-2, 12, 22, 1, 3)]
    [Arguments(-3, 12, 23, 0, 1)]
    [Arguments(-4, 12, 23, 0, 0)]
    [Arguments(int.MinValue, 12, 23, 0, 0)]
    public async Task GrowShouldStopAtASizeOfZeroForALargeNegativeAmount(int amount, int x, int y, int width, int height)
    {
        RectI shrunk = new RectI(10, 20, 5, 7).Grow(amount);

        await shrunk.Should().BeEqualTo(new RectI(x, y, width, height));
    }

    [Test]
    public async Task GrowShouldKeepAnEmptyRectUnchanged()
    {
        RectI empty = new(10, 20, 0, 40);

        RectI grown = empty.Grow(5);

        await grown.Should().BeEqualTo(empty);
    }

    [Test]
    public async Task OffsetShouldMoveTheRect()
    {
        RectI moved = new RectI(10, 10, 5, 5).Offset(-10, 3);

        await moved.Should().BeEqualTo(new RectI(0, 13, 5, 5));
    }

    [Test]
    public async Task ImplicitOperatorShouldConvertToRectWithTheSameEdges()
    {
        Rect rect = new RectI(1, 2, 3, 4);

        await rect.Should().BeEqualTo(new Rect(1f, 2f, 3f, 4f));
    }

    [Test]
    public async Task EqualsShouldReturnTrueForARectWithTheSameComponents()
    {
        RectI rect = new(10, 20, 30, 40);

        bool result = rect.Equals(new RectI(10, 20, 30, 40));

        await result.Should().BeTrue();
    }

    [Test]
    [Arguments(11, 20, 30, 40)]
    [Arguments(10, 21, 30, 40)]
    [Arguments(10, 20, 31, 40)]
    [Arguments(10, 20, 30, 41)]
    public async Task EqualsShouldReturnFalseForARectThatDiffersByOneComponent(int x, int y, int width, int height)
    {
        RectI rect = new(10, 20, 30, 40);

        bool result = rect.Equals(new RectI(x, y, width, height));

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsObjectShouldReturnTrueForTheSameRectBoxed()
    {
        RectI rect = new(10, 20, 30, 40);
        object boxed = new RectI(10, 20, 30, 40);

        bool result = rect.Equals(boxed);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForNull()
    {
        RectI rect = new(10, 20, 30, 40);

        bool result = rect.Equals(null);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForAnotherType()
    {
        RectI rect = new(10, 20, 30, 40);
        object area = new Rect(10f, 20f, 30f, 40f);

        bool result = rect.Equals(area);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task GetHashCodeShouldMatchForEqualRects()
    {
        int hash = new RectI(0, 0, 32, 32).GetHashCode();

        await hash.Should().BeEqualTo(new RectI(0, 0, 32, 32).GetHashCode());
    }

    [Test]
    public async Task EqualityShouldReturnTrueForIdenticalRects()
    {
        RectI empty = new(5, 5, 0, 10);

        bool result = empty == new RectI(5, 5, 0, 10);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualityShouldTellEmptyRectsApart()
    {
        bool result = new RectI(5, 5, 0, 10) == new RectI(0, 0, 0, 10);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task InequalityShouldReturnTrueForDifferentRects()
    {
        bool result = new RectI(10, 20, 30, 40) != new RectI(10, 20, 30, 41);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityShouldReturnFalseForIdenticalRects()
    {
        RectI rect = new(10, 20, 30, 40);

        bool result = rect != new RectI(10, 20, 30, 40);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task DeconstructShouldGiveEveryComponent()
    {
        RectI rect = new(10, 20, 30, 40);
        (int x, int y, int width, int height) = rect;

        await (x, y, width, height).Should().BeEqualTo((10, 20, 30, 40));
    }

    [Test]
    [Culture("fr-CA")]
    public async Task ToStringShouldUseTheCurrentCulture()
    {
        string result = new RectI(1, -2, 3, 4).ToString();

        await result.Should().BeEqualTo("(1; -2; 3; 4)");
    }

    [Test]
    public async Task TryFormatShouldWriteTheSameTextAsToString()
    {
        RectI value = new(1, -2, 3, 4);
        CultureInfo culture = CultureInfo.GetCultureInfo("fr-CA");
        char[] buffer = new char[64];

        value.TryFormat(buffer, out int written, default, culture);

        await new string(buffer, 0, written).Should().BeEqualTo(value.ToString(null, culture));
    }

    [Test]
    public async Task TryFormatShouldReturnFalseWhenTheDestinationIsTooSmall()
    {
        RectI value = new(1, -2, 3, 4);
        char[] buffer = new char[4];

        bool result = value.TryFormat(buffer, out int written, default, CultureInfo.InvariantCulture);

        await result.Should().BeFalse();
        await written.Should().BeZero();
    }

    [Test]
    public async Task TryFormatUtf8ShouldWriteTheSameTextAsToString()
    {
        RectI value = new(1, -2, 3, 4);
        CultureInfo culture = CultureInfo.GetCultureInfo("fr-CA");
        byte[] buffer = new byte[64];

        value.TryFormat(buffer, out int written, default, culture);

        await Encoding.UTF8.GetString(buffer, 0, written).Should().BeEqualTo(value.ToString(null, culture));
    }

    [Test]
    public async Task ToStringShouldSeparateWithCommasForTheInvariantCulture()
    {
        string result = new RectI(-1, 2, 30, 40).ToString(null, CultureInfo.InvariantCulture);

        await result.Should().BeEqualTo("(-1, 2, 30, 40)");
    }

    [Test]
    public async Task ToStringShouldSeparateWithSemicolonsWhenTheDecimalSeparatorIsAComma()
    {
        string result = new RectI(-1, 2, 30, 40).ToString(null, CultureInfo.GetCultureInfo("fr-CA"));

        await result.Should().BeEqualTo("(-1; 2; 30; 40)");
    }

    [Test]
    public async Task ContainsAllShouldReturnTrueForAListInside()
    {
        RectI area = new(0, 0, 10, 10);
        List<PointI> points = [new PointI(1, 1), new PointI(9, 9)];

        bool containsAll = area.ContainsAll(points);

        await containsAll.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAllShouldReturnTrueForAnArrayPassedAsASequence()
    {
        RectI area = new(0, 0, 10, 10);

        PointI[] array = [new PointI(1, 1), new PointI(9, 9)];
        IEnumerable<PointI> points = array;

        bool containsAll = area.ContainsAll(points);

        await containsAll.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAllShouldReturnFalseForASequenceWithOneCellOutside()
    {
        RectI area = new(0, 0, 10, 10);

        bool containsAll = area.ContainsAll(Lazily(new PointI(1, 1), new PointI(10, 10)));

        await containsAll.Should().BeFalse();
    }

    [Test]
    public async Task ContainsAllShouldReturnTrueForAnEmptySequence()
    {
        RectI area = new(0, 0, 10, 10);

        bool containsAll = area.ContainsAll(Lazily());

        await containsAll.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAnyShouldReturnTrueForASequenceWithOneCellInside()
    {
        RectI area = new(0, 0, 10, 10);

        bool containsAny = area.ContainsAny(Lazily(new PointI(20, 20), new PointI(9, 9)));

        await containsAny.Should().BeTrue();
    }

    [Test]
    public async Task ContainsAnyShouldReturnFalseForASequenceOutside()
    {
        RectI area = new(0, 0, 10, 10);

        bool containsAny = area.ContainsAny(Lazily(new PointI(20, 20), new PointI(10, 5)));

        await containsAny.Should().BeFalse();
    }

    [Test]
    public async Task ContainsAnyShouldReturnFalseForAListOutside()
    {
        RectI area = new(0, 0, 10, 10);
        List<PointI> points = [new PointI(20, 20), new PointI(10, 5)];

        bool containsAny = area.ContainsAny(points);

        await containsAny.Should().BeFalse();
    }

    [Test]
    public async Task TryEncloseShouldGiveTheBoundsOfASequence()
    {
        RectI.TryEnclose(Lazily(new PointI(5, 5), new PointI(1, 9), new PointI(9, 1), new PointI(4, 4)), out RectI bounds);

        await bounds.Should().BeEqualTo(RectI.FromEdges(1, 1, 10, 10));
    }

    [Test]
    public async Task TryEncloseShouldGiveTheBoundsOfAList()
    {
        List<PointI> points = [new PointI(1, 1), new PointI(5, 5), new PointI(9, 3)];

        RectI.TryEnclose(points, out RectI bounds);

        await bounds.Should().BeEqualTo(RectI.FromEdges(1, 1, 10, 6));
    }

    [Test]
    public async Task TryEncloseShouldReturnFalseForAnEmptySequence()
    {
        bool found = RectI.TryEnclose(Lazily(), out _);

        await found.Should().BeFalse();
    }

    [Test]
    public async Task ContainsAllShouldThrowForANullSequence()
    {
        RectI area = new(0, 0, 10, 10);
        IEnumerable<PointI> points = null!;

        await Assert.That(() => area.ContainsAll(points))
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    public async Task ContainsAnyShouldThrowForANullSequence()
    {
        RectI area = new(0, 0, 10, 10);
        IEnumerable<PointI> points = null!;

        await Assert.That(() => area.ContainsAny(points))
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    public async Task TryEncloseShouldThrowForANullSequence()
    {
        IEnumerable<PointI> points = null!;

        await Assert.That(() => RectI.TryEnclose(points, out _))
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    public async Task SerializeShouldWriteOnlyThePositionAndTheSize()
    {
        string json = JsonSerializer.Serialize(new RectI(1, 2, 3, 4), RectIJsonContext.Default.RectI);

        await json.Should().BeEqualTo("""{"X":1,"Y":2,"Width":3,"Height":4}""");
    }

    [Test]
    public async Task DeserializeShouldGiveTheRectangleBack()
    {
        RectI rect = JsonSerializer.Deserialize("""{"X":1,"Y":2,"Width":3,"Height":4}""", RectIJsonContext.Default.RectI);

        await rect.Should().BeEqualTo(new RectI(1, 2, 3, 4));
    }

    private static IEnumerable<PointI> Lazily(params PointI[] points)
    {
        foreach (PointI point in points)
            yield return point;
    }

    [JsonSerializable(typeof(RectI))]
    private sealed partial class RectIJsonContext : JsonSerializerContext;
}
