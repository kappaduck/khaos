// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputStepTests
{
    private const float Quarter = 0.25f;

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
    [Arguments(Scancode.A, -1, 0)]
    [Arguments(Scancode.D, 1, 0)]
    [Arguments(Scancode.W, 0, -1)]
    [Arguments(Scancode.S, 0, 1)]
    public async Task StepShouldGoTheWayOfTheKeyThatGoesDown(Scancode key, int x, int y)
    {
        _input.Press(key);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(x, y));
    }

    [Test]
    [Arguments(Scancode.D)]
    [Arguments(Scancode.S)]
    public async Task StepShouldBeNoneWhileTheKeyIsHeld(Scancode key)
    {
        _input.Press(key);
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
    [Arguments(GamepadAxis.LeftX, -1f, -1, 0)]
    [Arguments(GamepadAxis.LeftX, 1f, 1, 0)]
    [Arguments(GamepadAxis.LeftY, -1f, 0, -1)]
    [Arguments(GamepadAxis.LeftY, 1f, 0, 1)]
    public async Task StepShouldFollowTheStickOfAGamepad(GamepadAxis axis, float value, int x, int y)
    {
        _input.Connect(0);
        _input.Push(0, axis, value);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(x, y));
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
    [Arguments(GamepadAxis.LeftX, 1, 0)]
    [Arguments(GamepadAxis.LeftY, 0, 1)]
    public async Task StepShouldCountAStickThatCameBack(GamepadAxis axis, int x, int y)
    {
        _input.Connect(0);
        _input.Push(0, axis, 1f);

        Frame();

        _input.Push(0, axis, 0f);
        _input.Push(0, axis, 1f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(x, y));
    }

    [Test]
    [Arguments(GamepadAxis.LeftX, -1, 0)]
    [Arguments(GamepadAxis.LeftY, 0, -1)]
    public async Task StepShouldCountAStickThatGoesStraightToTheOtherSide(GamepadAxis axis, int x, int y)
    {
        _input.Connect(0);
        _input.Push(0, axis, 1f);

        Frame();
        _input.Push(0, axis, -1f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(x, y));
    }

    [Test]
    [Arguments(GamepadButton.DPadLeft, -1, 0)]
    [Arguments(GamepadButton.DPadRight, 1, 0)]
    [Arguments(GamepadButton.DPadUp, 0, -1)]
    [Arguments(GamepadButton.DPadDown, 0, 1)]
    public async Task StepShouldFollowTheDirectionalPad(GamepadButton button, int x, int y)
    {
        _input.Connect(0);

        Move.Rebind(InputBinding.Buttons(GamepadButton.DPadLeft, GamepadButton.DPadRight, GamepadButton.DPadUp, GamepadButton.DPadDown));

        _input.Press(0, button);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(x, y));
    }

    [Test]
    [Arguments(Scancode.D)]
    [Arguments(Scancode.S)]
    public async Task StepShouldBeSeenByOneFixedStepOnly(Scancode key)
    {
        _input.Press(key);
        _input.BeginStep();

        _input.EndStep();
        _input.BeginStep();

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepOfAGamepadShouldBeSeenByOneFixedStepOnly()
    {
        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftX, 1f);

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
    public async Task StepShouldBeNoneInTheFirstFixedStepAfterAPause()
    {
        _input.Press(Scancode.D);

        _input.ForgetPresses();
        _input.BeginStep();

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
    public async Task StepShouldIgnoreASeatThatDoesNotExist()
    {
        await Assert.That(() => _input.Push(4, GamepadAxis.LeftX, 1f))
                    .ThrowsNothing();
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
    [Arguments(0, 1)]
    [Arguments(1, 0)]
    public async Task StepShouldFollowTheStickThatPushesFurthestOfTwoGamepads(int held, int moved)
    {
        _input.Connect(0);
        _input.Connect(1);

        _input.Push(held, GamepadAxis.LeftX, 0.7f);
        _input.Push(moved, GamepadAxis.LeftX, -0.65f);

        Frame();

        _input.Push(moved, GamepadAxis.LeftX, -1f);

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
    [Arguments(GamepadStick.Left, GamepadAxis.LeftX)]
    [Arguments(GamepadStick.Right, GamepadAxis.RightX)]
    public async Task RebindShouldFollowAStickThatItsDeadZoneBroughtBack(GamepadStick stick, GamepadAxis axis)
    {
        _input.Connect(0);
        _input.Gamepads[0].DeadZone = 0f;

        _input.Push(0, axis, 0.6f);
        _input.Gamepads[0].DeadZone = 0.55f;

        Move.Rebind(stick);

        Frame();
        _input.Push(0, axis, 1f);

        InputStep step = Move.Step;

        await step.Should().BeEqualTo(new InputStep(1, 0));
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
