// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;
using System.Text.Json.Serialization;

namespace KappaDuck.Khaos.Mathematics;

/// <summary>
/// Represents a 2D affine transform, which is any combination of translation, rotation, scale and shear.
/// </summary>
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
    /// Gets the transform that leaves every point unchanged.
    /// </summary>
    public static Transform Identity { get; } = new(Matrix3x2.Identity);

    /// <summary>
    /// Gets the matrix of the transform.
    /// </summary>
    public Matrix3x2 Matrix { get; } = matrix;

    /// <summary>
    /// Combines two transforms.
    /// </summary>
    /// <param name="left">The transform applied second.</param>
    /// <param name="right">The transform applied first.</param>
    /// <returns>A transform equivalent to applying <paramref name="right"/>, then <paramref name="left"/>.</returns>
    public static Transform operator *(Transform left, Transform right) => new(right.Matrix * left.Matrix);

    /// <summary>
    /// Determines whether two transforms are exactly equal.
    /// </summary>
    /// <remarks>
    /// Two transforms built by different sequences of operations can be equivalent and still differ by
    /// floating-point rounding.
    /// </remarks>
    /// <param name="left">The first transform.</param>
    /// <param name="right">The second transform.</param>
    /// <returns><see langword="true"/> if every matrix component is equal; otherwise, <see langword="false"/>.</returns>
    public static bool operator ==(Transform left, Transform right) => left.Equals(right);

    /// <summary>
    /// Determines whether two transforms differ.
    /// </summary>
    /// <param name="left">The first transform.</param>
    /// <param name="right">The second transform.</param>
    /// <returns><see langword="true"/> if any matrix component differs; otherwise, <see langword="false"/>.</returns>
    public static bool operator !=(Transform left, Transform right) => !left.Equals(right);

    /// <summary>
    /// Creates the transform that scales an object, rotates it, then moves it to its position, with
    /// <paramref name="origin"/> as the pivot of both the scale and the rotation.
    /// </summary>
    /// <param name="position">Where the object's origin lands.</param>
    /// <param name="rotation">The rotation, clockwise on screen.</param>
    /// <param name="scale">The horizontal and vertical scale factors.</param>
    /// <param name="origin">The pivot, in the object's own coordinates. The point that lands exactly on <paramref name="position"/>.</param>
    /// <returns>The transform from the object's coordinates to the target coordinates.</returns>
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
    /// Creates a transform that rotates points around the origin.
    /// </summary>
    /// <param name="rotation">The rotation, clockwise on screen.</param>
    /// <returns>A rotation.</returns>
    public static Transform CreateRotation(Angle rotation)
    {
        (float sin, float cos) = SinCos(rotation);
        return new(new Matrix3x2(cos, sin, -sin, cos, 0f, 0f));
    }

    /// <summary>
    /// Creates a transform that rotates points around a center.
    /// </summary>
    /// <param name="rotation">The rotation, clockwise on screen.</param>
    /// <param name="center">The point that stays in place.</param>
    /// <returns>A rotation around <paramref name="center"/>.</returns>
    public static Transform CreateRotation(Angle rotation, Point center)
    {
        (float sin, float cos) = SinCos(rotation);

        float m31 = (center.X * (1f - cos)) + (center.Y * sin);
        float m32 = (center.Y * (1f - cos)) - (center.X * sin);

        return new(new Matrix3x2(cos, sin, -sin, cos, m31, m32));
    }

    /// <summary>
    /// Creates a transform that scales points away from the origin.
    /// </summary>
    /// <param name="scale">The horizontal and vertical scale factors. A negative factor mirrors that axis.</param>
    /// <returns>A scaling.</returns>
    public static Transform CreateScale(Vector2 scale) => new(Matrix3x2.CreateScale(scale));

    /// <summary>
    /// Creates a transform that scales points away from the origin, by the same factor on both axes.
    /// </summary>
    /// <param name="scale">The scale factor.</param>
    /// <returns>A uniform scaling.</returns>
    public static Transform CreateScale(float scale) => new(Matrix3x2.CreateScale(scale));

    /// <summary>
    /// Creates a transform that moves points by a displacement.
    /// </summary>
    /// <param name="displacement">The displacement.</param>
    /// <returns>A translation.</returns>
    public static Transform CreateTranslation(Vector2 displacement) => new(Matrix3x2.CreateTranslation(displacement));

    /// <inheritdoc/>
    public bool Equals(Transform other) => Matrix.Equals(other.Matrix);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Transform other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => Matrix.GetHashCode();

    /// <summary>
    /// Determines whether this transform is within <paramref name="tolerance"/> of another on every component of the matrix.
    /// </summary>
    /// <param name="other">The transform to compare with.</param>
    /// <param name="tolerance">The largest difference allowed on each component.</param>
    /// <returns><see langword="true"/> if every component is within <paramref name="tolerance"/>; otherwise, <see langword="false"/>.</returns>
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
    /// Returns the components of the matrix as <c>(m11, m12, m21, m22, m31, m32)</c>, using the current culture.
    /// </summary>
    /// <remarks>
    /// The last two are the translation.
    /// </remarks>
    /// <returns>The formatted transform.</returns>
    public override string ToString() => ToString(null, null);

    /// <inheritdoc/>
    public string ToString(string? format, IFormatProvider? formatProvider)
        => GeometryFormatter.ToString(this, format, formatProvider);

    /// <summary>
    /// Applies this transform to a point.
    /// </summary>
    /// <param name="point">The point.</param>
    /// <returns>The transformed point.</returns>
    public Point TransformPoint(Point point) => (Point)Vector2.Transform((Vector2)point, Matrix);

    /// <summary>
    /// Computes the smallest axis-aligned rectangle containing a rectangle after this transform.
    /// </summary>
    /// <param name="rect">The rectangle.</param>
    /// <returns>
    /// The bounding rectangle of the four transformed corners. With a rotation or a shear it is larger than the
    /// transformed shape it contains. An empty rectangle comes back unchanged.
    /// </returns>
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
    /// Applies this transform to a displacement, ignoring the translation.
    /// </summary>
    /// <remarks>
    /// A displacement has no position, so moving it does nothing. Only the rotation, scale and shear apply.
    /// Use it for velocities and directions.
    /// </remarks>
    /// <param name="vector">The displacement.</param>
    /// <returns>The transformed displacement.</returns>
    public Vector2 TransformVector(Vector2 vector) => Vector2.TransformNormal(vector, Matrix);

    /// <summary>
    /// Splits this transform into a translation, a rotation and a scale.
    /// </summary>
    /// <remarks>
    /// Fails on a shear, which a scale that differs on the two axes makes when it applies after a rotation. A mirror
    /// comes out as a negative vertical scale.
    /// </remarks>
    /// <param name="translation">When this method returns <see langword="true"/>, the translation; otherwise, <see cref="Point.Zero"/>.</param>
    /// <param name="rotation">When this method returns <see langword="true"/>, the rotation, clockwise on screen; otherwise, <see cref="Angle.Zero"/>.</param>
    /// <param name="scale">When this method returns <see langword="true"/>, the scale; otherwise, <see cref="Vector2.One"/>.</param>
    /// <returns><see langword="true"/> if the transform has no shear; otherwise, <see langword="false"/>.</returns>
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
    /// Computes the transform that undoes this one.
    /// </summary>
    /// <remarks>
    /// Fails when the transform flattens space, such as a scale of zero on an axis. Many points land on the
    /// same spot, so there is no way back.
    /// </remarks>
    /// <param name="inverse">When this method returns <see langword="true"/>, the inverse; otherwise, <see cref="Identity"/>.</param>
    /// <returns><see langword="true"/> if the transform can be undone; otherwise, <see langword="false"/>.</returns>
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
