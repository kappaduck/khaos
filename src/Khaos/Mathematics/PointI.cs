// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;

namespace KappaDuck.Khaos.Mathematics;

/// <summary>
/// A place in whole numbers, such as a cell of a grid or a pixel of an image.
/// </summary>
/// <remarks>
/// To go to the next cell, use <see cref="Offset(int, int)"/>.
/// </remarks>
/// <param name="x">How far it is to the right.</param>
/// <param name="y">How far it is down.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly struct PointI(int x, int y) :
    IAdditionOperators<PointI, Vector2, Point>,
    ISubtractionOperators<PointI, Vector2, Point>,
    ISubtractionOperators<PointI, PointI, Vector2>,
    IEqualityOperators<PointI, PointI, bool>,
    IEquatable<PointI>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// The point at (0, 0).
    /// </summary>
    public static PointI Zero { get; }

    /// <summary>
    /// How far the point is to the right.
    /// </summary>
    public int X { get; init; } = x;

    /// <summary>
    /// How far the point is down.
    /// </summary>
    public int Y { get; init; } = y;

    /// <summary>
    /// Turns a point in whole numbers into a <see cref="Point"/>.
    /// </summary>
    /// <param name="point">The point.</param>
    public static implicit operator Point(PointI point) => new(point.X, point.Y);

    /// <summary>
    /// Turns a point into the vector that goes to it from (0, 0).
    /// </summary>
    /// <param name="point">The point.</param>
    public static explicit operator Vector2(PointI point) => new(point.X, point.Y);

    /// <summary>
    /// Moves a point.
    /// </summary>
    /// <param name="point">The point.</param>
    /// <param name="displacement">How far to move it.</param>
    /// <returns>The new point.</returns>
    public static Point operator +(PointI point, Vector2 displacement) => new(point.X + displacement.X, point.Y + displacement.Y);

    /// <summary>
    /// Moves a point the other way.
    /// </summary>
    /// <param name="point">The point.</param>
    /// <param name="displacement">How far to move it.</param>
    /// <returns>The new point.</returns>
    public static Point operator -(PointI point, Vector2 displacement) => new(point.X - displacement.X, point.Y - displacement.Y);

    /// <summary>
    /// Gives the vector that goes from one point to another.
    /// </summary>
    /// <param name="to">The point to reach.</param>
    /// <param name="from">The point to start from.</param>
    /// <returns>The vector between the two.</returns>
    public static Vector2 operator -(PointI to, PointI from) => new((float)to.X - from.X, (float)to.Y - from.Y);

    /// <summary>
    /// Checks whether two points are the same.
    /// </summary>
    /// <param name="left">The first point.</param>
    /// <param name="right">The second point.</param>
    /// <returns><see langword="true"/> when they are the same.</returns>
    public static bool operator ==(PointI left, PointI right) => left.Equals(right);

    /// <summary>
    /// Checks whether two points are different.
    /// </summary>
    /// <param name="left">The first point.</param>
    /// <param name="right">The second point.</param>
    /// <returns><see langword="true"/> when they are different.</returns>
    public static bool operator !=(PointI left, PointI right) => !left.Equals(right);

    /// <summary>
    /// Gives the distance between two points.
    /// </summary>
    /// <param name="from">The first point.</param>
    /// <param name="to">The second point.</param>
    /// <returns>The distance.</returns>
    public static float Distance(PointI from, PointI to) => (to - from).Length();

    /// <summary>
    /// Gives the distance between two points, multiplied by itself.
    /// </summary>
    /// <remarks>
    /// It is exact, and faster than <see cref="Distance(PointI, PointI)"/>. To know whether something is close, compare
    /// it with a distance multiplied by itself.
    /// </remarks>
    /// <param name="from">The first point.</param>
    /// <param name="to">The second point.</param>
    /// <returns>The distance, multiplied by itself.</returns>
    public static long DistanceSquared(PointI from, PointI to)
    {
        long dx = (long)to.X - from.X;
        long dy = (long)to.Y - from.Y;

        return (dx * dx) + (dy * dy);
    }

    /// <summary>
    /// Keeps the cell inside of a rectangle. From outside, it goes to the nearest cell.
    /// </summary>
    /// <param name="bounds">The rectangle to stay in.</param>
    /// <returns>The cell, inside of the rectangle.</returns>
    /// <exception cref="ArgumentException"><paramref name="bounds"/> is empty.</exception>
    public PointI Clamp(RectI bounds)
    {
        if (bounds.IsEmpty)
            throw new ArgumentException("The bounds must not be empty.", nameof(bounds));

        return new(Math.Clamp(X, bounds.Left, bounds.Right - 1), Math.Clamp(Y, bounds.Top, bounds.Bottom - 1));
    }

    /// <summary>
    /// Splits the point into X and Y.
    /// </summary>
    /// <param name="x">How far it is to the right.</param>
    /// <param name="y">How far it is down.</param>
    public void Deconstruct(out int x, out int y) => (x, y) = (X, Y);

    /// <inheritdoc/>
    public bool Equals(PointI other) => X == other.X && Y == other.Y;

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is PointI other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(X, Y);

    /// <summary>
    /// Moves the point by whole numbers, such as to the next cell.
    /// </summary>
    /// <param name="dx">How far to move it to the right.</param>
    /// <param name="dy">How far to move it down.</param>
    /// <returns>The new point.</returns>
    public PointI Offset(int dx, int dy) => new(X + dx, Y + dy);

    /// <summary>
    /// Writes the point as <c>(x, y)</c>.
    /// </summary>
    /// <returns>The text.</returns>
    public override string ToString() => ToString(null, null);

    /// <inheritdoc/>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => GeometryFormatter.ToString(this, format, formatProvider);

    /// <inheritdoc/>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(destination, out charsWritten, [X, Y], format, provider);

    /// <inheritdoc/>
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(utf8Destination, out bytesWritten, [X, Y], format, provider);
}
