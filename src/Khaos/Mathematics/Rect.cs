// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;
using System.Text.Json.Serialization;

namespace KappaDuck.Khaos.Mathematics;

/// <summary>
/// A rectangle, with its top-left corner and its size.
/// </summary>
/// <param name="x">Where the left side is.</param>
/// <param name="y">Where the top is.</param>
/// <param name="width">The width.</param>
/// <param name="height">The height.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly struct Rect(float x, float y, float width, float height) :
    IEqualityOperators<Rect, Rect, bool>,
    IEquatable<Rect>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// Creates a rectangle from its top-left corner and its size.
    /// </summary>
    /// <param name="position">The top-left corner.</param>
    /// <param name="size">The size.</param>
    public Rect(Point position, Size size) : this(position.X, position.Y, size.Width, size.Height)
    {
    }

    /// <summary>
    /// A rectangle at (0, 0), with a size of 0.
    /// </summary>
    public static Rect Zero { get; }

    /// <summary>
    /// Where the left side is.
    /// </summary>
    public float X { get; init; } = x;

    /// <summary>
    /// Where the top is.
    /// </summary>
    public float Y { get; init; } = y;

    /// <summary>
    /// The width.
    /// </summary>
    public float Width { get; init; } = width;

    /// <summary>
    /// The height.
    /// </summary>
    public float Height { get; init; } = height;

    /// <summary>
    /// The width multiplied by the height.
    /// </summary>
    [JsonIgnore]
    public float Area => Width * Height;

    /// <summary>
    /// Where the bottom is.
    /// </summary>
    [JsonIgnore]
    public float Bottom => Y + Height;

    /// <summary>
    /// The bottom-left corner.
    /// </summary>
    [JsonIgnore]
    public Point BottomLeft => new(Left, Bottom);

    /// <summary>
    /// The bottom-right corner.
    /// </summary>
    [JsonIgnore]
    public Point BottomRight => new(Right, Bottom);

    /// <summary>
    /// The center.
    /// </summary>
    [JsonIgnore]
    public Point Center => new(X + (Width * 0.5f), Y + (Height * 0.5f));

    /// <summary>
    /// Whether the width or the height is negative or not a number.
    /// </summary>
    /// <remarks>
    /// A width of 0 is not empty here, but it is in a <see cref="RectI"/>.
    /// </remarks>
    [JsonIgnore]
    public bool IsEmpty => Width < 0f || Height < 0f || float.IsNaN(Width) || float.IsNaN(Height);

    /// <summary>
    /// Where the left side is, the same as <see cref="X"/>.
    /// </summary>
    [JsonIgnore]
    public float Left => X;

    /// <summary>
    /// The top-left corner.
    /// </summary>
    [JsonIgnore]
    public Point Position => new(X, Y);

    /// <summary>
    /// Where the right side is.
    /// </summary>
    [JsonIgnore]
    public float Right => X + Width;

    /// <summary>
    /// The size.
    /// </summary>
    [JsonIgnore]
    public Size Size => new(Width, Height);

    /// <summary>
    /// Where the top is, the same as <see cref="Y"/>.
    /// </summary>
    [JsonIgnore]
    public float Top => Y;

    /// <summary>
    /// The top-left corner.
    /// </summary>
    [JsonIgnore]
    public Point TopLeft => new(Left, Top);

    /// <summary>
    /// The top-right corner.
    /// </summary>
    [JsonIgnore]
    public Point TopRight => new(Right, Top);

    /// <summary>
    /// Checks whether two rectangles are exactly the same.
    /// </summary>
    /// <remarks>
    /// After some math, two values are rarely exactly the same. Use <see cref="IsApproximately(Rect, float)"/> for
    /// them.
    /// </remarks>
    /// <param name="left">The first rectangle.</param>
    /// <param name="right">The second rectangle.</param>
    /// <returns><see langword="true"/> when they are the same.</returns>
    public static bool operator ==(Rect left, Rect right) => left.Equals(right);

    /// <summary>
    /// Checks whether two rectangles are different.
    /// </summary>
    /// <param name="left">The first rectangle.</param>
    /// <param name="right">The second rectangle.</param>
    /// <returns><see langword="true"/> when they are different.</returns>
    public static bool operator !=(Rect left, Rect right) => !left.Equals(right);

    /// <summary>
    /// Creates a rectangle from its four sides.
    /// </summary>
    /// <param name="left">Where the left side is.</param>
    /// <param name="top">Where the top is.</param>
    /// <param name="right">Where the right side is.</param>
    /// <param name="bottom">Where the bottom is.</param>
    /// <returns>The rectangle.</returns>
    public static Rect FromEdges(float left, float top, float right, float bottom) => new(left, top, right - left, bottom - top);

    /// <summary>
    /// Finds the smallest rectangle around several points.
    /// </summary>
    /// <param name="points">The points.</param>
    /// <param name="bounds">The rectangle, or <see cref="Zero"/> when there is no point.</param>
    /// <returns><see langword="true"/> when there is at least one point.</returns>
    public static bool TryEnclose(ReadOnlySpan<Point> points, out Rect bounds)
    {
        if (points.IsEmpty)
        {
            bounds = Zero;
            return false;
        }

        float left = points[0].X;
        float top = points[0].Y;
        float right = left;
        float bottom = top;

        foreach (Point point in points[1..])
        {
            left = MathF.Min(left, point.X);
            top = MathF.Min(top, point.Y);
            right = MathF.Max(right, point.X);
            bottom = MathF.Max(bottom, point.Y);
        }

        bounds = FromEdges(left, top, right, bottom);
        return true;
    }

    /// <summary>
    /// Finds the smallest rectangle around several points.
    /// </summary>
    /// <param name="points">The points.</param>
    /// <param name="bounds">The rectangle, or <see cref="Zero"/> when there is no point.</param>
    /// <returns><see langword="true"/> when there is at least one point.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="points"/> is <see langword="null"/>.</exception>
    public static bool TryEnclose(IEnumerable<Point> points, out Rect bounds)
    {
        ArgumentNullException.ThrowIfNull(points);

        if (Sequence.TryGetSpan(points, out ReadOnlySpan<Point> span))
            return TryEnclose(span, out bounds);

        using IEnumerator<Point> enumerator = points.GetEnumerator();

        if (!enumerator.MoveNext())
        {
            bounds = Zero;
            return false;
        }

        bounds = new Rect(enumerator.Current, Size.Zero);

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
    public static bool TryIntersect(Rect left, Rect right, out Rect intersection)
    {
        Rect result = FromEdges(
            MathF.Max(left.Left, right.Left),
            MathF.Max(left.Top, right.Top),
            MathF.Min(left.Right, right.Right),
            MathF.Min(left.Bottom, right.Bottom));

        bool overlaps = result.Width > 0f && result.Height > 0f;

        intersection = overlaps ? result : Zero;
        return overlaps;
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
    public static Rect Union(Rect left, Rect right)
    {
        if (left.IsEmpty)
            return right;

        if (right.IsEmpty)
            return left;

        return FromEdges(
            MathF.Min(left.Left, right.Left),
            MathF.Min(left.Top, right.Top),
            MathF.Max(left.Right, right.Right),
            MathF.Max(left.Bottom, right.Bottom));
    }

    /// <summary>
    /// Gives the smallest rectangle around a rectangle and a point.
    /// </summary>
    /// <remarks>
    /// An empty rectangle does not count.
    /// </remarks>
    /// <param name="rect">The rectangle.</param>
    /// <param name="point">The point.</param>
    /// <returns>The rectangle around the two.</returns>
    public static Rect Union(Rect rect, Point point)
    {
        if (rect.IsEmpty)
            return new Rect(point, Size.Zero);

        return FromEdges(
            MathF.Min(rect.Left, point.X),
            MathF.Min(rect.Top, point.Y),
            MathF.Max(rect.Right, point.X),
            MathF.Max(rect.Bottom, point.Y));
    }

    /// <summary>
    /// Checks whether a point is inside of the rectangle.
    /// </summary>
    /// <remarks>
    /// The right side and the bottom are outside.
    /// </remarks>
    /// <param name="point">The point.</param>
    /// <returns><see langword="true"/> when it is inside.</returns>
    public bool Contains(Point point) => point.X >= X && point.X < Right && point.Y >= Y && point.Y < Bottom;

    /// <summary>
    /// Checks whether another rectangle is completely inside of this one.
    /// </summary>
    /// <param name="other">The other rectangle.</param>
    /// <returns><see langword="true"/> when it is inside, and none of the two is empty.</returns>
    public bool Contains(Rect other)
    {
        return !IsEmpty && !other.IsEmpty
            && other.Left >= Left && other.Right <= Right
            && other.Top >= Top && other.Bottom <= Bottom;
    }

    /// <summary>
    /// Checks whether all the points are inside of the rectangle.
    /// </summary>
    /// <param name="points">The points.</param>
    /// <returns><see langword="true"/> when all of them are inside, or when there is none.</returns>
    public bool ContainsAll(ReadOnlySpan<Point> points)
    {
        foreach (Point point in points)
        {
            if (!Contains(point))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Checks whether all the points are inside of the rectangle.
    /// </summary>
    /// <param name="points">The points.</param>
    /// <returns><see langword="true"/> when all of them are inside, or when there is none.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="points"/> is <see langword="null"/>.</exception>
    public bool ContainsAll(IEnumerable<Point> points)
    {
        ArgumentNullException.ThrowIfNull(points);

        if (Sequence.TryGetSpan(points, out ReadOnlySpan<Point> span))
            return ContainsAll(span);

        foreach (Point point in points)
        {
            if (!Contains(point))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Checks whether at least one of the points is inside of the rectangle.
    /// </summary>
    /// <param name="points">The points.</param>
    /// <returns><see langword="true"/> when at least one of them is inside.</returns>
    public bool ContainsAny(ReadOnlySpan<Point> points)
    {
        foreach (Point point in points)
        {
            if (Contains(point))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Checks whether at least one of the points is inside of the rectangle.
    /// </summary>
    /// <param name="points">The points.</param>
    /// <returns><see langword="true"/> when at least one of them is inside.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="points"/> is <see langword="null"/>.</exception>
    public bool ContainsAny(IEnumerable<Point> points)
    {
        ArgumentNullException.ThrowIfNull(points);

        if (Sequence.TryGetSpan(points, out ReadOnlySpan<Point> span))
            return ContainsAny(span);

        foreach (Point point in points)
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
    public void Deconstruct(out float x, out float y, out float width, out float height)
    {
        x = X;
        y = Y;
        width = Width;
        height = Height;
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The comparison is exact. To compare computed values with a tolerance, use
    /// <see cref="IsApproximately(Rect, float)"/>.
    /// </remarks>
    public bool Equals(Rect other)
        => X.Equals(other.X) && Y.Equals(other.Y) && Width.Equals(other.Width) && Height.Equals(other.Height);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Rect other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(X, Y, Width, Height);

    /// <summary>
    /// Makes the rectangle larger on every side, around the same center.
    /// </summary>
    /// <param name="amount">How far to move each side. A negative number makes it smaller, down to a size of 0.</param>
    /// <returns>The new rectangle.</returns>
    public Rect Grow(float amount)
    {
        if (IsEmpty)
            return this;

        float horizontal = MathF.Max(amount, Width * -0.5f);
        float vertical = MathF.Max(amount, Height * -0.5f);

        return new(X - horizontal, Y - vertical, Width + (2f * horizontal), Height + (2f * vertical));
    }

    /// <summary>
    /// Checks whether two rectangles overlap.
    /// </summary>
    /// <remarks>
    /// Rectangles that only touch do not overlap.
    /// </remarks>
    /// <param name="other">The other rectangle.</param>
    /// <returns><see langword="true"/> when they overlap.</returns>
    public bool Intersects(Rect other)
    {
        return Left < other.Right && other.Left < Right
            && Top < other.Bottom && other.Top < Bottom
            && Left < Right && Top < Bottom
            && other.Left < other.Right && other.Top < other.Bottom;
    }

    /// <summary>
    /// Checks whether the rectangle and a circle overlap.
    /// </summary>
    /// <remarks>
    /// When they only touch, they do not overlap.
    /// </remarks>
    /// <param name="circle">The circle.</param>
    /// <returns><see langword="true"/> when they overlap.</returns>
    public bool Intersects(Circle circle) => circle.Intersects(this);

    /// <summary>
    /// Checks whether two rectangles are almost the same.
    /// </summary>
    /// <param name="other">The other rectangle.</param>
    /// <param name="tolerance">How far apart they can be, on X, Y, the width and the height.</param>
    /// <returns><see langword="true"/> when they are close enough.</returns>
    public bool IsApproximately(Rect other, float tolerance)
    {
        return MathF.Abs(X - other.X) <= tolerance
            && MathF.Abs(Y - other.Y) <= tolerance
            && MathF.Abs(Width - other.Width) <= tolerance
            && MathF.Abs(Height - other.Height) <= tolerance;
    }

    /// <summary>
    /// Moves the rectangle.
    /// </summary>
    /// <param name="displacement">How far to move it.</param>
    /// <returns>The new rectangle.</returns>
    public Rect Offset(Vector2 displacement) => new(X + displacement.X, Y + displacement.Y, Width, Height);

    /// <summary>
    /// Rounds each side to the nearest whole number.
    /// </summary>
    /// <remarks>
    /// Two rectangles that share a side still share it after.
    /// </remarks>
    /// <returns>The rounded rectangle.</returns>
    public RectI Round()
    {
        return RectI.FromEdges(
            RoundToInt(Left),
            RoundToInt(Top),
            RoundToInt(Right),
            RoundToInt(Bottom));

        static int RoundToInt(float value) => (int)MathF.Round(value, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Gives the smallest rectangle in whole numbers that covers this one.
    /// </summary>
    /// <returns>The rounded rectangle.</returns>
    public RectI RoundOut()
    {
        return RectI.FromEdges(
            (int)MathF.Floor(Left),
            (int)MathF.Floor(Top),
            (int)MathF.Ceiling(Right),
            (int)MathF.Ceiling(Bottom));
    }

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
}
