// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Mathematics;

internal sealed class Vector2ExtensionsTests
{
    private const float Tolerance = 1e-4f;

    [Test]
    public async Task UpShouldPointTowardTheTopOfTheScreen()
    {
        await Vector2.Up.Should().BeEqualTo(new Vector2(0f, -1f));
    }

    [Test]
    public async Task DownShouldPointTowardTheBottomOfTheScreen()
    {
        await Vector2.Down.Should().BeEqualTo(new Vector2(0f, 1f));
    }

    [Test]
    public async Task LeftShouldPointTowardNegativeX()
    {
        await Vector2.Left.Should().BeEqualTo(new Vector2(-1f, 0f));
    }

    [Test]
    public async Task RightShouldPointTowardPositiveX()
    {
        await Vector2.Right.Should().BeEqualTo(new Vector2(1f, 0f));
    }

    [Test]
    [Arguments(0f, 5f, 0f)]
    [Arguments(90f, 0f, 5f)]
    public async Task FromAngleShouldTurnClockwiseFromRight(float degrees, float expectedX, float expectedY)
    {
        Vector2 aim = Vector2.FromAngle(Angle.FromDegrees(degrees), 5f);

        await Vector2.Distance(aim, new Vector2(expectedX, expectedY)).Should().BeLessThan(Tolerance);
    }

    [Test]
    public async Task AngleOfDownShouldBeAQuarterTurnClockwise()
    {
        await Vector2.Down.Angle.Degrees.Should().BeCloseTo(90f, Tolerance);
    }

    [Test]
    public async Task AngleOfUpShouldBeAQuarterTurnCounterClockwise()
    {
        await Vector2.Up.Angle.Degrees.Should().BeCloseTo(-90f, Tolerance);
    }

    [Test]
    public async Task AngleBetweenShouldBePositiveWhenTurningClockwise()
    {
        Angle turn = Vector2.AngleBetween(Vector2.Right, Vector2.Down);

        await turn.Degrees.Should().BeCloseTo(90f, Tolerance);
    }

    [Test]
    public async Task AngleBetweenShouldBeNegativeWhenTurningCounterClockwise()
    {
        Angle turn = Vector2.AngleBetween(Vector2.Right, Vector2.Up);

        await turn.Degrees.Should().BeCloseTo(-90f, Tolerance);
    }

    [Test]
    public async Task PerpendicularClockwiseShouldTurnAQuarterTurnClockwise()
    {
        Vector2 turned = new Vector2(3f, 4f).PerpendicularClockwise;

        await turned.Should().BeEqualTo(new Vector2(-4f, 3f));
    }

    [Test]
    public async Task PerpendicularCounterClockwiseShouldTurnAQuarterTurnCounterClockwise()
    {
        Vector2 turned = new Vector2(3f, 4f).PerpendicularCounterClockwise;

        await turned.Should().BeEqualTo(new Vector2(4f, -3f));
    }

    [Test]
    public async Task RotateShouldAgreeWithATransformRotation()
    {
        Vector2 velocity = new(3f, 1f);
        Angle turn = Angle.FromDegrees(37f);

        Vector2 rotated = velocity.Rotate(turn);

        await Vector2.Distance(rotated, Transform.CreateRotation(turn).TransformVector(velocity)).Should().BeLessThan(Tolerance);
    }

    [Test]
    public async Task NormalizeOrZeroShouldGiveZeroForAZeroVector()
    {
        Vector2 direction = Vector2.Zero.NormalizeOrZero();

        await direction.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task NormalizeOrZeroShouldGiveAUnitVectorInTheSameDirection()
    {
        Vector2 direction = new Vector2(3f, 4f).NormalizeOrZero();

        await Vector2.Distance(direction, new Vector2(0.6f, 0.8f)).Should().BeLessThan(Tolerance);
    }

    [Test]
    public async Task ClampLengthShouldShortenALongVectorKeepingItsDirection()
    {
        Vector2 clamped = new Vector2(3f, 4f).ClampLength(2.5f);

        await Vector2.Distance(clamped, new Vector2(1.5f, 2f)).Should().BeLessThan(Tolerance);
    }

    [Test]
    public async Task ClampLengthShouldLeaveAShortVectorUnchanged()
    {
        Vector2 clamped = new Vector2(3f, 4f).ClampLength(6f);

        await clamped.Should().BeEqualTo(new Vector2(3f, 4f));
    }

    [Test]
    public async Task ClampLengthShouldRejectANegativeLength()
    {
        await Assert.That(() => new Vector2(1f, 1f).ClampLength(-1f))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task ClampLengthShouldRejectNaN()
    {
        await Assert.That(() => new Vector2(1f, 1f).ClampLength(float.NaN))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task ClampLengthShouldRejectANaNWithoutItsSignBit()
    {
        float positiveNaN = BitConverter.Int32BitsToSingle(0x7FC00000);

        await Assert.That(() => new Vector2(1f, 1f).ClampLength(positiveNaN))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task ClampLengthShouldSayThatNaNIsNotANumber()
    {
        ArgumentOutOfRangeException exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(static () => _ = new Vector2(1f, 1f).ClampLength(float.NaN));

        await exception.Message.Should().Contain("must be a number");
    }

    [Test]
    public async Task IsApproximatelyShouldReturnTrueForAVectorExactlyAtTheTolerance()
    {
        bool result = new Vector2(3.5f, 3.5f).IsApproximately(new Vector2(3f, 4f), 0.5f);

        await result.Should().BeTrue();
    }

    [Test]
    [Arguments(3.2f, 4f)]
    [Arguments(2.8f, 4f)]
    [Arguments(3f, 4.2f)]
    [Arguments(3f, 3.8f)]
    public async Task IsApproximatelyShouldReturnFalseForAVectorOutsideTheTolerance(float x, float y)
    {
        bool result = new Vector2(x, y).IsApproximately(new Vector2(3f, 4f), 0.1f);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task MoveTowardsShouldStepByTheMaximumDistance()
    {
        Vector2 moved = new Vector2(0f, 0f).MoveTowards(new Vector2(10f, 0f), 3f);

        await moved.Should().BeEqualTo(new Vector2(3f, 0f));
    }

    [Test]
    public async Task MoveTowardsShouldStopOnTheTargetWithoutOvershooting()
    {
        Vector2 moved = new Vector2(9f, 0f).MoveTowards(new Vector2(10f, 0f), 3f);

        await moved.Should().BeEqualTo(new Vector2(10f, 0f));
    }

    [Test]
    public async Task MoveTowardsShouldStayOnTheTargetOnceThere()
    {
        Vector2 target = new(10f, 0f);

        Vector2 moved = target.MoveTowards(target, 3f);

        await moved.Should().BeEqualTo(target);
    }

    [Test]
    public async Task MoveTowardsShouldMoveAwayForANegativeDistance()
    {
        Vector2 moved = new Vector2(0f, 0f).MoveTowards(new Vector2(10f, 0f), -3f);

        await moved.Should().BeEqualTo(new Vector2(-3f, 0f));
    }
}
