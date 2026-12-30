// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputStepEveryTests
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
    [Arguments(Scancode.D, 1, 0)]
    [Arguments(Scancode.S, 0, 1)]
    public async Task StepEveryShouldGoAtOnce(Scancode key, int x, int y)
    {
        _input.Press(key);
        _input.BeginFrame(Quarter);

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(x, y));
    }

    [Test]
    public async Task StepEveryShouldSeeATapShorterThanAFrame()
    {
        _input.Press(Scancode.D);
        _input.Release(Scancode.D);
        _input.BeginFrame(Quarter);

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(1, 0));
    }

    [Test]
    [Arguments(Scancode.D)]
    [Arguments(Scancode.S)]
    public async Task StepEveryShouldWaitForTheInterval(Scancode key)
    {
        _input.Press(key);
        _input.BeginFrame(Quarter);

        Frame();

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    [Arguments(Scancode.D, 1, 0)]
    [Arguments(Scancode.S, 0, 1)]
    public async Task StepEveryShouldGoAgainOnceTheIntervalIsOver(Scancode key, int x, int y)
    {
        _input.Press(key);
        _input.BeginFrame(Quarter);

        Frame();
        Frame();

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(x, y));
    }

    [Test]
    [Arguments(Scancode.D)]
    [Arguments(Scancode.S)]
    public async Task StepEveryShouldGoOnceForEachInterval(Scancode key)
    {
        _input.Press(key);
        _input.BeginFrame(Quarter);

        Frame();
        Frame();
        Frame();

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    [Arguments(Scancode.D)]
    [Arguments(Scancode.S)]
    public async Task StepEveryShouldStopOnceTheKeyIsReleased(Scancode key)
    {
        _input.Press(key);
        _input.BeginFrame(Quarter);

        Frame();

        _input.Release(key);

        Frame();

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    [Arguments(Scancode.D, 1, 0)]
    [Arguments(Scancode.S, 0, 1)]
    public async Task StepEveryShouldCountInFixedSteps(Scancode key, int x, int y)
    {
        _input.Press(key);
        _input.BeginStep(Quarter);

        _input.EndStep();
        _input.BeginStep(Quarter);

        _input.EndStep();
        _input.BeginStep(Quarter);

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(x, y));
    }

    [Test]
    [Arguments(Scancode.D)]
    [Arguments(Scancode.S)]
    public async Task StepEveryShouldWaitForTheIntervalInFixedSteps(Scancode key)
    {
        _input.Press(key);
        _input.BeginStep(Quarter);

        _input.EndStep();
        _input.BeginStep(Quarter);

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepEveryShouldCountFromTheRebindForAKeyHeldSinceBefore()
    {
        _input.Press(Scancode.Right);
        _input.BeginFrame(Quarter);

        Move.Rebind(InputBinding.Keys(Scancode.Left, Scancode.Right, Scancode.Up, Scancode.Down));
        Frame();

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepEveryShouldCountFromTheRebindInFixedStepsToo()
    {
        _input.Press(Scancode.Right);
        _input.BeginStep(Quarter);

        Move.Rebind(InputBinding.Keys(Scancode.Left, Scancode.Right, Scancode.Up, Scancode.Down));

        _input.EndStep();
        _input.BeginStep(Quarter);

        InputStep step = Move.StepEvery(_half);

        await step.Should().BeEqualTo(new InputStep(0, 0));
    }

    [Test]
    public async Task StepEveryShouldRefuseAnIntervalOfZero()
    {
        InputStick move = Move;

        await Assert.That(() => move.StepEvery(TimeSpan.Zero))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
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
}
