// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;
using System.Text.Json.Serialization;

namespace KappaDuck.Khaos.Mathematics;

/// <summary>
/// Represents a circle in floating-point coordinates, from its center.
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
    /// Gets the smallest rectangle around the circle.
    /// </summary>
    [JsonIgnore]
    public Rect Bounds => new(Center.X - Radius, Center.Y - Radius, Radius * 2f, Radius * 2f);

    /// <summary>
    /// Gets the center.
    /// </summary>
    public Point Center { get; init; } = center;

    /// <summary>
    /// Gets the radius.
    /// </summary>
    public float Radius { get; init; } = radius;

    /// <summary>
    /// Determines whether two circles are exactly equal.
    /// </summary>
    /// <param name="left">The first circle.</param>
    /// <param name="right">The second circle.</param>
    /// <returns><see langword="true"/> if the circles are equal; otherwise, <see langword="false"/>.</returns>
    public static bool operator ==(Circle left, Circle right) => left.Equals(right);

    /// <summary>
    /// Determines whether two circles differ.
    /// </summary>
    /// <param name="left">The first circle.</param>
    /// <param name="right">The second circle.</param>
    /// <returns><see langword="true"/> if the circles differ; otherwise, <see langword="false"/>.</returns>
    public static bool operator !=(Circle left, Circle right) => !left.Equals(right);

    /// <summary>
    /// Determines whether a point is inside the circle.
    /// </summary>
    /// <remarks>
    /// The edge is outside.
    /// </remarks>
    /// <param name="point">The point to test.</param>
    /// <returns><see langword="true"/> if the point is inside; otherwise, <see langword="false"/>.</returns>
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
    /// Determines whether this circle and another overlap.
    /// </summary>
    /// <remarks>
    /// Circles that only touch do not intersect.
    /// </remarks>
    /// <param name="other">The other circle.</param>
    /// <returns><see langword="true"/> if the circles intersect; otherwise, <see langword="false"/>.</returns>
    public bool Intersects(Circle other)
    {
        float reach = Radius + other.Radius;

        return Radius > 0f && other.Radius > 0f && Point.DistanceSquared(Center, other.Center) < reach * reach;
    }

    /// <summary>
    /// Determines whether the circle and a rectangle overlap.
    /// </summary>
    /// <remarks>
    /// A circle that only touches a side or a corner does not intersect.
    /// </remarks>
    /// <param name="rectangle">The rectangle.</param>
    /// <returns><see langword="true"/> if the circle and the rectangle intersect; otherwise, <see langword="false"/>.</returns>
    public bool Intersects(Rect rectangle) => rectangle.Width > 0f && rectangle.Height > 0f && Contains(Center.Clamp(rectangle));

    /// <summary>
    /// Returns the circle as <c>(x, y, radius)</c>, using the current culture.
    /// </summary>
    /// <returns>The formatted circle.</returns>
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
