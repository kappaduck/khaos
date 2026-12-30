// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputStepTests
{
    private const float Quarter = 0.25f;

    private static readonly TimeSpan _half = TimeSpan.FromSeconds(0.5);

    private readonly TestInput _input = new();

    private InputStick Move => _input.Everyone.Stick(TestInput.Move);

    private void Frame()
    {
        _input.EndFrame();
        _input.BeginFrame(Quarter);
    }

    [Test]
    public async Task StepShouldBeNoneBeforeAnyInput()
    {
        InputStep step = Move.Step;

        await step.Should().BeEqualTo(default);
    }

    [Test]
    public async Task StepShouldGoRightOnceTheRightKeyGoesDown()
    {
        _input.Press(Scancode.D);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(1, 0));
    }

    [Test]
    public async Task StepShouldGoUpWithANegativeY()
    {
        _input.Press(Scancode.W);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(0, -1));
    }

    [Test]
    public async Task StepShouldBeNoneWhileTheKeyIsHeld()
    {
        _input.Press(Scancode.D);
        Frame();

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepShouldGoTwoWaysForTwoKeysTogether()
    {
        _input.Press(Scancode.D);
        _input.Press(Scancode.S);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(1, 1));
    }

    [Test]
    public async Task StepShouldGoTheNewWayOnlyWhenASecondKeyGoesDown()
    {
        _input.Press(Scancode.D);

        Frame();
        _input.Press(Scancode.S);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(0, 1));
    }

    [Test]
    public async Task StepShouldSeeATapShorterThanAFrame()
    {
        _input.Press(Scancode.D);
        _input.Release(Scancode.D);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(1, 0));
    }

    [Test]
    public async Task StepShouldFollowTheStickOfAGamepad()
    {
        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftX, -1f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(-1, 0));
    }

    [Test]
    public async Task StepShouldIgnoreAStickPushedALittle()
    {
        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftX, 0.4f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepShouldNotCountAStickThatTrembles()
    {
        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftX, 0.65f);

        Frame();

        _input.Push(0, GamepadAxis.LeftX, 0.5f);
        _input.Push(0, GamepadAxis.LeftX, 0.65f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepShouldCountAStickThatCameBack()
    {
        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftX, 1f);

        Frame();

        _input.Push(0, GamepadAxis.LeftX, 0f);
        _input.Push(0, GamepadAxis.LeftX, 1f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(1, 0));
    }

    [Test]
    public async Task StepShouldCountAStickThatGoesStraightToTheOtherSide()
    {
        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftX, 1f);

        Frame();
        _input.Push(0, GamepadAxis.LeftX, -1f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(-1, 0));
    }

    [Test]
    public async Task StepShouldFollowTheDirectionalPad()
    {
        _input.Connect(0);

        Move.Rebind(InputBinding.Buttons(GamepadButton.DPadLeft, GamepadButton.DPadRight, GamepadButton.DPadUp, GamepadButton.DPadDown));

        _input.Press(0, GamepadButton.DPadDown);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(0, 1));
    }

    [Test]
    public async Task StepShouldBeSeenByOneFixedStepOnly()
    {
        _input.Press(Scancode.D);

        _input.BeginStep();
        _input.EndStep();
        _input.BeginStep();

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepShouldWaitForTheNextFixedStep()
    {
        _input.Press(Scancode.D);

        _input.EndFrame();
        _input.BeginStep();

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(1, 0));
    }

    [Test]
    public async Task StepShouldBeNoneAfterAPause()
    {
        _input.Press(Scancode.D);
        _input.ForgetPresses();

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepShouldNotCountAKeyHeldSinceBeforeARebind()
    {
        _input.Press(Scancode.Right);
        Move.Rebind(InputBinding.Keys(Scancode.Left, Scancode.Right, Scancode.Up, Scancode.Down));

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepOfAPlayerShouldFollowItsGamepad()
    {
        _input.Connect(1);
        _input.Push(1, GamepadAxis.LeftY, 1f);

        InputStep step = _input.Table.Players[1].Actions.Stick(TestInput.Move).Step;

        await step.Should().BeEqualTo(new InputStep(0, 1));
    }

    [Test]
    public async Task StepEveryShouldGoAtOnce()
    {
        _input.Press(Scancode.D);
        _input.BeginFrame(Quarter);

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(1, 0));
    }

    [Test]
    public async Task StepEveryShouldWaitForTheInterval()
    {
        _input.Press(Scancode.D);
        _input.BeginFrame(Quarter);
        Frame();

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepEveryShouldGoAgainOnceTheIntervalIsOver()
    {
        _input.Press(Scancode.D);
        _input.BeginFrame(Quarter);

        Frame();
        Frame();

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(1, 0));
    }

    [Test]
    public async Task StepEveryShouldGoOnceForEachInterval()
    {
        _input.Press(Scancode.D);
        _input.BeginFrame(Quarter);

        Frame();
        Frame();
        Frame();

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepEveryShouldStopOnceTheKeyIsReleased()
    {
        _input.Press(Scancode.D);
        _input.BeginFrame(Quarter);

        Frame();

        _input.Release(Scancode.D);

        Frame();

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepEveryShouldCountInFixedSteps()
    {
        _input.Press(Scancode.D);

        _input.BeginStep(Quarter);
        _input.EndStep();

        _input.BeginStep(Quarter);
        _input.EndStep();

        _input.BeginStep(Quarter);

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(1, 0));
    }

    [Test]
    public async Task StepEveryShouldRefuseAnIntervalOfZero()
    {
        InputStick move = Move;

        await Assert.That(() => move.StepEvery(TimeSpan.Zero))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task AdditionShouldMoveACell()
    {
        PointI cell = new(3, 5);

        cell += new InputStep(1, -1);

        await cell.Should().BeEqualTo(new PointI(4, 4));
    }

    [Test]
    public async Task Vector2ShouldBeTheSameMove()
    {
        Vector2 displacement = new InputStep(-1, 1);

        await displacement.Should().BeEqualTo(new Vector2(-1f, 1f));
    }

    [Test]
    public async Task StepShouldFollowTheRightStick()
    {
        _input.Connect(0);

        Move.Rebind(GamepadStick.Right);
        _input.Push(0, GamepadAxis.RightY, 1f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(0, 1));
    }

    [Test]
    public async Task StepShouldFollowTheStickThatPushesFurthestOfTwoGamepads()
    {
        _input.Connect(0);
        _input.Connect(1);

        _input.Push(0, GamepadAxis.LeftX, 0.7f);
        _input.Push(1, GamepadAxis.LeftX, -0.65f);

        Frame();

        _input.Push(1, GamepadAxis.LeftX, -1f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(-1, 0));
    }

    [Test]
    public async Task StepShouldCountAgainOnceTheGamepadIsPluggedBack()
    {
        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftX, 1f);

        _input.Disconnect(0);

        Frame();

        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftX, 1f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(1, 0));
    }

    [Test]
    public async Task StepShouldFollowAnActionDrivenByBothSticks()
    {
        _input.Connect(0);
        Move.Rebind(GamepadStick.Left, GamepadStick.Right);

        _input.Push(0, GamepadAxis.LeftX, 0.7f);
        _input.Push(0, GamepadAxis.RightX, -0.65f);

        Frame();
        _input.Push(0, GamepadAxis.RightX, -1f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(-1, 0));
    }

    [Test]
    public async Task RebindShouldFollowAStickThatItsDeadZoneBroughtBack()
    {
        _input.Connect(0);
        _input.Gamepads[0].DeadZone = 0f;

        _input.Push(0, GamepadAxis.LeftX, 0.6f);
        _input.Gamepads[0].DeadZone = 0.55f;

        Move.Rebind(GamepadStick.Left);

        Frame();

        _input.Push(0, GamepadAxis.LeftX, 1f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(1, 0));
    }

    [Test]
    public async Task StepEveryShouldStopOnceTheStickIsHalfwayToTheOtherSide()
    {
        _input.Connect(0);
        _input.Gamepads[0].DeadZone = 0f;

        _input.Push(0, GamepadAxis.LeftX, 0.8f);
        _input.Push(0, GamepadAxis.LeftX, -0.4f);

        Frame();
        Frame();

        InputStep step = Move.StepEvery(TimeSpan.FromSeconds(Quarter));

        await step.Should().BeEqualTo(default);
    }

    [Test]
    public async Task RebindShouldFollowAStickHalfwayBack()
    {
        _input.Connect(0);
        _input.Gamepads[0].DeadZone = 0f;

        Move.Rebind(GamepadStick.Right);

        _input.Push(0, GamepadAxis.LeftX, 0.7f);
        _input.Push(0, GamepadAxis.LeftX, 0.4f);

        Move.Rebind(GamepadStick.Left);
        Frame();

        _input.Push(0, GamepadAxis.LeftX, 0.7f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(1, 0));
    }
}
