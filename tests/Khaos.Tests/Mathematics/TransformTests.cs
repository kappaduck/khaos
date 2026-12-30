// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TUnit.Core.Executors;

namespace KappaDuck.Khaos.Tests.Mathematics;

internal sealed partial class TransformTests
{
    private const float Tolerance = 1e-4f;

    [Test]
    public async Task IdentityShouldLeaveAPointUnchanged()
    {
        Point point = Transform.Identity.TransformPoint(new Point(3f, -7f));

        await point.Should().BeEqualTo(new Point(3f, -7f));
    }

    [Test]
    public async Task DefaultShouldCollapseEveryPointOntoTheOrigin()
    {
        Transform unset = default;

        Point point = unset.TransformPoint(new Point(3f, -7f));

        await point.Should().BeEqualTo(Point.Zero);
    }

    [Test]
    public async Task DefaultShouldNotBeTheIdentity()
    {
        Transform unset = default;

        bool equal = unset == Transform.Identity;

        await equal.Should().BeFalse();
    }

    [Test]
    public async Task CreateTranslationShouldMoveAPoint()
    {
        Point point = Transform.CreateTranslation(new Vector2(10f, 20f)).TransformPoint(new Point(1f, 2f));

        await point.Should().BeEqualTo(new Point(11f, 22f));
    }

    [Test]
    public async Task CreateScaleShouldMultiplyEachAxisByItsFactor()
    {
        Point point = Transform.CreateScale(new Vector2(2f, 3f)).TransformPoint(new Point(4f, 5f));

        await point.Should().BeEqualTo(new Point(8f, 15f));
    }

    [Test]
    public async Task UniformScalingShouldMultiplyBothAxesByTheSameFactor()
    {
        Point point = Transform.CreateScale(2f).TransformPoint(new Point(4f, 5f));

        await point.Should().BeEqualTo(new Point(8f, 10f));
    }

    [Test]
    [Arguments(0f, 1f, 0f)]
    [Arguments(90f, 0f, 1f)]
    [Arguments(180f, -1f, 0f)]
    [Arguments(270f, 0f, -1f)]
    public async Task CreateRotationShouldTurnClockwiseOnScreen(float degrees, float expectedX, float expectedY)
    {
        Point point = Transform.CreateRotation(Angle.FromDegrees(degrees)).TransformPoint(new Point(1f, 0f));

        await point.IsApproximately(new Point(expectedX, expectedY), Tolerance).Should().BeTrue();
    }

    [Test]
    [Arguments(0f, 1f, 0f)]
    [Arguments(90f, 0f, 1f)]
    [Arguments(180f, -1f, 0f)]
    [Arguments(270f, 0f, -1f)]
    [Arguments(-90f, 0f, -1f)]
    [Arguments(450f, 0f, 1f)]
    public async Task CreateRotationShouldBeExactOnAQuarterTurn(float degrees, float cos, float sin)
    {
        Transform rotation = Transform.CreateRotation(Angle.FromDegrees(degrees));

        await rotation.Should().BeEqualTo(new Transform(new Matrix3x2(cos, sin, -sin, cos, 0f, 0f)));
    }

    [Test]
    [Arguments(30f)]
    [Arguments(90f)]
    [Arguments(180f)]
    [Arguments(-60f)]
    public async Task CreateRotationAroundACenterShouldKeepTheCenterInPlace(float degrees)
    {
        Point center = new(2f, 5f);

        Point point = Transform.CreateRotation(Angle.FromDegrees(degrees), center).TransformPoint(center);

        await point.IsApproximately(center, Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task CreateRotationAroundACenterShouldSwingAPointAroundIt()
    {
        Point point = Transform.CreateRotation(Angle.FromDegrees(90f), new Point(2f, 2f)).TransformPoint(new Point(3f, 2f));

        await point.IsApproximately(new Point(2f, 3f), Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task MultiplicationShouldApplyTheRightOperandFirst()
    {
        Transform rotateAfterMoving = Transform.CreateRotation(Angle.FromDegrees(90f)) * Transform.CreateTranslation(new Vector2(100f, 0f));

        Point point = rotateAfterMoving.TransformPoint(new Point(1f, 0f));

        await point.IsApproximately(new Point(0f, 101f), Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task SwappingTheOperandsShouldChangeTheResult()
    {
        Transform moveAfterRotating = Transform.CreateTranslation(new Vector2(100f, 0f)) * Transform.CreateRotation(Angle.FromDegrees(90f));

        Point point = moveAfterRotating.TransformPoint(new Point(1f, 0f));

        await point.IsApproximately(new Point(100f, 1f), Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task CreateShouldPlaceTheOriginExactlyAtThePosition()
    {
        Transform sprite = Transform.Create(new Point(100f, 50f), Angle.FromDegrees(30f), new Vector2(2f, 2f), new Point(8f, 8f));
        Point pivot = sprite.TransformPoint(new Point(8f, 8f));

        await pivot.IsApproximately(new Point(100f, 50f), Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task CreateShouldScaleThenMoveWithoutRotation()
    {
        Transform sprite = Transform.Create(new Point(10f, 10f), Angle.Zero, new Vector2(3f, 4f));

        await sprite.TransformPoint(new Point(2f, 1f)).Should().BeEqualTo(new Point(16f, 14f));
    }

    [Test]
    public async Task CreateShouldBeExactOnAQuarterTurn()
    {
        Transform tile = Transform.Create(new Point(100f, 50f), Angle.FromDegrees(90f), Vector2.One, new Point(16f, 16f));

        await tile.TransformPoint(new Point(32f, 0f)).Should().BeEqualTo(new Point(116f, 66f));
    }

    [Test]
    public async Task TransformVectorShouldIgnoreTheTranslation()
    {
        Transform transform = Transform.Create(new Point(500f, 500f), Angle.FromDegrees(90f), new Vector2(2f, 2f));

        Vector2 velocity = transform.TransformVector(new Vector2(1f, 0f));

        await Vector2.Distance(velocity, new Vector2(0f, 2f)).Should().BeLessThan(Tolerance);
    }

    [Test]
    [Arguments(45f, -7.071068f, 0f)]
    [Arguments(135f, -14.142136f, -7.071068f)]
    [Arguments(225f, -7.071068f, -14.142136f)]
    [Arguments(315f, 0f, -7.071068f)]
    public async Task TransformRectShouldGiveTheBoundsOfTheRotatedCorners(float degrees, float expectedX, float expectedY)
    {
        Rect bounds = Transform.CreateRotation(Angle.FromDegrees(degrees)).TransformRect(new Rect(0f, 0f, 10f, 10f));
        float diagonal = 10f * MathF.Sqrt(2f);

        await bounds.IsApproximately(new Rect(expectedX, expectedY, diagonal, diagonal), Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task TransformRectShouldMoveTheRectWithTheTranslation()
    {
        Rect bounds = Transform.CreateTranslation(new Vector2(5f, -3f)).TransformRect(new Rect(1f, 2f, 10f, 20f));

        await bounds.Should().BeEqualTo(new Rect(6f, -1f, 10f, 20f));
    }

    [Test]
    public async Task TransformRectShouldKeepTheBoundsOrderedWhenMirrored()
    {
        Rect bounds = Transform.CreateScale(new Vector2(-1f, 1f)).TransformRect(new Rect(1f, 2f, 10f, 20f));

        await bounds.Should().BeEqualTo(new Rect(-11f, 2f, 10f, 20f));
    }

    [Test]
    public async Task TransformRectShouldKeepAnEmptyRectangleEmpty()
    {
        Rect empty = new(0f, 0f, -10f, -10f);

        Rect bounds = Transform.Identity.TransformRect(empty);

        await bounds.IsEmpty.Should().BeTrue();
    }

    [Test]
    public async Task TryInvertShouldReturnTrueForAnInvertibleTransform()
    {
        Transform sprite = Transform.Create(new Point(120f, -40f), Angle.FromDegrees(33f), new Vector2(2f, 3f));

        bool inverted = sprite.TryInvert(out _);

        await inverted.Should().BeTrue();
    }

    [Test]
    public async Task TryInvertShouldUndoTheTransform()
    {
        Transform sprite = Transform.Create(new Point(120f, -40f), Angle.FromDegrees(33f), new Vector2(2f, 3f));
        Point start = new(7f, 9f);

        sprite.TryInvert(out Transform inverse);
        Point back = inverse.TransformPoint(sprite.TransformPoint(start));

        await back.IsApproximately(start, 1e-3f).Should().BeTrue();
    }

    [Test]
    public async Task TryInvertShouldReturnFalseWhenAnAxisIsFlattened()
    {
        bool inverted = Transform.CreateScale(new Vector2(0f, 1f)).TryInvert(out _);

        await inverted.Should().BeFalse();
    }

    [Test]
    public async Task TryInvertShouldGiveTheIdentityWhenItFails()
    {
        Transform.CreateScale(new Vector2(0f, 1f)).TryInvert(out Transform inverse);

        await inverse.Should().BeEqualTo(Transform.Identity);
    }

    [Test]
    public async Task TryDecomposeShouldReturnTrueForATransformFromCreate()
    {
        Transform sprite = Transform.Create(new Point(120f, -40f), Angle.FromDegrees(33f), new Vector2(2f, 3f));

        bool decomposed = sprite.TryDecompose(out _, out _, out _);

        await decomposed.Should().BeTrue();
    }

    [Test]
    public async Task TryDecomposeShouldRecoverTheTranslation()
    {
        Transform sprite = Transform.Create(new Point(120f, -40f), Angle.FromDegrees(33f), new Vector2(2f, 3f));

        sprite.TryDecompose(out Point translation, out _, out _);

        await translation.IsApproximately(new Point(120f, -40f), Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task TryDecomposeShouldRecoverTheRotation()
    {
        Transform sprite = Transform.Create(new Point(120f, -40f), Angle.FromDegrees(33f), new Vector2(2f, 3f));

        sprite.TryDecompose(out _, out Angle rotation, out _);

        await rotation.Degrees.Should().BeCloseTo(33f, 1e-3f);
    }

    [Test]
    public async Task TryDecomposeShouldRecoverTheScale()
    {
        Transform sprite = Transform.Create(new Point(120f, -40f), Angle.FromDegrees(33f), new Vector2(2f, 3f));

        sprite.TryDecompose(out _, out _, out Vector2 scale);

        await Vector2.Distance(scale, new Vector2(2f, 3f)).Should().BeLessThan(Tolerance);
    }

    [Test]
    public async Task TryDecomposeShouldReportAMirrorAsANegativeVerticalScale()
    {
        Transform.CreateScale(new Vector2(-2f, 3f)).TryDecompose(out _, out _, out Vector2 scale);

        await scale.Y.Should().BeLessThan(0f);
    }

    [Test]
    public async Task TryDecomposeShouldRecoverTheRotationWhenTheHorizontalScaleIsZero()
    {
        Transform card = Transform.Create(new Point(120f, -40f), Angle.FromDegrees(90f), new Vector2(0f, 3f));

        card.TryDecompose(out _, out Angle rotation, out _);

        await rotation.Degrees.Should().BeCloseTo(90f, 1e-3f);
    }

    [Test]
    [Arguments(2f, 3f)]
    [Arguments(-2f, 3f)]
    [Arguments(2f, -3f)]
    [Arguments(0f, 3f)]
    [Arguments(0f, -3f)]
    [Arguments(2f, 0f)]
    public async Task TryDecomposeShouldGiveThePartsThatRebuildTheTransform(float scaleX, float scaleY)
    {
        Transform sprite = Transform.Create(new Point(120f, -40f), Angle.FromDegrees(33f), new Vector2(scaleX, scaleY));

        sprite.TryDecompose(out Point translation, out Angle rotation, out Vector2 scale);
        Transform rebuilt = Transform.Create(translation, rotation, scale);

        await rebuilt.IsApproximately(sprite, Tolerance).Should().BeTrue();
    }

    [Test]
    public async Task TryDecomposeShouldReturnFalseForANonUniformScaleAfterARotation()
    {
        Transform sheared = Transform.CreateScale(new Vector2(2f, 1f)) * Transform.CreateRotation(Angle.FromDegrees(45f));

        bool decomposed = sheared.TryDecompose(out _, out _, out _);

        await decomposed.Should().BeFalse();
    }

    [Test]
    public async Task TryDecomposeShouldGiveNeutralValuesWhenItFails()
    {
        Transform sheared = Transform.CreateScale(new Vector2(2f, 1f)) * Transform.CreateRotation(Angle.FromDegrees(45f));

        sheared.TryDecompose(out Point translation, out Angle rotation, out Vector2 scale);

        await (translation, rotation, scale).Should().BeEqualTo((Point.Zero, Angle.Zero, Vector2.One));
    }

    [Test]
    public async Task EqualsShouldReturnTrueForTheSameTransform()
    {
        Transform translation = Transform.CreateTranslation(new Vector2(3f, 4f));

        bool result = translation.Equals(Transform.CreateTranslation(new Vector2(3f, 4f)));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsShouldReturnFalseForAnotherTransform()
    {
        Transform translation = Transform.CreateTranslation(new Vector2(3f, 4f));

        bool result = translation.Equals(Transform.CreateTranslation(new Vector2(3f, 5f)));

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsShouldTreatNaNAsEqualToNaN()
    {
        Transform translation = Transform.CreateTranslation(new Vector2(float.NaN, 0f));

        bool result = translation.Equals(Transform.CreateTranslation(new Vector2(float.NaN, 0f)));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnTrueForTheSameTransformBoxed()
    {
        Transform translation = Transform.CreateTranslation(new Vector2(3f, 4f));
        object boxed = Transform.CreateTranslation(new Vector2(3f, 4f));

        bool result = translation.Equals(boxed);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForNull()
    {
        Transform translation = Transform.CreateTranslation(new Vector2(3f, 4f));

        bool result = translation.Equals(null);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForAnotherType()
    {
        Transform translation = Transform.CreateTranslation(new Vector2(3f, 4f));
        object matrix = translation.Matrix;

        bool result = translation.Equals(matrix);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task GetHashCodeShouldMatchForEqualTransforms()
    {
        int expected = Transform.CreateTranslation(new Vector2(3f, 4f)).GetHashCode();

        int hash = Transform.CreateTranslation(new Vector2(3f, 4f)).GetHashCode();

        await hash.Should().BeEqualTo(expected);
    }

    [Test]
    public async Task EqualityShouldReturnTrueForTheSameTransform()
    {
        Transform translation = Transform.CreateTranslation(new Vector2(3f, 4f));

        bool result = translation == Transform.CreateTranslation(new Vector2(3f, 4f));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualityShouldReturnFalseForAnotherTransform()
    {
        bool result = Transform.CreateTranslation(new Vector2(3f, 4f)) == Transform.CreateTranslation(new Vector2(3f, 5f));

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualityShouldTreatNaNAsEqualToNaN()
    {
        Transform translation = Transform.CreateTranslation(new Vector2(float.NaN, 0f));

        bool result = translation == Transform.CreateTranslation(new Vector2(float.NaN, 0f));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityShouldReturnTrueForAnotherTransform()
    {
        bool result = Transform.CreateTranslation(new Vector2(3f, 4f)) != Transform.CreateTranslation(new Vector2(3f, 5f));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityShouldReturnFalseForTheSameTransform()
    {
        Transform translation = Transform.CreateTranslation(new Vector2(3f, 4f));

        bool result = translation != Transform.CreateTranslation(new Vector2(3f, 4f));

        await result.Should().BeFalse();
    }

    [Test]
    public async Task IsApproximatelyShouldReturnTrueForATransformExactlyAtTheTolerance()
    {
        Transform transform = new(new Matrix3x2(1.5f, 2.5f, 3.5f, 4.5f, 5.5f, 6.5f));

        bool result = transform.IsApproximately(new Transform(new Matrix3x2(1f, 3f, 3f, 5f, 5f, 7f)), 0.5f);

        await result.Should().BeTrue();
    }

    [Test]
    [Arguments(1.2f, 2f, 3f, 4f, 5f, 6f)]
    [Arguments(1f, 2.2f, 3f, 4f, 5f, 6f)]
    [Arguments(1f, 2f, 3.2f, 4f, 5f, 6f)]
    [Arguments(1f, 2f, 3f, 4.2f, 5f, 6f)]
    [Arguments(1f, 2f, 3f, 4f, 5.2f, 6f)]
    [Arguments(1f, 2f, 3f, 4f, 5f, 6.2f)]
    public async Task IsApproximatelyShouldReturnFalseForATransformOutsideTheTolerance(float m11, float m12, float m21, float m22, float m31, float m32)
    {
        Transform transform = new(new Matrix3x2(1f, 2f, 3f, 4f, 5f, 6f));

        bool result = transform.IsApproximately(new Transform(new Matrix3x2(m11, m12, m21, m22, m31, m32)), 0.1f);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task ToStringShouldWriteEveryComponentOfTheMatrix()
    {
        Transform transform = new(new Matrix3x2(1.5f, 2f, 3f, 4f, 5f, 6f));

        string result = transform.ToString(null, CultureInfo.InvariantCulture);

        await result.Should().BeEqualTo("(1.5, 2, 3, 4, 5, 6)");
    }

    [Test]
    [Culture("fr-CA")]
    public async Task ToStringShouldUseTheCurrentCulture()
    {
        string result = new Transform(new Matrix3x2(1.5f, 2f, 3f, 4f, 5f, 6f)).ToString();

        await result.Should().BeEqualTo("(1,5; 2; 3; 4; 5; 6)");
    }

    [Test]
    public async Task ToStringShouldApplyTheFormatToEachComponent()
    {
        string result = string.Create(CultureInfo.InvariantCulture, $"{new Transform(new Matrix3x2(1.5f, 2f, 3f, 4f, 5f, 6f)):F1}");

        await result.Should().BeEqualTo("(1.5, 2.0, 3.0, 4.0, 5.0, 6.0)");
    }

    [Test]
    public async Task TryFormatShouldWriteTheSameTextAsToString()
    {
        Transform value = new(new Matrix3x2(1.5f, 2f, 3f, 4f, 5f, 6f));
        CultureInfo culture = CultureInfo.GetCultureInfo("fr-CA");
        char[] buffer = new char[64];

        value.TryFormat(buffer, out int written, default, culture);

        await new string(buffer, 0, written).Should().BeEqualTo(value.ToString(null, culture));
    }

    [Test]
    public async Task TryFormatShouldReturnFalseWhenTheDestinationIsTooSmall()
    {
        Transform value = new(new Matrix3x2(1.5f, 2f, 3f, 4f, 5f, 6f));
        char[] buffer = new char[4];

        bool result = value.TryFormat(buffer, out int written, default, CultureInfo.InvariantCulture);

        await result.Should().BeFalse();
        await written.Should().BeZero();
    }

    [Test]
    public async Task TryFormatUtf8ShouldWriteTheSameTextAsToString()
    {
        byte[] buffer = new byte[64];

        new Transform(new Matrix3x2(1.5f, 2f, 3f, 4f, 5f, 6f)).TryFormat(buffer, out int written, default, CultureInfo.GetCultureInfo("fr-CA"));

        await Encoding.UTF8.GetString(buffer, 0, written).Should().BeEqualTo("(1,5; 2; 3; 4; 5; 6)");
    }

    [Test]
    public async Task MatrixShouldRoundTripThroughTheConstructor()
    {
        Matrix3x2 matrix = Matrix3x2.CreateRotation(0.3f) * Matrix3x2.CreateTranslation(5f, 6f);

        Transform transform = new(matrix);

        await transform.Matrix.Should().BeEqualTo(matrix);
    }

    [Test]
    public async Task SerializeShouldGiveTheTransformBack()
    {
        Transform transform = Transform.Create(new Point(1f, 2f), Angle.FromDegrees(30f), new Vector2(2f, 3f));

        string json = JsonSerializer.Serialize(transform, TransformJsonContext.Default.Transform);

        await JsonSerializer.Deserialize(json, TransformJsonContext.Default.Transform).Should().BeEqualTo(transform);
    }

    [Test]
    public async Task DeserializeShouldReadTheMatrixFields()
    {
        const string json = """{"Matrix":{"M11":1,"M12":2,"M21":3,"M22":4,"M31":5,"M32":6}}""";

        Transform transform = JsonSerializer.Deserialize(json, TransformJsonContext.Default.Transform);

        await transform.Should().BeEqualTo(new Transform(new Matrix3x2(1f, 2f, 3f, 4f, 5f, 6f)));
    }

    [JsonSourceGenerationOptions(IncludeFields = true)]
    [JsonSerializable(typeof(Transform))]
    private sealed partial class TransformJsonContext : JsonSerializerContext;
}
