// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputTwoSticksTests
{
    private const float Quarter = 0.25f;

    private readonly TestInput _input = new();

    public InputTwoSticksTests()
    {
        _input.Connect(0);
    }

    private InputStick Aim => _input.Everyone.Stick(TestInput.Aim);

    private InputStick Move => _input.Everyone.Stick(TestInput.Move);

    private void Frame()
    {
        _input.EndFrame();
        _input.BeginFrame(Quarter);
    }

    [Test]
    public async Task ValueShouldFollowItsOwnStick()
    {
        _input.Push(0, GamepadAxis.LeftX, 1f);
        _input.Push(0, GamepadAxis.RightY, 1f);

        Vector2 aim = Aim.Value;

        await aim.Should().BeEqualTo(Vector2.UnitY);
    }

    [Test]
    public async Task StepShouldFollowItsOwnStick()
    {
        _input.Push(0, GamepadAxis.RightX, 1f);

        InputStep aim = Aim.Step;

        await aim.Should().BeEqualTo(new InputStep(1, 0));
    }

    [Test]
    public async Task StepShouldIgnoreTheOtherStick()
    {
        _input.Push(0, GamepadAxis.RightX, 1f);

        InputStep move = Move.Step;

        await move.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepShouldBeSeenByOneFrameOnlyWhenBothSticksArePushed()
    {
        _input.Push(0, GamepadAxis.LeftX, 1f);
        _input.Push(0, GamepadAxis.RightX, 1f);

        Frame();

        InputStep aim = Aim.Step;

        await aim.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepShouldBeSeenByOneFixedStepOnlyWhenBothSticksArePushed()
    {
        _input.Push(0, GamepadAxis.LeftX, 1f);
        _input.Push(0, GamepadAxis.RightX, 1f);

        _input.BeginStep(Quarter);

        _input.EndStep();

        _input.BeginStep(Quarter);

        InputStep aim = Aim.Step;

        await aim.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepEveryShouldWaitForTheIntervalWhenBothSticksArePushed()
    {
        _input.Push(0, GamepadAxis.LeftX, 1f);
        _input.Push(0, GamepadAxis.RightX, 1f);

        _input.BeginFrame(Quarter);
        Frame();

        InputStep aim = Aim.StepEvery(TimeSpan.FromSeconds(0.5));

        await aim.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepEveryShouldWaitForTheIntervalInFixedStepsWhenBothSticksArePushed()
    {
        _input.Push(0, GamepadAxis.LeftX, 1f);
        _input.Push(0, GamepadAxis.RightX, 1f);

        _input.BeginStep(Quarter);

        _input.EndStep();

        _input.BeginStep(Quarter);

        InputStep aim = Aim.StepEvery(TimeSpan.FromSeconds(0.5));

        await aim.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepOfAPlayerShouldNotSeeTheStickOfAnother()
    {
        _input.Connect(1);
        _input.Push(1, GamepadAxis.RightX, 1f);

        InputStep aim = _input.Table.Players[0].Actions.Stick(TestInput.Aim).Step;

        await aim.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    [Arguments(0, 3)]
    [Arguments(3, 0)]
    public async Task StepShouldFollowTheRightStickThatPushesFurthestOfTwoGamepads(int held, int moved)
    {
        _input.Connect(3);

        _input.Push(held, GamepadAxis.RightX, 0.7f);
        _input.Push(moved, GamepadAxis.RightX, -0.65f);

        Frame();
        _input.Push(moved, GamepadAxis.RightX, -1f);

        InputStep aim = Aim.Step;

        await aim.Should().BeEqualTo(new InputStep(-1, 0));
    }
}
