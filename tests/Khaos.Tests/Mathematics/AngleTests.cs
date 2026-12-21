// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TUnit.Core.Executors;

namespace KappaDuck.Khaos.Tests.Mathematics;

internal sealed partial class AngleTests
{
    private const float Tolerance = 1e-4f;

    [Test]
    public async Task FromDegreesShouldStoreTheAngleInRadians()
    {
        Angle angle = Angle.FromDegrees(180f);

        await angle.Radians.Should().BeCloseTo(MathF.PI, Tolerance);
    }

    [Test]
    public async Task FromRadiansShouldKeepTheValue()
    {
        Angle angle = Angle.FromRadians(MathF.PI / 2f);

        await angle.Radians.Should().BeEqualTo(MathF.PI / 2f);
    }

    [Test]
    public async Task DegreesShouldConvertFromRadians()
    {
        Angle angle = Angle.FromRadians(MathF.PI / 2f);

        await angle.Degrees.Should().BeCloseTo(90f, Tolerance);
    }

    [Test]
    public async Task SinShouldBeTheSineOfTheAngle()
    {
        Angle angle = Angle.FromDegrees(30f);

        await angle.Sin.Should().BeCloseTo(0.5f, Tolerance);
    }

    [Test]
    public async Task CosShouldBeTheCosineOfTheAngle()
    {
        Angle angle = Angle.FromDegrees(60f);

        await angle.Cos.Should().BeCloseTo(0.5f, Tolerance);
    }

    [Test]
    public async Task TanShouldBeTheTangentOfTheAngle()
    {
        Angle angle = Angle.FromDegrees(45f);

        await angle.Tan.Should().BeCloseTo(1f, Tolerance);
    }

    [Test]
    [Arguments(450f, 90f)]
    [Arguments(-90f, 270f)]
    [Arguments(360f, 0f)]
    [Arguments(0f, 0f)]
    [Arguments(-720f, 0f)]
    public async Task NormalizeShouldWrapIntoZeroToFullTurn(float degrees, float expected)
    {
        Angle normalized = Angle.FromDegrees(degrees).Normalize();

        await normalized.Degrees.Should().BeCloseTo(expected, Tolerance);
    }

    [Test]
    public async Task NormalizeShouldNotReturnAFullTurnForATinyNegativeAngle()
    {
        Angle normalized = Angle.FromRadians(-1e-9f).Normalize();

        await normalized.Radians.Should().BeLessThan(float.Tau);
    }

    [Test]
    [Arguments(270f, -90f)]
    [Arguments(180f, -180f)]
    [Arguments(-180f, -180f)]
    [Arguments(90f, 90f)]
    [Arguments(-190f, 170f)]
    public async Task NormalizeSignedShouldWrapIntoHalfTurns(float degrees, float expected)
    {
        Angle normalized = Angle.FromDegrees(degrees).NormalizeSigned();

        await normalized.Degrees.Should().BeCloseTo(expected, Tolerance);
    }

    [Test]
    [Arguments(1f)]
    [Arguments(-0.1f)]
    [Arguments(-0.001f)]
    [Arguments(-1e-7f)]
    public async Task NormalizeSignedShouldKeepAnAngleAlreadyInTheRange(float radians)
    {
        Angle normalized = Angle.FromRadians(radians).NormalizeSigned();

        await normalized.Radians.Should().BeEqualTo(radians);
    }

    [Test]
    public async Task NormalizeSignedShouldKeepNaN()
    {
        Angle normalized = Angle.FromRadians(float.NaN).NormalizeSigned();

        await float.IsNaN(normalized.Radians).Should().BeTrue();
    }

    [Test]
    public async Task IsApproximatelyShouldWrapAroundAFullTurn()
    {
        bool result = Angle.FromDegrees(359.9f).IsApproximately(Angle.FromDegrees(0.1f), Angle.FromDegrees(0.5f));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task IsApproximatelyShouldReturnFalseForAnglesFurtherThanTheTolerance()
    {
        bool result = Angle.FromDegrees(10f).IsApproximately(Angle.FromDegrees(12f), Angle.FromDegrees(1f));

        await result.Should().BeFalse();
    }

    [Test]
    public async Task IsApproximatelyShouldIgnoreTheSignOfTheTolerance()
    {
        bool result = Angle.FromDegrees(10f).IsApproximately(Angle.FromDegrees(12f), Angle.FromDegrees(-5f));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsShouldReturnTrueForTheSameAngle()
    {
        Angle angle = Angle.FromRadians(1f);

        bool result = angle.Equals(Angle.FromRadians(1f));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsShouldReturnFalseForAnAngleThatDiffersByTheSmallestAmount()
    {
        Angle angle = Angle.FromRadians(1f);

        bool result = angle.Equals(Angle.FromRadians(1f + 1e-6f));

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsShouldTellAFullTurnFromZero()
    {
        Angle turn = Angle.FromDegrees(360f);

        bool result = turn.Equals(Angle.Zero);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsShouldTreatNaNAsEqualToNaN()
    {
        Angle angle = Angle.FromRadians(float.NaN);

        bool result = angle.Equals(Angle.FromRadians(float.NaN));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsShouldReturnTrueForNegativeZero()
    {
        Angle angle = Angle.FromRadians(0f);

        bool result = angle.Equals(Angle.FromRadians(float.NegativeZero));

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnTrueForTheSameAngleBoxed()
    {
        Angle angle = Angle.FromRadians(1f);
        object boxed = Angle.FromRadians(1f);

        bool result = angle.Equals(boxed);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForNull()
    {
        Angle angle = Angle.FromRadians(1f);

        bool result = angle.Equals(null);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForAnotherType()
    {
        Angle angle = Angle.FromRadians(1f);
        object radians = 1f;

        bool result = angle.Equals(radians);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task GetHashCodeShouldMatchForEqualAngles()
    {
        int hash = Angle.FromDegrees(45f).GetHashCode();

        await hash.Should().BeEqualTo(Angle.FromDegrees(45f).GetHashCode());
    }

    [Test]
    public async Task GetHashCodeShouldMatchForZeroAndNegativeZero()
    {
        int hash = Angle.FromRadians(0f).GetHashCode();

        await hash.Should().BeEqualTo(Angle.FromRadians(float.NegativeZero).GetHashCode());
    }

    [Test]
    public async Task EqualityShouldReturnTrueForTheSameAngle()
    {
        Angle angle = Angle.FromRadians(1f);

        bool result = angle == Angle.FromRadians(1f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualityShouldReturnFalseForAnglesThatDifferByTheSmallestAmount()
    {
        bool result = Angle.FromRadians(1f) == Angle.FromRadians(1f + 1e-6f);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualityShouldTreatNaNAsEqualToNaN()
    {
        Angle angle = Angle.FromRadians(float.NaN);

        bool result = angle == Angle.FromRadians(float.NaN);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityShouldReturnTrueForDifferentAngles()
    {
        bool result = Angle.FromRadians(1f) != Angle.FromRadians(2f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityShouldReturnFalseForTheSameAngle()
    {
        Angle angle = Angle.FromRadians(1f);

        bool result = angle != Angle.FromRadians(1f);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task LessThanShouldReturnTrueForAnglesThatDifferByTheSmallestAmount()
    {
        bool result = Angle.FromRadians(1f) < Angle.FromRadians(1f + 1e-6f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task LessThanShouldReturnFalseForTheSameAngle()
    {
        Angle rightAngle = Angle.FromDegrees(90f);

        bool result = rightAngle < Angle.FromDegrees(90f);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task GreaterThanShouldReturnTrueForALargerAngle()
    {
        bool result = Angle.FromDegrees(90f) > Angle.FromDegrees(45f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task GreaterThanShouldReturnFalseForTheSameAngle()
    {
        Angle rightAngle = Angle.FromDegrees(90f);

        bool result = rightAngle > Angle.FromDegrees(90f);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task LessThanOrEqualShouldReturnTrueForTheSameAngle()
    {
        Angle rightAngle = Angle.FromDegrees(90f);

        bool result = rightAngle <= Angle.FromDegrees(90f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task LessThanOrEqualShouldReturnFalseForALargerAngle()
    {
        bool result = Angle.FromDegrees(90f) <= Angle.FromDegrees(45f);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task GreaterThanOrEqualShouldReturnTrueForTheSameAngle()
    {
        Angle rightAngle = Angle.FromDegrees(90f);

        bool result = rightAngle >= Angle.FromDegrees(90f);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task GreaterThanOrEqualShouldReturnFalseForASmallerAngle()
    {
        bool result = Angle.FromDegrees(45f) >= Angle.FromDegrees(90f);

        await result.Should().BeFalse();
    }

    [Test]
    [Arguments(1f, -1)]
    [Arguments(2f, 0)]
    [Arguments(3f, 1)]
    public async Task CompareToShouldGiveTheSignOfTheDifference(float radians, int expected)
    {
        int result = Angle.FromRadians(radians).CompareTo(Angle.FromRadians(2f));

        await Math.Sign(result).Should().BeEqualTo(expected);
    }

    [Test]
    public async Task AdditionShouldSumTheAngles()
    {
        Angle result = Angle.FromDegrees(30f) + Angle.FromDegrees(45f);

        await result.Degrees.Should().BeCloseTo(75f, Tolerance);
    }

    [Test]
    public async Task SubtractionShouldGiveTheDifference()
    {
        Angle result = Angle.FromDegrees(45f) - Angle.FromDegrees(30f);

        await result.Degrees.Should().BeCloseTo(15f, Tolerance);
    }

    [Test]
    public async Task NegationShouldTurnTheOtherWay()
    {
        Angle result = -Angle.FromDegrees(30f);

        await result.Degrees.Should().BeCloseTo(-30f, Tolerance);
    }

    [Test]
    public async Task MultiplyingByAScalarShouldScaleTheAngle()
    {
        Angle result = Angle.FromDegrees(30f) * 2f;

        await result.Degrees.Should().BeCloseTo(60f, Tolerance);
    }

    [Test]
    public async Task MultiplyingAScalarByAnAngleShouldScaleTheAngle()
    {
        Angle result = 3f * Angle.FromDegrees(30f);

        await result.Degrees.Should().BeCloseTo(90f, Tolerance);
    }

    [Test]
    public async Task DivisionShouldDivideTheAngle()
    {
        Angle result = Angle.FromDegrees(45f) / 3f;

        await result.Degrees.Should().BeCloseTo(15f, Tolerance);
    }

    [Test]
    public async Task DividingByZeroShouldGiveAnInfiniteAngle()
    {
        Angle result = Angle.FromDegrees(90f) / 0f;

        await float.IsPositiveInfinity(result.Radians).Should().BeTrue();
    }

    [Test]
    public async Task ToStringShouldWriteDegrees()
    {
        string result = Angle.FromDegrees(90f).ToString(null, CultureInfo.InvariantCulture);

        await result.Should().BeEqualTo("90°");
    }

    [Test]
    [Arguments(31f, "31°")]
    [Arguments(61f, "61°")]
    [Arguments(115f, "115°")]
    [Arguments(-31f, "-31°")]
    [Arguments(7.2f, "7.2°")]
    public async Task ToStringShouldHideTheRoundingOfTheRadians(float degrees, string expected)
    {
        string result = Angle.FromDegrees(degrees).ToString(null, CultureInfo.InvariantCulture);

        await result.Should().BeEqualTo(expected);
    }

    [Test]
    [Culture("fr-CA")]
    public async Task ToStringShouldUseTheCurrentCulture()
    {
        string result = Angle.FromDegrees(90.5f).ToString();

        await result.Should().BeEqualTo("90,5°");
    }

    [Test]
    public async Task ToStringShouldApplyTheFormatAndTheProvider()
    {
        string result = Angle.FromDegrees(90f).ToString("F1", CultureInfo.GetCultureInfo("fr-CA"));

        await result.Should().BeEqualTo("90,0°");
    }

    [Test]
    public async Task InterpolationShouldApplyTheFormat()
    {
        string result = string.Create(CultureInfo.InvariantCulture, $"{Angle.FromDegrees(90f):F1}");

        await result.Should().BeEqualTo("90.0°");
    }

    [Test]
    public async Task TryFormatUtf8ShouldWriteDegrees()
    {
        byte[] buffer = new byte[16];

        Angle.FromDegrees(90f).TryFormat(buffer, out int written, "F1", CultureInfo.InvariantCulture);

        await Encoding.UTF8.GetString(buffer, 0, written).Should().BeEqualTo("90.0°");
    }

    [Test]
    public async Task TryFormatUtf8ShouldHideTheRoundingOfTheRadians()
    {
        byte[] buffer = new byte[16];

        Angle.FromDegrees(31f).TryFormat(buffer, out int written, default, CultureInfo.InvariantCulture);

        await Encoding.UTF8.GetString(buffer, 0, written).Should().BeEqualTo("31°");
    }

    [Test]
    public async Task TryFormatUtf8ShouldReturnFalseWhenTheDegreeSignDoesNotFit()
    {
        byte[] buffer = new byte[3];

        bool result = Angle.FromDegrees(90f).TryFormat(buffer, out int written, default, CultureInfo.InvariantCulture);

        await result.Should().BeFalse();
        await written.Should().BeZero();
    }

    [Test]
    public async Task TryFormatUtf8ShouldReturnFalseWhenTheNumberDoesNotFit()
    {
        byte[] buffer = new byte[1];

        bool result = Angle.FromDegrees(90f).TryFormat(buffer, out _, default, CultureInfo.InvariantCulture);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task TryFormatShouldReturnFalseWhenTheNumberDoesNotFit()
    {
        char[] buffer = new char[1];

        bool result = Angle.FromDegrees(90f).TryFormat(buffer, out _, default, CultureInfo.InvariantCulture);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task TryFormatShouldReturnFalseWhenTheDestinationIsTooSmall()
    {
        char[] buffer = new char[2];

        bool result = Angle.FromDegrees(90f).TryFormat(buffer, out _, default, CultureInfo.InvariantCulture);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task TryFormatShouldWriteNothingWhenTheDestinationIsTooSmall()
    {
        char[] buffer = new char[2];

        Angle.FromDegrees(90f).TryFormat(buffer, out int written, default, CultureInfo.InvariantCulture);

        await written.Should().BeZero();
    }

    [Test]
    public async Task MoveTowardsShouldTurnByTheMaximumStep()
    {
        Angle turned = Angle.Zero.MoveTowards(Angle.FromDegrees(90f), Angle.FromDegrees(30f));

        await turned.Degrees.Should().BeCloseTo(30f, Tolerance);
    }

    [Test]
    public async Task MoveTowardsShouldStopOnTheTargetWithoutOvershooting()
    {
        Angle target = Angle.FromDegrees(90f);

        Angle turned = Angle.FromDegrees(80f).MoveTowards(target, Angle.FromDegrees(30f));

        await turned.Should().BeEqualTo(target);
    }

    [Test]
    public async Task MoveTowardsShouldTurnClockwiseAcrossZeroWhenThatIsShorter()
    {
        Angle turned = Angle.FromDegrees(350f).MoveTowards(Angle.FromDegrees(10f), Angle.FromDegrees(5f));

        await turned.Degrees.Should().BeCloseTo(355f, Tolerance);
    }

    [Test]
    public async Task MoveTowardsShouldTurnCounterClockwiseWhenThatIsShorter()
    {
        Angle turned = Angle.FromDegrees(10f).MoveTowards(Angle.FromDegrees(350f), Angle.FromDegrees(5f));

        await turned.Degrees.Should().BeCloseTo(5f, Tolerance);
    }

    [Test]
    public async Task MoveTowardsShouldTurnAwayForANegativeStep()
    {
        Angle turned = Angle.Zero.MoveTowards(Angle.FromDegrees(90f), Angle.FromDegrees(-30f));

        await turned.Degrees.Should().BeCloseTo(-30f, Tolerance);
    }

    [Test]
    [Arguments(160f)]
    [Arguments(180f)]
    [Arguments(200f)]
    public async Task MoveTowardsShouldStopAtTheOppositeAngleForANegativeStep(float degrees)
    {
        Angle turned = Angle.FromDegrees(degrees).MoveTowards(Angle.Zero, Angle.FromDegrees(-50f));

        await turned.Degrees.Should().BeCloseTo(180f, Tolerance);
    }

    [Test]
    public async Task LerpShouldGiveTheFirstAngleAtZero()
    {
        Angle from = Angle.FromDegrees(20f);

        Angle result = Angle.Lerp(from, Angle.FromDegrees(80f), 0f);

        await result.Should().BeEqualTo(from);
    }

    [Test]
    public async Task LerpShouldInterpolateBetweenTwoAngles()
    {
        Angle result = Angle.Lerp(Angle.FromDegrees(20f), Angle.FromDegrees(80f), 0.5f);

        await result.Degrees.Should().BeCloseTo(50f, Tolerance);
    }

    [Test]
    public async Task LerpShouldTakeTheShorterWayAcrossZero()
    {
        Angle result = Angle.Lerp(Angle.FromDegrees(350f), Angle.FromDegrees(10f), 0.5f);

        await result.IsApproximately(Angle.Zero, Angle.FromDegrees(Tolerance)).Should().BeTrue();
    }

    [Test]
    public async Task LerpShouldPointLikeTheSecondAngleAtOne()
    {
        Angle to = Angle.FromDegrees(10f);

        Angle result = Angle.Lerp(Angle.FromDegrees(350f), to, 1f);

        await result.IsApproximately(to, Angle.FromDegrees(Tolerance)).Should().BeTrue();
    }

    [Test]
    public async Task LerpShouldNotClampTheAmount()
    {
        Angle result = Angle.Lerp(Angle.Zero, Angle.FromDegrees(90f), 2f);

        await result.Degrees.Should().BeCloseTo(180f, Tolerance);
    }

    [Test]
    public async Task SerializeShouldWriteOnlyTheRadians()
    {
        string json = JsonSerializer.Serialize(Angle.FromRadians(1.5f), AngleJsonContext.Default.Angle);

        await json.Should().BeEqualTo("""{"Radians":1.5}""");
    }

    [Test]
    public async Task DeserializeShouldGiveTheAngleBack()
    {
        Angle angle = JsonSerializer.Deserialize("""{"Radians":1.5}""", AngleJsonContext.Default.Angle);

        await angle.Should().BeEqualTo(Angle.FromRadians(1.5f));
    }

    [JsonSerializable(typeof(Angle))]
    private sealed partial class AngleJsonContext : JsonSerializerContext;
}
