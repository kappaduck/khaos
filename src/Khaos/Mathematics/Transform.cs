// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;
using System.Text.Json.Serialization;

namespace KappaDuck.Khaos.Mathematics;

/// <summary>
/// Moves, turns and scales things, all at once.
/// </summary>
/// <remarks>
/// A sprite makes its own. To draw several things with one, give it to <see cref="Graphics.Canvas.Push(Transform)"/>.
/// </remarks>
/// <param name="matrix">The matrix of the transform.</param>
[method: JsonConstructor]
public readonly struct Transform(Matrix3x2 matrix) :
    IMultiplyOperators<Transform, Transform, Transform>,
    IEqualityOperators<Transform, Transform, bool>,
    IEquatable<Transform>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    private const float RotationEpsilon = 1.7453292E-05f;
    private const float ShearTolerance = 1e-4f;

    /// <summary>
    /// The transform that changes nothing.
    /// </summary>
    public static Transform Identity { get; } = new(Matrix3x2.Identity);

    /// <summary>
    /// The matrix of the transform, for math of your own.
    /// </summary>
    public Matrix3x2 Matrix { get; } = matrix;

    /// <summary>
    /// Puts two transforms together.
    /// </summary>
    /// <param name="left">The one that comes second.</param>
    /// <param name="right">The one that comes first.</param>
    /// <returns>A transform that does the two.</returns>
    public static Transform operator *(Transform left, Transform right) => new(right.Matrix * left.Matrix);

    /// <summary>
    /// Checks whether two transforms are exactly the same.
    /// </summary>
    /// <remarks>
    /// After some math, two values are rarely exactly the same. Use <see cref="IsApproximately(Transform, float)"/> for
    /// them.
    /// </remarks>
    /// <param name="left">The first transform.</param>
    /// <param name="right">The second transform.</param>
    /// <returns><see langword="true"/> when they are the same.</returns>
    public static bool operator ==(Transform left, Transform right) => left.Equals(right);

    /// <summary>
    /// Checks whether two transforms are different.
    /// </summary>
    /// <param name="left">The first transform.</param>
    /// <param name="right">The second transform.</param>
    /// <returns><see langword="true"/> when they are different.</returns>
    public static bool operator !=(Transform left, Transform right) => !left.Equals(right);

    /// <summary>
    /// Creates the transform of an object. It scales the object, turns it, then moves it to its place.
    /// </summary>
    /// <param name="position">Where the origin of the object goes.</param>
    /// <param name="rotation">How much to turn, clockwise.</param>
    /// <param name="scale">How large to make it, on X and on Y.</param>
    /// <param name="origin">The point of the object that it turns and grows around. (0, 0) by default.</param>
    /// <returns>The transform.</returns>
    public static Transform Create(Point position, Angle rotation, Vector2 scale, Point origin = default)
    {
        (float sin, float cos) = SinCos(rotation);

        float m11 = scale.X * cos;
        float m12 = scale.X * sin;
        float m21 = -scale.Y * sin;
        float m22 = scale.Y * cos;
        float m31 = position.X - ((origin.X * m11) + (origin.Y * m21));
        float m32 = position.Y - ((origin.X * m12) + (origin.Y * m22));

        Matrix3x2 matrix = new(m11, m12, m21, m22, m31, m32);
        return new(matrix);
    }

    /// <summary>
    /// Creates a transform that turns around (0, 0).
    /// </summary>
    /// <param name="rotation">How much to turn, clockwise.</param>
    /// <returns>The transform.</returns>
    public static Transform CreateRotation(Angle rotation)
    {
        (float sin, float cos) = SinCos(rotation);
        return new(new Matrix3x2(cos, sin, -sin, cos, 0f, 0f));
    }

    /// <summary>
    /// Creates a transform that turns around a point.
    /// </summary>
    /// <param name="rotation">How much to turn, clockwise.</param>
    /// <param name="center">The point that stays in place.</param>
    /// <returns>The transform.</returns>
    public static Transform CreateRotation(Angle rotation, Point center)
    {
        (float sin, float cos) = SinCos(rotation);

        float m31 = (center.X * (1f - cos)) + (center.Y * sin);
        float m32 = (center.Y * (1f - cos)) - (center.X * sin);

        return new(new Matrix3x2(cos, sin, -sin, cos, m31, m32));
    }

    /// <summary>
    /// Creates a transform that makes things larger or smaller, from (0, 0).
    /// </summary>
    /// <param name="scale">How large to make them, on X and on Y. A negative number flips them.</param>
    /// <returns>The transform.</returns>
    public static Transform CreateScale(Vector2 scale) => new(Matrix3x2.CreateScale(scale));

    /// <summary>
    /// Creates a transform that makes things larger or smaller, from (0, 0).
    /// </summary>
    /// <param name="scale">How large to make them.</param>
    /// <returns>The transform.</returns>
    public static Transform CreateScale(float scale) => new(Matrix3x2.CreateScale(scale));

    /// <summary>
    /// Creates a transform that moves things.
    /// </summary>
    /// <param name="displacement">How far to move them.</param>
    /// <returns>The transform.</returns>
    public static Transform CreateTranslation(Vector2 displacement) => new(Matrix3x2.CreateTranslation(displacement));

    /// <inheritdoc/>
    public bool Equals(Transform other) => Matrix.Equals(other.Matrix);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Transform other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => Matrix.GetHashCode();

    /// <summary>
    /// Checks whether two transforms are almost the same.
    /// </summary>
    /// <param name="other">The other transform.</param>
    /// <param name="tolerance">How far apart they can be, on each number of their matrix.</param>
    /// <returns><see langword="true"/> when they are close enough.</returns>
    public bool IsApproximately(Transform other, float tolerance)
    {
        return MathF.Abs(Matrix.M11 - other.Matrix.M11) <= tolerance
            && MathF.Abs(Matrix.M12 - other.Matrix.M12) <= tolerance
            && MathF.Abs(Matrix.M21 - other.Matrix.M21) <= tolerance
            && MathF.Abs(Matrix.M22 - other.Matrix.M22) <= tolerance
            && MathF.Abs(Matrix.M31 - other.Matrix.M31) <= tolerance
            && MathF.Abs(Matrix.M32 - other.Matrix.M32) <= tolerance;
    }

    /// <summary>
    /// Writes the numbers of the matrix as <c>(m11, m12, m21, m22, m31, m32)</c>.
    /// </summary>
    /// <returns>The text.</returns>
    public override string ToString() => ToString(null, null);

    /// <inheritdoc/>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => GeometryFormatter.ToString(this, format, formatProvider);

    /// <summary>
    /// Gives the place of a point after the transform.
    /// </summary>
    /// <param name="point">The point.</param>
    /// <returns>The new point.</returns>
    public Point TransformPoint(Point point) => (Point)Vector2.Transform((Vector2)point, Matrix);

    /// <summary>
    /// Gives the smallest rectangle around another one after the transform.
    /// </summary>
    /// <param name="rect">The rectangle.</param>
    /// <returns>The rectangle around it. It is larger than the original when the transform turns it.</returns>
    public Rect TransformRect(Rect rect)
    {
        if (rect.IsEmpty)
            return rect;

        Matrix3x2 m = Matrix;
        float halfWidth = rect.Width * 0.5f;
        float halfHeight = rect.Height * 0.5f;

        Point center = TransformPoint(rect.Center);
        float extentX = (MathF.Abs(m.M11) * halfWidth) + (MathF.Abs(m.M21) * halfHeight);
        float extentY = (MathF.Abs(m.M12) * halfWidth) + (MathF.Abs(m.M22) * halfHeight);

        return new Rect(center.X - extentX, center.Y - extentY, extentX * 2f, extentY * 2f);
    }

    /// <summary>
    /// Turns and scales a direction or a speed. It does not move it, since a direction has no place.
    /// </summary>
    /// <param name="vector">The direction or the speed.</param>
    /// <returns>The new vector.</returns>
    public Vector2 TransformVector(Vector2 vector) => Vector2.TransformNormal(vector, Matrix);

    /// <summary>
    /// Finds how far the transform moves, how much it turns and how much it scales.
    /// </summary>
    /// <remarks>
    /// It is not possible when the transform slants things.
    /// </remarks>
    /// <param name="translation">How far it moves.</param>
    /// <param name="rotation">How much it turns, clockwise.</param>
    /// <param name="scale">How much it scales. A flipped transform has a negative Y.</param>
    /// <returns><see langword="true"/> when it is possible.</returns>
    public bool TryDecompose(out Point translation, out Angle rotation, out Vector2 scale)
    {
        Matrix3x2 m = Matrix;

        float scaleX = MathF.Sqrt((m.M11 * m.M11) + (m.M12 * m.M12));
        float scaleY = MathF.Sqrt((m.M21 * m.M21) + (m.M22 * m.M22));
        float shear = (m.M11 * m.M21) + (m.M12 * m.M22);

        if (MathF.Abs(shear) > ShearTolerance * scaleX * scaleY)
        {
            translation = Point.Zero;
            rotation = Angle.Zero;
            scale = Vector2.One;
            return false;
        }

        if (m.GetDeterminant() < 0f)
            scaleY = -scaleY;

        translation = (Point)m.Translation;
        rotation = Angle.FromRadians(scaleX > 0f ? MathF.Atan2(m.M12, m.M11) : MathF.Atan2(-m.M21, m.M22));
        scale = new(scaleX, scaleY);

        return true;
    }

    /// <inheritdoc/>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(destination, out charsWritten, [Matrix.M11, Matrix.M12, Matrix.M21, Matrix.M22, Matrix.M31, Matrix.M32], format, provider);

    /// <inheritdoc/>
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        => GeometryFormatter.TryFormat(utf8Destination, out bytesWritten, [Matrix.M11, Matrix.M12, Matrix.M21, Matrix.M22, Matrix.M31, Matrix.M32], format, provider);

    /// <summary>
    /// Finds the transform that does the opposite.
    /// </summary>
    /// <remarks>
    /// There is none when a scale is 0, since everything is at the same place.
    /// </remarks>
    /// <param name="inverse">The opposite transform, or <see cref="Identity"/> when there is none.</param>
    /// <returns><see langword="true"/> when there is one.</returns>
    public bool TryInvert(out Transform inverse)
    {
        if (Matrix3x2.Invert(Matrix, out Matrix3x2 result))
        {
            inverse = new(result);
            return true;
        }

        inverse = Identity;
        return false;
    }

    private static (float Sin, float Cos) SinCos(Angle rotation)
    {
        (float sin, float cos) = MathF.SinCos(rotation.Radians);

        if (MathF.Abs(sin) < RotationEpsilon)
            sin = 0f;

        if (MathF.Abs(cos) < RotationEpsilon)
            cos = 0f;

        return (sin, cos);
    }
}
