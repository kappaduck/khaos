// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Buffers;
using System.Numerics;
using System.Text.Unicode;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// A color, made of red, green, blue and alpha.
/// </summary>
/// <param name="r">How much red there is, from 0 to 255.</param>
/// <param name="g">How much green there is, from 0 to 255.</param>
/// <param name="b">How much blue there is, from 0 to 255.</param>
/// <param name="a">How opaque the color is, from 0, which is transparent, to 255, the default.</param>
[StructLayout(LayoutKind.Sequential)]
public readonly partial struct Color(byte r, byte g, byte b, byte a = byte.MaxValue) :
    IEqualityOperators<Color, Color, bool>,
    IEquatable<Color>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    private const int ChannelCount = 4;
    private const int LongHexDigits = ChannelCount * 2;
    private const int ShortRgbDigits = 3;
    private const int ShortRgbaDigits = 4;
    private const int RgbDigits = 6;

    /// <summary>
    /// A color that cannot be seen, with everything at 0.
    /// </summary>
    public static Color Transparent => default;

    /// <summary>
    /// How much red there is, from 0 to 255.
    /// </summary>
    public byte R { get; init; } = r;

    /// <summary>
    /// How much green there is, from 0 to 255.
    /// </summary>
    public byte G { get; init; } = g;

    /// <summary>
    /// How much blue there is, from 0 to 255.
    /// </summary>
    public byte B { get; init; } = b;

    /// <summary>
    /// How opaque the color is, from 0, which is transparent, to 255.
    /// </summary>
    public byte A { get; init; } = a;

    /// <summary>
    /// Checks whether two colors are the same.
    /// </summary>
    /// <param name="left">The first color.</param>
    /// <param name="right">The second color.</param>
    /// <returns><see langword="true"/> when they are the same.</returns>
    public static bool operator ==(Color left, Color right) => left.Equals(right);

    /// <summary>
    /// Checks whether two colors are different.
    /// </summary>
    /// <param name="left">The first color.</param>
    /// <param name="right">The second color.</param>
    /// <returns><see langword="true"/> when they are different.</returns>
    public static bool operator !=(Color left, Color right) => !left.Equals(right);

    /// <summary>
    /// Creates a color from a number written <c>0xRRGGBBAA</c>, such as <c>0x6495EDFF</c>.
    /// </summary>
    /// <remarks>
    /// Always write the alpha, which is <c>FF</c> for an opaque color. With six digits, the number is another color.
    /// </remarks>
    /// <param name="value">The number.</param>
    /// <returns>The color.</returns>
    public static Color FromHex(uint value) => new((byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value);

    /// <summary>
    /// Creates a color from a text such as <c>#6495ED</c>, as in CSS or in a paint program.
    /// </summary>
    /// <remarks>
    /// It reads <c>#RGB</c>, <c>#RGBA</c>, <c>#RRGGBB</c> and <c>#RRGGBBAA</c>, with or without the <c>#</c>. A color
    /// without alpha is opaque.
    /// </remarks>
    /// <param name="hex">The text.</param>
    /// <returns>The color.</returns>
    /// <exception cref="FormatException"><paramref name="hex"/> is not a color.</exception>
    public static Color FromHex(ReadOnlySpan<char> hex)
    {
        if (!TryFromHex(hex, out Color color))
            throw new FormatException($"'{hex}' is not a hexadecimal color such as #RGB, #RGBA, #RRGGBB or #RRGGBBAA.");

        return color;
    }

    /// <summary>
    /// Mixes two colors.
    /// </summary>
    /// <param name="from">The first color.</param>
    /// <param name="to">The second color.</param>
    /// <param name="amount">
    /// How far to go from the first color, at 0, to the second one, at 1. The middle is at 0.5.
    /// </param>
    /// <returns>The mixed color.</returns>
    public static Color Lerp(Color from, Color to, float amount)
    {
        if (float.IsNaN(amount))
            return from;

        return new Color(
            Blend(from.R, to.R, amount),
            Blend(from.G, to.G, amount),
            Blend(from.B, to.B, amount),
            Blend(from.A, to.A, amount));

        static byte Blend(byte from, byte to, float amount)
            => from == to ? from : (byte)Math.Clamp(MathF.Round(from + ((to - from) * amount), MidpointRounding.AwayFromZero), 0f, 255f);
    }

    /// <summary>
    /// Reads a color from a text such as <c>#6495ED</c>, and says whether it is one.
    /// </summary>
    /// <remarks>
    /// It reads <c>#RGB</c>, <c>#RGBA</c>, <c>#RRGGBB</c> and <c>#RRGGBBAA</c>, with or without the <c>#</c>.
    /// </remarks>
    /// <param name="hex">The text.</param>
    /// <param name="color">The color, or <see cref="Transparent"/> when the text is not one.</param>
    /// <returns><see langword="true"/> when the text is a color.</returns>
    public static bool TryFromHex(ReadOnlySpan<char> hex, out Color color)
    {
        color = default;
        hex = hex.Trim();

        if (hex is ['#', .. var afterHash])
            hex = afterHash;

        Span<char> digits = stackalloc char[LongHexDigits];

        if (!TryWriteLongLayout(hex, digits, out int count))
            return false;

        Span<byte> channels = stackalloc byte[ChannelCount];
        channels[^1] = byte.MaxValue;

        if (Convert.FromHexString(digits[..count], channels, out _, out _) != OperationStatus.Done)
            return false;

        color = new Color(channels[0], channels[1], channels[2], channels[3]);
        return true;
    }

    /// <summary>
    /// Splits the color into red, green, blue and alpha.
    /// </summary>
    /// <param name="r">How much red there is.</param>
    /// <param name="g">How much green there is.</param>
    /// <param name="b">How much blue there is.</param>
    /// <param name="a">How opaque the color is.</param>
    public void Deconstruct(out byte r, out byte g, out byte b, out byte a) => (r, g, b, a) = (R, G, B, A);

    /// <inheritdoc/>
    public bool Equals(Color other) => R == other.R && G == other.G && B == other.B && A == other.A;

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Color other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => ToHex().GetHashCode();

    /// <summary>
    /// Gives the color as a number written <c>0xRRGGBBAA</c>.
    /// </summary>
    /// <returns>The number.</returns>
    public uint ToHex() => ((uint)R << 24) | ((uint)G << 16) | ((uint)B << 8) | A;

    /// <summary>
    /// Writes the color as <c>(r, g, b, a)</c>.
    /// </summary>
    /// <returns>The text.</returns>
    public override string ToString() => ToString(null, null);

    /// <summary>
    /// Writes the color as <c>(r, g, b, a)</c>, or as <c>#RRGGBBAA</c> with the format <c>X</c>.
    /// </summary>
    /// <param name="format">
    /// <c>X</c>, or <c>x</c> for small letters. Any other format is the one of each number.
    /// </param>
    /// <param name="formatProvider">
    /// How a country writes numbers, or <see langword="null"/> for the one of the player.
    /// </param>
    /// <returns>The text.</returns>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => GeometryFormatter.ToString(this, format, formatProvider);

    /// <inheritdoc/>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        if (format is "X")
            return destination.TryWrite($"#{R:X2}{G:X2}{B:X2}{A:X2}", out charsWritten);

        if (format is "x")
            return destination.TryWrite($"#{R:x2}{G:x2}{B:x2}{A:x2}", out charsWritten);

        return GeometryFormatter.TryFormat(destination, out charsWritten, [R, G, B, A], format, provider);
    }

    /// <inheritdoc/>
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        if (format is "X")
            return Utf8.TryWrite(utf8Destination, $"#{R:X2}{G:X2}{B:X2}{A:X2}", out bytesWritten);

        if (format is "x")
            return Utf8.TryWrite(utf8Destination, $"#{R:x2}{G:x2}{B:x2}{A:x2}", out bytesWritten);

        return GeometryFormatter.TryFormat(utf8Destination, out bytesWritten, [R, G, B, A], format, provider);
    }

    /// <summary>
    /// Gives the same color, more or less opaque.
    /// </summary>
    /// <param name="opacity">How opaque to make it, from 0, which is transparent, to 1.</param>
    /// <returns>The new color.</returns>
    public Color WithOpacity(float opacity)
    {
        if (float.IsNaN(opacity))
            return this;

        float alpha = Math.Clamp(opacity, 0f, 1f) * byte.MaxValue;
        return this with { A = (byte)MathF.Round(alpha, MidpointRounding.AwayFromZero) };
    }

    private static bool TryWriteLongLayout(ReadOnlySpan<char> hex, Span<char> digits, out int count)
    {
        switch (hex.Length)
        {
            case ShortRgbDigits or ShortRgbaDigits:
                for (int i = 0; i < hex.Length; i++)
                    digits[2 * i] = digits[(2 * i) + 1] = hex[i];

                count = hex.Length * 2;
                return true;

            case RgbDigits or LongHexDigits:
                hex.CopyTo(digits);
                count = hex.Length;
                return true;

            default:
                count = 0;
                return false;
        }
    }
}
