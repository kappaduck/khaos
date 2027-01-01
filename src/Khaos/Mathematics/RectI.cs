// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;
using System.Text.Json.Serialization;

namespace KappaDuck.Khaos.Mathematics;

/// <summary>
/// A rectangle in whole numbers, such as a part of an image or of a grid.
/// </summary>
/// <param name="x">Where the left side is.</param>
/// <param name="y">Where the top is.</param>
/// <param name="width">The width.</param>
/// <param name="height">The height.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly struct RectI(int x, int y, int width, int height) :
    IEqualityOperators<RectI, RectI, bool>,
    IEquatable<RectI>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// Creates a rectangle from its top-left corner and its size.
    /// </summary>
    /// <param name="position">The top-left corner.</param>
    /// <param name="size">The size.</param>
    public RectI(PointI position, SizeI size) : this(position.X, position.Y, size.Width, size.Height)
    {
    }

    /// <summary>
    /// A rectangle at (0, 0), with a size of 0.
    /// </summary>
    public static RectI Zero { get; }

    /// <summary>
    /// Where the left side is.
    /// </summary>
    public int X { get; init; } = x;

    /// <summary>
    /// Where the top is.
    /// </summary>
    public int Y { get; init; } = y;

    /// <summary>
    /// The width.
    /// </summary>
    public int Width { get; init; } = width;

    /// <summary>
    /// The height.
    /// </summary>
    public int Height { get; init; } = height;

    /// <summary>
    /// How many cells are inside.
    /// </summary>
    [JsonIgnore]
    public long Area => (long)Width * Height;

    /// <summary>
    /// Where the bottom is, the first row outside.
    /// </summary>
    [JsonIgnore]
    public int Bottom => Y + Height;

    /// <summary>
    /// Every cell inside, row by row from the top-left one.
    /// </summary>
    /// <remarks>
    /// A rectangle of 10 × 10 at (0, 0) has the cells from 0 to 9, so (10, 0) is outside.
    /// </remarks>
    [JsonIgnore]
    public CellEnumerator Cells => new(this);

    /// <summary>
    /// The center, which can be between two cells.
    /// </summary>
    [JsonIgnore]
    public Point Center => new(X + (Width * 0.5f), Y + (Height * 0.5f));

    /// <summary>
    /// Whether the width or the height is 0 or negative.
    /// </summary>
    [JsonIgnore]
    public bool IsEmpty => Width <= 0 || Height <= 0;

    /// <summary>
    /// Where the left side is, the same as <see cref="X"/>.
    /// </summary>
    [JsonIgnore]
    public int Left => X;

    /// <summary>
    /// The top-left corner.
    /// </summary>
    [JsonIgnore]
    public PointI Position => new(X, Y);

    /// <summary>
    /// Where the right side is, the first column outside.
    /// </summary>
    [JsonIgnore]
    public int Right => X + Width;

    /// <summary>
    /// The size.
    /// </summary>
    [JsonIgnore]
    public SizeI Size => new(Width, Height);

    /// <summary>
    /// Where the top is, the same as <see cref="Y"/>.
    /// </summary>
    [JsonIgnore]
    public int Top => Y;

    /// <summary>
    /// Turns a rectangle in whole numbers into a <see cref="Rect"/>.
    /// </summary>
    /// <param name="rect">The rectangle.</param>
    public static implicit operator Rect(RectI rect) => new(rect.X, rect.Y, rect.Width, rect.Height);

    /// <summary>
    /// Checks whether two rectangles are the same.
    /// </summary>
    /// <param name="left">The first rectangle.</param>
    /// <param name="right">The second rectangle.</param>
    /// <returns><see langword="true"/> when they are the same.</returns>
    public static bool operator ==(RectI left, RectI right) => left.Equals(right);

    /// <summary>
    /// Checks whether two rectangles are different.
    /// </summary>
    /// <param name="left">The first rectangle.</param>
    /// <param name="right">The second rectangle.</param>
    /// <returns><see langword="true"/> when they are different.</returns>
    public static bool operator !=(RectI left, RectI right) => !left.Equals(right);

    /// <summary>
    /// Creates a rectangle from its four sides.
    /// </summary>
    /// <param name="left">Where the left side is.</param>
    /// <param name="top">Where the top is.</param>
    /// <param name="right">Where the right side is, the first column outside.</param>
    /// <param name="bottom">Where the bottom is, the first row outside.</param>
    /// <returns>The rectangle.</returns>
    public static RectI FromEdges(int left, int top, int right, int bottom) => new(left, top, right - left, bottom - top);

    /// <summary>
    /// Finds the smallest rectangle around several cells.
    /// </summary>
    /// <param name="points">The cells.</param>
    /// <param name="bounds">The rectangle, or <see cref="Zero"/> when there is no cell.</param>
    /// <returns><see langword="true"/> when there is at least one cell.</returns>
    public static bool TryEnclose(ReadOnlySpan<PointI> points, out RectI bounds)
    {
        if (points.IsEmpty)
        {
            bounds = Zero;
            return false;
        }

        int left = points[0].X;
        int top = points[0].Y;
        int right = left;
        int bottom = top;

        foreach (PointI point in points[1..])
        {
            left = Math.Min(left, point.X);
            top = Math.Min(top, point.Y);
            right = Math.Max(right, point.X);
            bottom = Math.Max(bottom, point.Y);
        }

        bounds = FromEdges(left, top, right + 1, bottom + 1);
        return true;
    }

    /// <summary>
    /// Finds the smallest rectangle around several cells.
    /// </summary>
    /// <param name="points">The cells.</param>
    /// <param name="bounds">The rectangle, or <see cref="Zero"/> when there is no cell.</param>
    /// <returns><see langword="true"/> when there is at least one cell.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="points"/> is <see langword="null"/>.</exception>
    public static bool TryEnclose(IEnumerable<PointI> points, out RectI bounds)
    {
        ArgumentNullException.ThrowIfNull(points);

        if (Sequence.TryGetSpan(points, out ReadOnlySpan<PointI> span))
            return TryEnclose(span, out bounds);

        using IEnumerator<PointI> enumerator = points.GetEnumerator();

        if (!enumerator.MoveNext())
        {
            bounds = Zero;
            return false;
        }

        bounds = new RectI(enumerator.Current.X, enumerator.Current.Y, 1, 1);

        while (enumerator.MoveNext())
            bounds = Union(bounds, enumerator.Current);

        return true;
    }

    /// <summary>
    /// Finds the part that two rectangles share.
    /// </summary>
    /// <remarks>
    /// Rectangles that only touch share nothing.
    /// </remarks>
    /// <param name="left">The first rectangle.</param>
    /// <param name="right">The second rectangle.</param>
    /// <param name="intersection">The part that they share, or <see cref="Zero"/> when there is none.</param>
    /// <returns><see langword="true"/> when they share a part.</returns>
    public static bool TryIntersect(RectI left, RectI right, out RectI intersection)
    {
        RectI result = FromEdges(
            Math.Max(left.Left, right.Left),
            Math.Max(left.Top, right.Top),
            Math.Min(left.Right, right.Right),
            Math.Min(left.Bottom, right.Bottom));

        intersection = result.IsEmpty ? Zero : result;
        return !result.IsEmpty;
    }

    /// <summary>
    /// Gives the smallest rectangle around two others.
    /// </summary>
    /// <remarks>
    /// An empty rectangle does not count.
    /// </remarks>
    /// <param name="left">The first rectangle.</param>
    /// <param name="right">The second rectangle.</param>
    /// <returns>The rectangle around the two.</returns>
    public static RectI Union(RectI left, RectI right)
    {
        if (left.IsEmpty)
            return right.IsEmpty ? Zero : right;

        if (right.IsEmpty)
            return left;

        return FromEdges(
            Math.Min(left.Left, right.Left),
            Math.Min(left.Top, right.Top),
            Math.Max(left.Right, right.Right),
            Math.Max(left.Bottom, right.Bottom));
    }

    /// <summary>
    /// Gives the smallest rectangle around a rectangle and a cell.
    /// </summary>
    /// <remarks>
    /// An empty rectangle does not count.
    /// </remarks>
    /// <param name="rect">The rectangle.</param>
    /// <param name="point">The cell.</param>
    /// <returns>The rectangle around the two.</returns>
    public static RectI Union(RectI rect, PointI point) => Union(rect, new RectI(point.X, point.Y, 1, 1));

    /// <summary>
    /// Checks whether a cell is inside of the rectangle.
    /// </summary>
    /// <remarks>
    /// The right side and the bottom are outside.
    /// </remarks>
    /// <param name="point">The cell.</param>
    /// <returns><see langword="true"/> when it is inside.</returns>
    public bool Contains(PointI point) => point.X >= X && point.X < Right && point.Y >= Y && point.Y < Bottom;

    /// <summary>
    /// Checks whether another rectangle is completely inside of this one.
    /// </summary>
    /// <param name="other">The other rectangle.</param>
    /// <returns><see langword="true"/> when it is inside, and none of the two is empty.</returns>
    public bool Contains(RectI other)
    {
        return !IsEmpty && !other.IsEmpty
            && other.Left >= Left && other.Right <= Right
            && other.Top >= Top && other.Bottom <= Bottom;
    }

    /// <summary>
    /// Checks whether all the cells are inside of the rectangle.
    /// </summary>
    /// <param name="points">The cells.</param>
    /// <returns><see langword="true"/> when all of them are inside, or when there is none.</returns>
    public bool ContainsAll(ReadOnlySpan<PointI> points)
    {
        foreach (PointI point in points)
        {
            if (!Contains(point))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Checks whether all the cells are inside of the rectangle.
    /// </summary>
    /// <param name="points">The cells.</param>
    /// <returns><see langword="true"/> when all of them are inside, or when there is none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="points"/> is <see langword="null"/>.</exception>
    public bool ContainsAll(IEnumerable<PointI> points)
    {
        ArgumentNullException.ThrowIfNull(points);

        if (Sequence.TryGetSpan(points, out ReadOnlySpan<PointI> span))
            return ContainsAll(span);

        foreach (PointI point in points)
        {
            if (!Contains(point))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Checks whether at least one of the cells is inside of the rectangle.
    /// </summary>
    /// <param name="points">The cells.</param>
    /// <returns><see langword="true"/> when at least one of them is inside.</returns>
    public bool ContainsAny(ReadOnlySpan<PointI> points)
    {
        foreach (PointI point in points)
        {
            if (Contains(point))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Checks whether at least one of the cells is inside of the rectangle.
    /// </summary>
    /// <param name="points">The cells.</param>
    /// <returns><see langword="true"/> when at least one of them is inside.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="points"/> is <see langword="null"/>.</exception>
    public bool ContainsAny(IEnumerable<PointI> points)
    {
        ArgumentNullException.ThrowIfNull(points);

        if (Sequence.TryGetSpan(points, out ReadOnlySpan<PointI> span))
            return ContainsAny(span);

        foreach (PointI point in points)
        {
            if (Contains(point))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Splits the rectangle into its place and its size.
    /// </summary>
    /// <param name="x">Where the left side is.</param>
    /// <param name="y">Where the top is.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    public void Deconstruct(out int x, out int y, out int width, out int height)
    {
        x = X;
        y = Y;
        width = Width;
        height = Height;
    }

    /// <inheritdoc/>
    public bool Equals(RectI other) => X == other.X && Y == other.Y && Width == other.Width && Height == other.Height;

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is RectI other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(X, Y, Width, Height);

    /// <summary>
    /// Makes the rectangle larger on every side, around the same center.
    /// </summary>
    /// <param name="amount">
    /// How many cells to move each side. A negative number makes it smaller, down to a size of 0.
    /// </param>
    /// <returns>The new rectangle.</returns>
    public RectI Grow(int amount)
    {
        if (IsEmpty)
            return this;

        (int x, int width) = GrowAxis(X, Width, amount);
        (int y, int height) = GrowAxis(Y, Height, amount);

        return new(x, y, width, height);
    }

    /// <summary>
    /// Checks whether two rectangles overlap.
    /// </summary>
    /// <remarks>
    /// Rectangles that only touch do not overlap.
    /// </remarks>
    /// <param name="other">The other rectangle.</param>
    /// <returns><see langword="true"/> when they overlap.</returns>
    public bool Intersects(RectI other)
    {
        return Math.Min(Right, other.Right) > Math.Max(Left, other.Left)
            && Math.Min(Bottom, other.Bottom) > Math.Max(Top, other.Top);
    }

    /// <summary>
    /// Moves the rectangle by whole numbers.
    /// </summary>
    /// <param name="dx">How far to move it to the right.</param>
    /// <param name="dy">How far to move it down.</param>
    /// <returns>The new rectangle.</returns>
    public RectI Offset(int dx, int dy) => new(X + dx, Y + dy, Width, Height);

    /// <summary>
    /// Writes the rectangle as <c>(x, y, width, height)</c>.
    /// </summary>
    /// <returns>The text.</returns>
    public override string ToString() => ToString(null, null);

    /// <inheritdoc/>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => GeometryFormatter.ToString(this, format, formatProvider);

    /// <inheritdoc/>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(destination, out charsWritten, [X, Y, Width, Height], format, provider);

    /// <inheritdoc/>
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(utf8Destination, out bytesWritten, [X, Y, Width, Height], format, provider);

    private static (int Start, int Length) GrowAxis(int start, int length, int amount)
    {
        long grown = length + (2L * amount);
        return grown > 0L ? (start - amount, (int)grown) : (start + (length / 2), 0);
    }
}
