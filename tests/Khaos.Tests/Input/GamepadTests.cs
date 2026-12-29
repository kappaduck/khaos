// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class GamepadTests
{
    private const GamepadButton OutOfRange = (GamepadButton)40;

    private readonly Gamepad _gamepad = new(2);

    [Test]
    public async Task SeatShouldBeWhereTheGamepadSits()
    {
        int index = _gamepad.Seat;

        await index.Should().BeEqualTo(2);
    }

    [Test]
    public async Task ConnectedShouldBeFalseBeforeAGamepadTakesTheSeat()
    {
        bool connected = _gamepad.Connected;

        await connected.Should().BeFalse();
    }

    [Test]
    public async Task ConnectedShouldBeTrueOnceAGamepadTakesTheSeat()
    {
        _gamepad.Connect();

        bool connected = _gamepad.Connected;

        await connected.Should().BeTrue();
    }

    [Test]
    public async Task ConnectedShouldBeFalseOnceTheGamepadLeaves()
    {
        _gamepad.Connect();
        _gamepad.Disconnect();

        bool connected = _gamepad.Connected;

        await connected.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeFalseBeforeAnyButton()
    {
        bool down = _gamepad.IsDown(GamepadButton.South);

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeTrueWhileTheButtonIsHeld()
    {
        _gamepad.Press(GamepadButton.South);

        bool down = _gamepad.IsDown(GamepadButton.South);

        await down.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldBeFalseForAnotherButton()
    {
        _gamepad.Press(GamepadButton.South);

        bool down = _gamepad.IsDown(GamepadButton.East);

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeFalseOnceTheButtonIsReleased()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.Release(GamepadButton.South);

        bool down = _gamepad.IsDown(GamepadButton.South);

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldStayTrueOnceTheFrameEnds()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.EndFrame();

        bool down = _gamepad.IsDown(GamepadButton.South);

        await down.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldBeFalseForAButtonOutOfRange()
    {
        _gamepad.Press(OutOfRange);

        bool down = _gamepad.IsDown(OutOfRange);

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeTrueForTheLastButton()
    {
        _gamepad.Press(GamepadButton.Misc6);

        bool down = _gamepad.IsDown(GamepadButton.Misc6);

        await down.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldBeFalseOnceTheGamepadLeaves()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.Disconnect();

        bool down = _gamepad.IsDown(GamepadButton.South);

        await down.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeFalseBeforeAnyButton()
    {
        bool pressed = _gamepad.WasPressed(GamepadButton.South);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeFalseAfterAPause()
    {
        _gamepad.Press(GamepadButton.South);

        _gamepad.ForgetPresses();
        bool pressed = _gamepad.WasPressed(GamepadButton.South);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeFalseInTheFirstStepAfterAPause()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.ForgetPresses();
        _gamepad.BeginStep();

        bool pressed = _gamepad.WasPressed(GamepadButton.South);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeTrueInTheFrameOfThePress()
    {
        _gamepad.Press(GamepadButton.South);

        bool pressed = _gamepad.WasPressed(GamepadButton.South);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseOnceTheFrameEnds()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.EndFrame();

        bool pressed = _gamepad.WasPressed(GamepadButton.South);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeTrueForAPressShorterThanAFrame()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.Release(GamepadButton.South);

        bool pressed = _gamepad.WasPressed(GamepadButton.South);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeTrueInTheFirstStepAfterThePress()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.EndFrame();
        _gamepad.BeginStep();

        bool pressed = _gamepad.WasPressed(GamepadButton.South);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseInTheSecondStep()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.BeginStep();
        _gamepad.EndStep();
        _gamepad.BeginStep();

        bool pressed = _gamepad.WasPressed(GamepadButton.South);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldReadTheFrameAgainOnceTheStepEnds()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.BeginStep();
        _gamepad.EndStep();

        bool pressed = _gamepad.WasPressed(GamepadButton.South);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseBeforeAnyButton()
    {
        bool released = _gamepad.WasReleased(GamepadButton.South);

        await released.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseWhileTheButtonIsHeld()
    {
        _gamepad.Press(GamepadButton.South);

        bool released = _gamepad.WasReleased(GamepadButton.South);

        await released.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldBeTrueInTheFrameOfTheRelease()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.Release(GamepadButton.South);

        bool released = _gamepad.WasReleased(GamepadButton.South);

        await released.Should().BeTrue();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseOnceTheFrameEnds()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.Release(GamepadButton.South);
        _gamepad.EndFrame();

        bool released = _gamepad.WasReleased(GamepadButton.South);

        await released.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldBeTrueInTheFirstStepAfterTheRelease()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.Release(GamepadButton.South);
        _gamepad.EndFrame();
        _gamepad.BeginStep();

        bool released = _gamepad.WasReleased(GamepadButton.South);

        await released.Should().BeTrue();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseInTheSecondStep()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.Release(GamepadButton.South);
        _gamepad.BeginStep();
        _gamepad.EndStep();
        _gamepad.BeginStep();

        bool released = _gamepad.WasReleased(GamepadButton.South);

        await released.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldStayTrueAfterAPause()
    {
        _gamepad.Press(GamepadButton.South);
        _gamepad.Release(GamepadButton.South);
        _gamepad.ForgetPresses();

        bool released = _gamepad.WasReleased(GamepadButton.South);

        await released.Should().BeTrue();
    }

    [Test]
    public async Task LeftStickShouldBeZeroBeforeTheStickMoves()
    {
        Vector2 stick = _gamepad.LeftStick;

        await stick.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task LeftStickShouldPointRightForAPositiveX()
    {
        _gamepad.Move(GamepadAxis.LeftX, 1f);

        Vector2 stick = _gamepad.LeftStick;

        await stick.Should().BeEqualTo(Vector2.UnitX);
    }

    [Test]
    public async Task LeftStickShouldPointDownForAPositiveY()
    {
        _gamepad.Move(GamepadAxis.LeftY, 1f);

        Vector2 stick = _gamepad.LeftStick;

        await stick.Should().BeEqualTo(Vector2.UnitY);
    }

    [Test]
    public async Task LeftStickShouldBeZeroInsideTheDeadZone()
    {
        _gamepad.Move(GamepadAxis.LeftX, 0.1f);

        Vector2 stick = _gamepad.LeftStick;

        await stick.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task LeftStickShouldNotFollowTheRightStick()
    {
        _gamepad.Move(GamepadAxis.RightX, 1f);

        Vector2 stick = _gamepad.LeftStick;

        await stick.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    [Arguments(GamepadAxis.LeftX)]
    [Arguments(GamepadAxis.LeftY)]
    public async Task LeftStickShouldBeZeroOnceTheGamepadLeaves(GamepadAxis axis)
    {
        _gamepad.Move(axis, 1f);
        _gamepad.Disconnect();

        Vector2 stick = _gamepad.LeftStick;

        await stick.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task RightStickShouldPointRightForAPositiveX()
    {
        _gamepad.Move(GamepadAxis.RightX, 1f);

        Vector2 stick = _gamepad.RightStick;

        await stick.Should().BeEqualTo(Vector2.UnitX);
    }

    [Test]
    public async Task RightStickShouldPointDownForAPositiveY()
    {
        _gamepad.Move(GamepadAxis.RightY, 1f);

        Vector2 stick = _gamepad.RightStick;

        await stick.Should().BeEqualTo(Vector2.UnitY);
    }

    [Test]
    public async Task RightStickShouldBeZeroInsideTheDeadZone()
    {
        _gamepad.Move(GamepadAxis.RightY, -0.1f);

        Vector2 stick = _gamepad.RightStick;

        await stick.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task RightStickShouldNotFollowTheLeftStick()
    {
        _gamepad.Move(GamepadAxis.LeftX, 1f);

        Vector2 stick = _gamepad.RightStick;

        await stick.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    [Arguments(GamepadAxis.RightX)]
    [Arguments(GamepadAxis.RightY)]
    public async Task RightStickShouldBeZeroOnceTheGamepadLeaves(GamepadAxis axis)
    {
        _gamepad.Move(axis, 1f);
        _gamepad.Disconnect();

        Vector2 stick = _gamepad.RightStick;

        await stick.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task LeftTriggerShouldBeZeroBeforeTheTriggerMoves()
    {
        float trigger = _gamepad.LeftTrigger;

        await trigger.Should().BeZero();
    }

    [Test]
    public async Task LeftTriggerShouldFollowTheTrigger()
    {
        _gamepad.Move(GamepadAxis.LeftTrigger, 0.5f);

        float trigger = _gamepad.LeftTrigger;

        await trigger.Should().BeEqualTo(0.5f);
    }

    [Test]
    public async Task LeftTriggerShouldBeZeroOnceTheGamepadLeaves()
    {
        _gamepad.Move(GamepadAxis.LeftTrigger, 0.5f);
        _gamepad.Disconnect();

        float trigger = _gamepad.LeftTrigger;

        await trigger.Should().BeZero();
    }

    [Test]
    public async Task RightTriggerShouldFollowTheTrigger()
    {
        _gamepad.Move(GamepadAxis.RightTrigger, 0.75f);

        float trigger = _gamepad.RightTrigger;

        await trigger.Should().BeEqualTo(0.75f);
    }

    [Test]
    public async Task RightTriggerShouldBeZeroOnceTheGamepadLeaves()
    {
        _gamepad.Move(GamepadAxis.RightTrigger, 0.75f);
        _gamepad.Disconnect();

        float trigger = _gamepad.RightTrigger;

        await trigger.Should().BeZero();
    }

    [Test]
    public async Task DeadZoneShouldBeFifteenPercentByDefault()
    {
        float deadZone = _gamepad.DeadZone;

        await deadZone.Should().BeEqualTo(0.15f);
    }

    [Test]
    public async Task DeadZoneShouldMoveWhereTheSticksStart()
    {
        _gamepad.Move(GamepadAxis.LeftX, 0.4f);

        _gamepad.DeadZone = 0.5f;

        await _gamepad.LeftStick.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task DeadZoneShouldAcceptZero()
    {
        _gamepad.Move(GamepadAxis.LeftX, 0.05f);

        _gamepad.DeadZone = 0f;

        await _gamepad.LeftStick.Should().BeEqualTo(new Vector2(0.05f, 0f));
    }

    [Test]
    public async Task DeadZoneShouldThrowBelowZero()
    {
        await Assert.That(() => _gamepad.DeadZone = -0.1f)
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task DeadZoneShouldThrowAboveNinetyFivePercent()
    {
        await Assert.That(() => _gamepad.DeadZone = 0.96f)
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task DeadZoneShouldRejectWhatIsNotANumber()
    {
        float positiveNaN = BitConverter.Int32BitsToSingle(0x7FC00000);

        await Assert.That(() => _gamepad.DeadZone = positiveNaN)
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task RumbleStrengthShouldBeFullByDefault()
    {
        float strength = _gamepad.RumbleStrength;

        await strength.Should().BeEqualTo(1f);
    }

    [Test]
    [Arguments(-0.1f)]
    [Arguments(1.1f)]
    [Arguments(float.NaN)]
    public async Task RumbleStrengthShouldRejectWhatIsNotBetweenZeroAndOne(float strength)
    {
        await Assert.That(() => _gamepad.RumbleStrength = strength)
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }
}
