// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;
using System.Text.Json.Serialization;

namespace KappaDuck.Khaos.Mathematics;

/// <summary>
/// A circle, with its center and its radius.
/// </summary>
/// <param name="center">The center.</param>
/// <param name="radius">The radius.</param>
public readonly struct Circle(Point center, float radius) :
    IEqualityOperators<Circle, Circle, bool>,
    IEquatable<Circle>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// The smallest rectangle around the circle.
    /// </summary>
    [JsonIgnore]
    public Rect Bounds => new(Center.X - Radius, Center.Y - Radius, Radius * 2f, Radius * 2f);

    /// <summary>
    /// The center.
    /// </summary>
    public Point Center { get; init; } = center;

    /// <summary>
    /// The radius.
    /// </summary>
    public float Radius { get; init; } = radius;

    /// <summary>
    /// Checks whether two circles are the same.
    /// </summary>
    /// <param name="left">The first circle.</param>
    /// <param name="right">The second circle.</param>
    /// <returns><see langword="true"/> when they are the same.</returns>
    public static bool operator ==(Circle left, Circle right) => left.Equals(right);

    /// <summary>
    /// Checks whether two circles are different.
    /// </summary>
    /// <param name="left">The first circle.</param>
    /// <param name="right">The second circle.</param>
    /// <returns><see langword="true"/> when they are different.</returns>
    public static bool operator !=(Circle left, Circle right) => !left.Equals(right);

    /// <summary>
    /// Checks whether a point is inside of the circle.
    /// </summary>
    /// <remarks>
    /// A point on the edge is outside.
    /// </remarks>
    /// <param name="point">The point.</param>
    /// <returns><see langword="true"/> when it is inside.</returns>
    public bool Contains(Point point) => Radius > 0f && Point.DistanceSquared(Center, point) < Radius * Radius;

    /// <inheritdoc/>
    /// <remarks>
    /// The comparison is exact.
    /// </remarks>
    public bool Equals(Circle other) => Center.Equals(other.Center) && Radius.Equals(other.Radius);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Circle other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Center, Radius);

    /// <summary>
    /// Checks whether two circles overlap.
    /// </summary>
    /// <remarks>
    /// Circles that only touch do not overlap.
    /// </remarks>
    /// <param name="other">The other circle.</param>
    /// <returns><see langword="true"/> when they overlap.</returns>
    public bool Intersects(Circle other)
    {
        float reach = Radius + other.Radius;

        return Radius > 0f && other.Radius > 0f && Point.DistanceSquared(Center, other.Center) < reach * reach;
    }

    /// <summary>
    /// Checks whether the circle and a rectangle overlap.
    /// </summary>
    /// <remarks>
    /// When they only touch, they do not overlap.
    /// </remarks>
    /// <param name="rectangle">The rectangle.</param>
    /// <returns><see langword="true"/> when they overlap.</returns>
    public bool Intersects(Rect rectangle) => rectangle.Width > 0f && rectangle.Height > 0f && Contains(Center.Clamp(rectangle));

    /// <summary>
    /// Writes the circle as <c>(x, y, radius)</c>.
    /// </summary>
    /// <returns>The text.</returns>
    public override string ToString() => ToString(null, null);

    /// <inheritdoc/>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => GeometryFormatter.ToString(this, format, formatProvider);

    /// <inheritdoc/>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(destination, out charsWritten, [Center.X, Center.Y, Radius], format, provider);

    /// <inheritdoc/>
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(utf8Destination, out bytesWritten, [Center.X, Center.Y, Radius], format, provider);
}
