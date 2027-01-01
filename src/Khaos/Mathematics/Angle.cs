// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;
using System.Text.Json.Serialization;

namespace KappaDuck.Khaos.Mathematics;

/// <summary>
/// An angle, such as how much a sprite is turned. Create it with <see cref="FromDegrees(float)"/>.
/// </summary>
/// <remarks>
/// A positive angle turns clockwise on the screen.
/// </remarks>
public readonly struct Angle :
    IAdditionOperators<Angle, Angle, Angle>,
    ISubtractionOperators<Angle, Angle, Angle>,
    IMultiplyOperators<Angle, float, Angle>,
    IDivisionOperators<Angle, float, Angle>,
    IUnaryNegationOperators<Angle, Angle>,
    IComparisonOperators<Angle, Angle, bool>,
    IEquatable<Angle>,
    IComparable<Angle>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    private const string DefaultFormat = "G6";
    private const string DegreeSign = "°";

    private Angle(float radians) => Radians = radians;

    /// <summary>
    /// An angle of 0°.
    /// </summary>
    public static Angle Zero { get; }

    /// <summary>
    /// The cosine of the angle.
    /// </summary>
    [JsonIgnore]
    public float Cos => MathF.Cos(Radians);

    /// <summary>
    /// The angle in degrees, where a full turn is 360.
    /// </summary>
    [JsonIgnore]
    public float Degrees => float.RadiansToDegrees(Radians);

    /// <summary>
    /// The angle in radians, where a full turn is 2π.
    /// </summary>
    public float Radians { get; init; }

    /// <summary>
    /// The sine of the angle.
    /// </summary>
    [JsonIgnore]
    public float Sin => MathF.Sin(Radians);

    /// <summary>
    /// The tangent of the angle.
    /// </summary>
    [JsonIgnore]
    public float Tan => MathF.Tan(Radians);

    private static ReadOnlySpan<byte> DegreeSignUtf8 => "°"u8;

    /// <summary>
    /// Adds two angles.
    /// </summary>
    /// <param name="left">The first angle.</param>
    /// <param name="right">The second angle.</param>
    /// <returns>The two angles together.</returns>
    public static Angle operator +(Angle left, Angle right) => new(left.Radians + right.Radians);

    /// <summary>
    /// Takes an angle away from another one.
    /// </summary>
    /// <param name="left">The angle to start from.</param>
    /// <param name="right">The angle to take away.</param>
    /// <returns>What is left.</returns>
    public static Angle operator -(Angle left, Angle right) => new(left.Radians - right.Radians);

    /// <summary>
    /// Gives the same angle, turning the other way.
    /// </summary>
    /// <param name="value">The angle.</param>
    /// <returns>The opposite angle.</returns>
    public static Angle operator -(Angle value) => new(-value.Radians);

    /// <summary>
    /// Multiplies an angle.
    /// </summary>
    /// <param name="left">The angle.</param>
    /// <param name="right">How many times to take it.</param>
    /// <returns>The new angle.</returns>
    public static Angle operator *(Angle left, float right) => new(left.Radians * right);

    /// <summary>
    /// Multiplies an angle.
    /// </summary>
    /// <param name="left">How many times to take it.</param>
    /// <param name="right">The angle.</param>
    /// <returns>The new angle.</returns>
    public static Angle operator *(float left, Angle right) => new(left * right.Radians);

    /// <summary>
    /// Divides an angle.
    /// </summary>
    /// <param name="left">The angle.</param>
    /// <param name="right">The number to divide it by.</param>
    /// <returns>The new angle.</returns>
    public static Angle operator /(Angle left, float right) => new(left.Radians / right);

    /// <summary>
    /// Checks whether two angles are exactly the same.
    /// </summary>
    /// <remarks>
    /// After some math, two values are rarely exactly the same. Use <see cref="IsApproximately(Angle, Angle)"/> for
    /// them.
    /// </remarks>
    /// <param name="left">The first angle.</param>
    /// <param name="right">The second angle.</param>
    /// <returns><see langword="true"/> when they are the same.</returns>
    public static bool operator ==(Angle left, Angle right) => left.Equals(right);

    /// <summary>
    /// Checks whether two angles are different.
    /// </summary>
    /// <param name="left">The first angle.</param>
    /// <param name="right">The second angle.</param>
    /// <returns><see langword="true"/> when they are different.</returns>
    public static bool operator !=(Angle left, Angle right) => !left.Equals(right);

    /// <summary>
    /// Checks whether an angle is smaller than another one.
    /// </summary>
    /// <param name="left">The first angle.</param>
    /// <param name="right">The second angle.</param>
    /// <returns><see langword="true"/> when the first one is smaller.</returns>
    public static bool operator <(Angle left, Angle right) => left.Radians < right.Radians;

    /// <summary>
    /// Checks whether an angle is larger than another one.
    /// </summary>
    /// <param name="left">The first angle.</param>
    /// <param name="right">The second angle.</param>
    /// <returns><see langword="true"/> when the first one is larger.</returns>
    public static bool operator >(Angle left, Angle right) => left.Radians > right.Radians;

    /// <summary>
    /// Checks whether an angle is smaller than, or the same as, another one.
    /// </summary>
    /// <param name="left">The first angle.</param>
    /// <param name="right">The second angle.</param>
    /// <returns><see langword="true"/> when the first one is smaller or the same.</returns>
    public static bool operator <=(Angle left, Angle right) => left.Radians <= right.Radians;

    /// <summary>
    /// Checks whether an angle is larger than, or the same as, another one.
    /// </summary>
    /// <param name="left">The first angle.</param>
    /// <param name="right">The second angle.</param>
    /// <returns><see langword="true"/> when the first one is larger or the same.</returns>
    public static bool operator >=(Angle left, Angle right) => left.Radians >= right.Radians;

    /// <summary>
    /// Creates an angle from degrees, such as 90 for a quarter turn.
    /// </summary>
    /// <param name="degrees">The angle in degrees.</param>
    /// <returns>The angle.</returns>
    public static Angle FromDegrees(float degrees) => new(float.DegreesToRadians(degrees));

    /// <summary>
    /// Creates an angle from radians.
    /// </summary>
    /// <param name="radians">The angle in radians.</param>
    /// <returns>The angle.</returns>
    public static Angle FromRadians(float radians) => new(radians);

    /// <summary>
    /// Goes from one angle to another, by the shorter way.
    /// </summary>
    /// <param name="from">The first angle.</param>
    /// <param name="to">The second angle.</param>
    /// <param name="amount">
    /// How far to go, from 0 at the first angle to 1 at the second one. The middle is at 0.5.
    /// </param>
    /// <returns>The angle between the two.</returns>
    public static Angle Lerp(Angle from, Angle to, float amount) => from + ((to - from).NormalizeSigned() * amount);

    /// <inheritdoc/>
    public int CompareTo(Angle other) => Radians.CompareTo(other.Radians);

    /// <inheritdoc/>
    /// <remarks>
    /// The comparison is exact. To compare computed values with a tolerance, use
    /// <see cref="IsApproximately(Angle, Angle)"/>.
    /// </remarks>
    public bool Equals(Angle other) => Radians.Equals(other.Radians);

    /// <inheritdoc />
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Angle other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => Radians.GetHashCode();

    /// <summary>
    /// Checks whether two angles point almost in the same direction.
    /// </summary>
    /// <remarks>
    /// Full turns do not count, so 359.9° and 0.1° are very close, and 720° is the same direction as 0°.
    /// </remarks>
    /// <param name="other">The other angle.</param>
    /// <param name="tolerance">How far apart they can be.</param>
    /// <returns><see langword="true"/> when they are close enough.</returns>
    public bool IsApproximately(Angle other, Angle tolerance)
        => MathF.Abs((this - other).NormalizeSigned().Radians) <= MathF.Abs(tolerance.Radians);

    /// <summary>
    /// Turns toward another angle by the shorter way, without going past it.
    /// </summary>
    /// <remarks>
    /// Call it at each step, such as to turn a turret toward the mouse.
    /// </remarks>
    /// <param name="target">The angle to reach.</param>
    /// <param name="maxDelta">The most to turn this time.</param>
    /// <returns>The new angle.</returns>
    public Angle MoveTowards(Angle target, Angle maxDelta)
    {
        float delta = (target - this).NormalizeSigned().Radians;
        float distance = MathF.Abs(delta);

        if (distance <= maxDelta.Radians || distance == 0f)
            return target;

        float step = MathF.Max(maxDelta.Radians, distance - float.Pi);

        return new(Radians + (delta > 0f ? step : -step));
    }

    /// <summary>
    /// Gives the same direction, without the full turns.
    /// </summary>
    /// <returns>The angle, from 0° up to 360°.</returns>
    public Angle Normalize()
    {
        float radians = Radians % float.Tau;

        if (radians < 0f)
            radians += float.Tau;

        return new(radians >= float.Tau ? 0f : radians);
    }

    /// <summary>
    /// Gives the same direction as the shorter way to turn.
    /// </summary>
    /// <remarks>
    /// A negative angle turns counterclockwise, and a positive one clockwise.
    /// </remarks>
    /// <returns>The angle, from -180° up to 180°.</returns>
    public Angle NormalizeSigned()
    {
        float radians = MathF.IEEERemainder(Radians, float.Tau);
        return new(radians >= float.Pi ? radians - float.Tau : radians);
    }

    /// <summary>
    /// Writes the angle in degrees, such as <c>90°</c>.
    /// </summary>
    /// <returns>The text.</returns>
    public override string ToString() => ToString(null, null);

    /// <summary>
    /// Writes the angle in degrees, such as <c>90°</c>.
    /// </summary>
    /// <param name="format">The format of the number, such as <c>0.0</c>.</param>
    /// <param name="formatProvider">
    /// How a country writes numbers, or <see langword="null"/> for the one of the player.
    /// </param>
    /// <returns>The text.</returns>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => GeometryFormatter.ToString(this, format, formatProvider);

    /// <inheritdoc/>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        if (Degrees.TryFormat(destination, out int written, format.IsEmpty ? DefaultFormat : format, provider) && DegreeSign.TryCopyTo(destination[written..]))
        {
            charsWritten = written + DegreeSign.Length;
            return true;
        }

        charsWritten = 0;
        return false;
    }

    /// <inheritdoc/>
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        if (Degrees.TryFormat(utf8Destination, out int written, format.IsEmpty ? DefaultFormat : format, provider) && DegreeSignUtf8.TryCopyTo(utf8Destination[written..]))
        {
            bytesWritten = written + DegreeSignUtf8.Length;
            return true;
        }

        bytesWritten = 0;
        return false;
    }
}
