// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;

namespace KappaDuck.Khaos.Mathematics;

/// <summary>
/// A place, such as where a ball is.
/// </summary>
/// <remarks>
/// A move or a speed is a <see cref="Vector2"/>. A point plus a move is another point.
/// </remarks>
/// <param name="x">How far it is to the right.</param>
/// <param name="y">How far it is down.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly struct Point(float x, float y) :
    IAdditionOperators<Point, Vector2, Point>,
    ISubtractionOperators<Point, Vector2, Point>,
    ISubtractionOperators<Point, Point, Vector2>,
    IEqualityOperators<Point, Point, bool>,
    IEquatable<Point>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// The point at (0, 0), the top-left corner of the game.
    /// </summary>
    public static Point Zero { get; }

    /// <summary>
    /// How far the point is to the right.
    /// </summary>
    public float X { get; init; } = x;

    /// <summary>
    /// How far the point is down.
    /// </summary>
    public float Y { get; init; } = y;

    /// <summary>
    /// Turns a point into the vector that goes to it from (0, 0).
    /// </summary>
    /// <param name="point">The point.</param>
    public static explicit operator Vector2(Point point) => new(point.X, point.Y);

    /// <summary>
    /// Turns a vector into the point that it reaches from (0, 0).
    /// </summary>
    /// <param name="vector">The vector.</param>
    public static explicit operator Point(Vector2 vector) => new(vector.X, vector.Y);

    /// <summary>
    /// Moves a point.
    /// </summary>
    /// <param name="point">The point.</param>
    /// <param name="displacement">How far to move it.</param>
    /// <returns>The new point.</returns>
    public static Point operator +(Point point, Vector2 displacement) => new(point.X + displacement.X, point.Y + displacement.Y);

    /// <summary>
    /// Moves a point the other way.
    /// </summary>
    /// <param name="point">The point.</param>
    /// <param name="displacement">How far to move it.</param>
    /// <returns>The new point.</returns>
    public static Point operator -(Point point, Vector2 displacement) => new(point.X - displacement.X, point.Y - displacement.Y);

    /// <summary>
    /// Gives the vector that goes from one point to another.
    /// </summary>
    /// <param name="to">The point to reach.</param>
    /// <param name="from">The point to start from.</param>
    /// <returns>The vector between the two.</returns>
    public static Vector2 operator -(Point to, Point from) => new(to.X - from.X, to.Y - from.Y);

    /// <summary>
    /// Checks whether two points are exactly the same.
    /// </summary>
    /// <remarks>
    /// After some math, two values are rarely exactly the same. Use <see cref="IsApproximately(Point, float)"/> for
    /// them.
    /// </remarks>
    /// <param name="left">The first point.</param>
    /// <param name="right">The second point.</param>
    /// <returns><see langword="true"/> when they are the same.</returns>
    public static bool operator ==(Point left, Point right) => left.Equals(right);

    /// <summary>
    /// Checks whether two points are different.
    /// </summary>
    /// <param name="left">The first point.</param>
    /// <param name="right">The second point.</param>
    /// <returns><see langword="true"/> when they are different.</returns>
    public static bool operator !=(Point left, Point right) => !left.Equals(right);

    /// <summary>
    /// Gives the distance between two points.
    /// </summary>
    /// <param name="from">The first point.</param>
    /// <param name="to">The second point.</param>
    /// <returns>The distance.</returns>
    public static float Distance(Point from, Point to) => (to - from).Length();

    /// <summary>
    /// Gives the distance between two points, multiplied by itself.
    /// </summary>
    /// <remarks>
    /// It is faster than <see cref="Distance(Point, Point)"/>. To know whether something is close, compare it with a
    /// distance multiplied by itself.
    /// </remarks>
    /// <param name="from">The first point.</param>
    /// <param name="to">The second point.</param>
    /// <returns>The distance, multiplied by itself.</returns>
    public static float DistanceSquared(Point from, Point to) => (to - from).LengthSquared();

    /// <summary>
    /// Goes from one point to another.
    /// </summary>
    /// <remarks>
    /// Below 0 or above 1, it goes past them.
    /// </remarks>
    /// <param name="from">The first point.</param>
    /// <param name="to">The second point.</param>
    /// <param name="amount">
    /// How far to go, from 0 at the first point to 1 at the second one. The middle is at 0.5.
    /// </param>
    /// <returns>The point between the two.</returns>
    public static Point Lerp(Point from, Point to, float amount) => from + ((to - from) * amount);

    /// <summary>
    /// Rounds the point up to whole numbers.
    /// </summary>
    /// <returns>The rounded point.</returns>
    public PointI Ceiling() => new((int)MathF.Ceiling(X), (int)MathF.Ceiling(Y));

    /// <summary>
    /// Keeps the point inside of a rectangle. From outside, it goes to the nearest edge.
    /// </summary>
    /// <param name="bounds">The rectangle to stay in.</param>
    /// <returns>The point, inside of the rectangle.</returns>
    /// <exception cref="ArgumentException"><paramref name="bounds"/> is empty.</exception>
    public Point Clamp(Rect bounds)
    {
        if (bounds.IsEmpty)
            throw new ArgumentException("The bounds must not be empty.", nameof(bounds));

        return new(Math.Clamp(X, bounds.Left, bounds.Right), Math.Clamp(Y, bounds.Top, bounds.Bottom));
    }

    /// <summary>
    /// Splits the point into X and Y.
    /// </summary>
    /// <param name="x">How far it is to the right.</param>
    /// <param name="y">How far it is down.</param>
    public void Deconstruct(out float x, out float y) => (x, y) = (X, Y);

    /// <inheritdoc/>
    /// <remarks>
    /// The comparison is exact. To compare computed values with a tolerance, use
    /// <see cref="IsApproximately(Point, float)"/>.
    /// </remarks>
    public bool Equals(Point other) => X.Equals(other.X) && Y.Equals(other.Y);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Point other && Equals(other);

    /// <summary>
    /// Rounds the point down to whole numbers.
    /// </summary>
    /// <returns>The rounded point.</returns>
    public PointI Floor() => new((int)MathF.Floor(X), (int)MathF.Floor(Y));

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(X, Y);

    /// <summary>
    /// Checks whether two points are almost at the same place.
    /// </summary>
    /// <param name="other">The other point.</param>
    /// <param name="tolerance">How far apart they can be, on X and on Y.</param>
    /// <returns><see langword="true"/> when they are close enough.</returns>
    public bool IsApproximately(Point other, float tolerance)
        => MathF.Abs(X - other.X) <= tolerance && MathF.Abs(Y - other.Y) <= tolerance;

    /// <summary>
    /// Moves toward another point, without going past it.
    /// </summary>
    /// <remarks>
    /// Call it at each step, such as for an enemy that follows the player. A negative distance moves away.
    /// </remarks>
    /// <param name="target">The point to reach.</param>
    /// <param name="maxDistance">The most to move this time.</param>
    /// <returns>The new point.</returns>
    public Point MoveTowards(Point target, float maxDistance) => (Point)((Vector2)this).MoveTowards((Vector2)target, maxDistance);

    /// <summary>
    /// Rounds the point to the nearest whole numbers.
    /// </summary>
    /// <remarks>
    /// A half goes away from 0, so 0.5 gives 1 and 2.5 gives 3.
    /// </remarks>
    /// <returns>The rounded point.</returns>
    public PointI Round()
        => new((int)MathF.Round(X, MidpointRounding.AwayFromZero), (int)MathF.Round(Y, MidpointRounding.AwayFromZero));

    /// <summary>
    /// Writes the point as <c>(x, y)</c>.
    /// </summary>
    /// <returns>The text.</returns>
    public override string ToString() => ToString(null, null);

    /// <inheritdoc/>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => GeometryFormatter.ToString(this, format, formatProvider);

    /// <summary>
    /// Drops what comes after the decimal point of each number.
    /// </summary>
    /// <returns>The point in whole numbers.</returns>
    public PointI Truncate() => new((int)X, (int)Y);

    /// <inheritdoc/>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(destination, out charsWritten, [X, Y], format, provider);

    /// <inheritdoc/>
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(utf8Destination, out bytesWritten, [X, Y], format, provider);
}
