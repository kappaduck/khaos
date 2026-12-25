// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;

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
