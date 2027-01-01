// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;
using System.Text.Json.Serialization;

namespace KappaDuck.Khaos.Mathematics;

/// <summary>
/// A width and a height in whole numbers, such as the ones of a window or of an image.
/// </summary>
/// <param name="width">The width.</param>
/// <param name="height">The height.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly struct SizeI(int width, int height) :
    IMultiplyOperators<SizeI, int, SizeI>,
    IMultiplyOperators<SizeI, float, Size>,
    IDivisionOperators<SizeI, float, Size>,
    IEqualityOperators<SizeI, SizeI, bool>,
    IEquatable<SizeI>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// The size (0, 0).
    /// </summary>
    public static SizeI Zero { get; }

    /// <summary>
    /// The width.
    /// </summary>
    public int Width { get; init; } = width;

    /// <summary>
    /// The height.
    /// </summary>
    public int Height { get; init; } = height;

    /// <summary>
    /// The width multiplied by the height.
    /// </summary>
    [JsonIgnore]
    public long Area => (long)Width * Height;

    /// <summary>
    /// Whether the width or the height is 0 or negative.
    /// </summary>
    [JsonIgnore]
    public bool IsEmpty => Width <= 0 || Height <= 0;

    /// <summary>
    /// Turns a size in whole numbers into a <see cref="Size"/>.
    /// </summary>
    /// <param name="size">The size.</param>
    public static implicit operator Size(SizeI size) => new(size.Width, size.Height);

    /// <summary>
    /// Turns a size into a vector, with the width on X and the height on Y.
    /// </summary>
    /// <param name="size">The size.</param>
    public static explicit operator Vector2(SizeI size) => new(size.Width, size.Height);

    /// <summary>
    /// Makes a size larger.
    /// </summary>
    /// <param name="size">The size.</param>
    /// <param name="scale">How many times larger to make it.</param>
    /// <returns>The new size.</returns>
    public static SizeI operator *(SizeI size, int scale) => new(size.Width * scale, size.Height * scale);

    /// <summary>
    /// Makes a size larger.
    /// </summary>
    /// <param name="scale">How many times larger to make it.</param>
    /// <param name="size">The size.</param>
    /// <returns>The new size.</returns>
    public static SizeI operator *(int scale, SizeI size) => size * scale;

    /// <summary>
    /// Makes a size larger or smaller.
    /// </summary>
    /// <param name="size">The size.</param>
    /// <param name="scale">How many times larger to make it.</param>
    /// <returns>The new size.</returns>
    public static Size operator *(SizeI size, float scale) => new(size.Width * scale, size.Height * scale);

    /// <summary>
    /// Makes a size larger or smaller.
    /// </summary>
    /// <param name="scale">How many times larger to make it.</param>
    /// <param name="size">The size.</param>
    /// <returns>The new size.</returns>
    public static Size operator *(float scale, SizeI size) => size * scale;

    /// <summary>
    /// Divides a size.
    /// </summary>
    /// <param name="size">The size.</param>
    /// <param name="divisor">How many times smaller to make it.</param>
    /// <returns>The new size.</returns>
    public static Size operator /(SizeI size, float divisor) => new(size.Width / divisor, size.Height / divisor);

    /// <summary>
    /// Checks whether two sizes are the same.
    /// </summary>
    /// <param name="left">The first size.</param>
    /// <param name="right">The second size.</param>
    /// <returns><see langword="true"/> when they are the same.</returns>
    public static bool operator ==(SizeI left, SizeI right) => left.Equals(right);

    /// <summary>
    /// Checks whether two sizes are different.
    /// </summary>
    /// <param name="left">The first size.</param>
    /// <param name="right">The second size.</param>
    /// <returns><see langword="true"/> when they are different.</returns>
    public static bool operator !=(SizeI left, SizeI right) => !left.Equals(right);

    /// <summary>
    /// Splits the size into its width and its height.
    /// </summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    public void Deconstruct(out int width, out int height) => (width, height) = (Width, Height);

    /// <inheritdoc/>
    public bool Equals(SizeI other) => Width == other.Width && Height == other.Height;

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is SizeI other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Width, Height);

    /// <summary>
    /// Writes the size as <c>(width, height)</c>.
    /// </summary>
    /// <returns>The text.</returns>
    public override string ToString() => ToString(null, null);

    /// <inheritdoc/>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => GeometryFormatter.ToString(this, format, formatProvider);

    /// <inheritdoc/>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(destination, out charsWritten, [Width, Height], format, provider);

    /// <inheritdoc/>
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(utf8Destination, out bytesWritten, [Width, Height], format, provider);
}
