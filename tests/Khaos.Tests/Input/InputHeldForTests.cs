// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputHeldForTests
{
    private const float Quarter = 0.25f;

    private readonly TestInput _input = new();

    private InputButton Jump => _input.Everyone.Button(TestInput.Jump);

    private void Frame()
    {
        _input.EndFrame();
        _input.BeginFrame(Quarter);
    }

    private void Step()
    {
        _input.EndStep();
        _input.BeginStep(Quarter);
    }

    [Test]
    public async Task HeldForShouldBeZeroBeforeAnyInput()
    {
        float held = Jump.HeldFor;

        await held.Should().BeZero();
    }

    [Test]
    public async Task HeldForShouldBeZeroInTheFrameOfThePress()
    {
        _input.Press(Scancode.Space);
        _input.BeginFrame(Quarter);

        float held = Jump.HeldFor;

        await held.Should().BeZero();
    }

    [Test]
    public async Task HeldForShouldGrowWithTheFrames()
    {
        _input.Press(Scancode.Space);
        _input.BeginFrame(Quarter);
        Frame();
        Frame();

        float held = Jump.HeldFor;

        await held.Should().BeEqualTo(0.5f);
    }

    [Test]
    public async Task HeldForShouldGrowWithTheSteps()
    {
        _input.Press(Scancode.Space);
        _input.BeginStep(Quarter);
        Step();
        Step();

        float held = Jump.HeldFor;

        await held.Should().BeEqualTo(0.5f);
    }

    [Test]
    public async Task HeldForShouldStillBeThereInTheFrameOfTheRelease()
    {
        _input.Press(Scancode.Space);
        _input.BeginFrame(Quarter);
        Frame();
        _input.EndFrame();
        _input.Release(Scancode.Space);
        _input.BeginFrame(Quarter);

        float held = Jump.HeldFor;

        await held.Should().BeEqualTo(0.5f);
    }

    [Test]
    public async Task HeldForShouldBeZeroOnceTheFrameOfTheReleaseEnds()
    {
        _input.Press(Scancode.Space);
        _input.BeginFrame(Quarter);
        Frame();
        _input.Release(Scancode.Space);
        Frame();

        float held = Jump.HeldFor;

        await held.Should().BeZero();
    }

    [Test]
    public async Task HeldForShouldStartAgainWithTheNextPress()
    {
        _input.Press(Scancode.Space);
        _input.BeginFrame(Quarter);
        Frame();
        _input.Release(Scancode.Space);
        Frame();
        _input.Press(Scancode.Space);

        float held = Jump.HeldFor;

        await held.Should().BeZero();
    }

    [Test]
    public async Task HeldForShouldStayStillWhileTheClockIsStopped()
    {
        _input.Press(Scancode.Space);
        _input.BeginFrame(Quarter);
        Frame();
        _input.EndFrame();
        _input.BeginFrame(0f);

        float held = Jump.HeldFor;

        await held.Should().BeEqualTo(Quarter);
    }

    [Test]
    public async Task HeldForShouldGoOnWhenASecondBindingTakesOver()
    {
        _input.Connect(0);
        _input.Press(Scancode.Space);
        _input.BeginFrame(Quarter);
        Frame();
        _input.Press(0, GamepadButton.South);
        _input.Release(Scancode.Space);
        Frame();

        float held = Jump.HeldFor;

        await held.Should().BeEqualTo(0.5f);
    }

    [Test]
    public async Task HeldForShouldStartAtZeroForAKeyHeldSinceBeforeARebind()
    {
        _input.Press(Scancode.Enter);
        Jump.Rebind(Scancode.Enter);

        float held = Jump.HeldFor;

        await held.Should().BeZero();
    }

    [Test]
    public async Task HeldForShouldCountFromTheRebindForAKeyHeldSinceBefore()
    {
        _input.Press(Scancode.Enter);
        _input.BeginFrame(Quarter);

        Frame();
        Jump.Rebind(Scancode.Enter);
        Frame();

        float held = Jump.HeldFor;

        await held.Should().BeEqualTo(Quarter);
    }

    [Test]
    public async Task HeldForShouldCountFromTheRebindInFixedStepsToo()
    {
        _input.Press(Scancode.Enter);
        _input.BeginStep(Quarter);

        Step();
        Jump.Rebind(Scancode.Enter);
        Step();

        float held = Jump.HeldFor;

        await held.Should().BeEqualTo(Quarter);
    }

    [Test]
    public async Task HeldForOfAPlayerShouldCountItsOwnPress()
    {
        _input.Connect(1);
        _input.Press(1, GamepadButton.South);

        _input.BeginFrame(Quarter);
        Frame();

        float held = _input.Table.Players[1].Actions.Button(TestInput.Jump).HeldFor;

        await held.Should().BeEqualTo(Quarter);
    }

    [Test]
    public async Task HeldForOfAPlayerShouldIgnoreThePressOfAnother()
    {
        _input.Connect(0);
        _input.Connect(1);

        _input.Press(0, GamepadButton.South);
        _input.BeginFrame(Quarter);

        Frame();
        _input.Press(1, GamepadButton.South);
        Frame();

        float held = _input.Table.Players[0].Actions.Button(TestInput.Jump).HeldFor;

        await held.Should().BeEqualTo(0.5f);
    }

    [Test]
    public async Task HeldForShouldStartAtZeroForAPressThatAPauseForgot()
    {
        _input.Press(Scancode.Space);
        _input.BeginFrame(Quarter);
        _input.Release(Scancode.Space);
        Frame();
        _input.Press(Scancode.Space);
        _input.ForgetPresses();

        float held = Jump.HeldFor;

        await held.Should().BeZero();
    }
}
