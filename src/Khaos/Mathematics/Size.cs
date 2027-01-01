// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;
using System.Text.Json.Serialization;

namespace KappaDuck.Khaos.Mathematics;

/// <summary>
/// A width and a height.
/// </summary>
/// <param name="width">The width.</param>
/// <param name="height">The height.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly struct Size(float width, float height) :
    IMultiplyOperators<Size, float, Size>,
    IDivisionOperators<Size, float, Size>,
    IEqualityOperators<Size, Size, bool>,
    IEquatable<Size>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// The size (0, 0).
    /// </summary>
    public static Size Zero { get; }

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
    /// Whether the width or the height is negative or not a number.
    /// </summary>
    /// <remarks>
    /// A width of 0 is not empty here, but it is in a <see cref="SizeI"/>.
    /// </remarks>
    [JsonIgnore]
    public bool IsEmpty => Width < 0f || Height < 0f || float.IsNaN(Width) || float.IsNaN(Height);

    /// <summary>
    /// Turns a size into a vector, with the width on X and the height on Y.
    /// </summary>
    /// <param name="size">The size.</param>
    public static explicit operator Vector2(Size size) => new(size.Width, size.Height);

    /// <summary>
    /// Makes a size larger or smaller.
    /// </summary>
    /// <param name="size">The size.</param>
    /// <param name="scale">How many times larger to make it.</param>
    /// <returns>The new size.</returns>
    public static Size operator *(Size size, float scale) => new(size.Width * scale, size.Height * scale);

    /// <summary>
    /// Makes a size larger or smaller.
    /// </summary>
    /// <param name="scale">How many times larger to make it.</param>
    /// <param name="size">The size.</param>
    /// <returns>The new size.</returns>
    public static Size operator *(float scale, Size size) => size * scale;

    /// <summary>
    /// Divides a size.
    /// </summary>
    /// <param name="size">The size.</param>
    /// <param name="divisor">How many times smaller to make it.</param>
    /// <returns>The new size.</returns>
    public static Size operator /(Size size, float divisor) => new(size.Width / divisor, size.Height / divisor);

    /// <summary>
    /// Checks whether two sizes are exactly the same.
    /// </summary>
    /// <remarks>
    /// After some math, two values are rarely exactly the same. Use <see cref="IsApproximately(Size, float)"/> for
    /// them.
    /// </remarks>
    /// <param name="left">The first size.</param>
    /// <param name="right">The second size.</param>
    /// <returns><see langword="true"/> when they are the same.</returns>
    public static bool operator ==(Size left, Size right) => left.Equals(right);

    /// <summary>
    /// Checks whether two sizes are different.
    /// </summary>
    /// <param name="left">The first size.</param>
    /// <param name="right">The second size.</param>
    /// <returns><see langword="true"/> when they are different.</returns>
    public static bool operator !=(Size left, Size right) => !left.Equals(right);

    /// <summary>
    /// Rounds the size up to whole numbers.
    /// </summary>
    /// <returns>The rounded size.</returns>
    public SizeI Ceiling() => new((int)MathF.Ceiling(Width), (int)MathF.Ceiling(Height));

    /// <summary>
    /// Splits the size into its width and its height.
    /// </summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    public void Deconstruct(out float width, out float height) => (width, height) = (Width, Height);

    /// <inheritdoc/>
    /// <remarks>
    /// The comparison is exact. To compare computed values with a tolerance, use
    /// <see cref="IsApproximately(Size, float)"/>.
    /// </remarks>
    public bool Equals(Size other) => Width.Equals(other.Width) && Height.Equals(other.Height);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Size other && Equals(other);

    /// <summary>
    /// Rounds the size down to whole numbers.
    /// </summary>
    /// <returns>The rounded size.</returns>
    public SizeI Floor() => new((int)MathF.Floor(Width), (int)MathF.Floor(Height));

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Width, Height);

    /// <summary>
    /// Checks whether two sizes are almost the same.
    /// </summary>
    /// <param name="other">The other size.</param>
    /// <param name="tolerance">How far apart they can be, on the width and on the height.</param>
    /// <returns><see langword="true"/> when they are close enough.</returns>
    public bool IsApproximately(Size other, float tolerance)
        => MathF.Abs(Width - other.Width) <= tolerance && MathF.Abs(Height - other.Height) <= tolerance;

    /// <summary>
    /// Rounds the size to the nearest whole numbers.
    /// </summary>
    /// <returns>The rounded size.</returns>
    public SizeI Round()
        => new((int)MathF.Round(Width, MidpointRounding.AwayFromZero), (int)MathF.Round(Height, MidpointRounding.AwayFromZero));

    /// <summary>
    /// Writes the size as <c>(width, height)</c>.
    /// </summary>
    /// <returns>The text.</returns>
    public override string ToString() => ToString(null, null);

    /// <inheritdoc/>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => GeometryFormatter.ToString(this, format, formatProvider);

    /// <summary>
    /// Drops what comes after the decimal point of each number.
    /// </summary>
    /// <returns>The size in whole numbers.</returns>
    public SizeI Truncate() => new((int)Width, (int)Height);

    /// <inheritdoc/>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(destination, out charsWritten, [Width, Height], format, provider);

    /// <inheritdoc/>
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(utf8Destination, out bytesWritten, [Width, Height], format, provider);
}
