// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Allocations.Tests.Input;

internal sealed class InputActionsAllocationTests
{
    private readonly TestInput _input = new();

    public InputActionsAllocationTests()
    {
        _input.Connect(0);
        _input.Connect(1);
        _input.Press(Scancode.W);
        _input.Press(Scancode.D);
        _input.Press(1, GamepadButton.South);
        _input.Push(1, GamepadAxis.LeftX, 0.5f);
    }

    [Test]
    public async Task IsDownShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Everyone, static actions => actions.Button(TestInput.Jump).IsDown);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task WasPressedShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Everyone, static actions => actions.Button(TestInput.Jump).WasPressed);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task WasReleasedShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Everyone, static actions => actions.Button(TestInput.Jump).WasReleased);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ValueOfAnAxisShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Everyone, static actions => actions.Axis(TestInput.Turn).Value);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ValueOfAStickShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Everyone, static actions => actions.Stick(TestInput.Move).Value);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task BindingsShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Everyone, static actions => actions.Button(TestInput.Jump).Bindings.Length);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task NameShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Everyone, static actions => actions.Button(TestInput.Jump).Name);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ActionsOfAPlayerShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Table, static table => table.Players[1].Actions.Button(TestInput.Jump).IsDown);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ForEachOverThePlayersShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Table, static table =>
        {
            int down = 0;

            foreach (PlayerInput player in table.Players)
                down += player.Actions.Button(TestInput.Jump).IsDown ? 1 : 0;

            return down;
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ApplyShouldNotAllocateForAKey()
    {
        Event pressed = new(new KeyPressed(Scancode.Space));

        long allocated = Allocated.By((_input.Table, pressed), static state => state.Table.Apply(in state.pressed));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ApplyShouldNotAllocateForAButtonOfAGamepad()
    {
        Event pressed = new(new GamepadButtonPressed(1, GamepadButton.East));

        long allocated = Allocated.By((_input.Table, pressed), static state => state.Table.Apply(in state.pressed));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ApplyShouldNotAllocateForAnEventThatIsNotInput()
    {
        Event resized = new(new WindowFocusLost());

        long allocated = Allocated.By((_input.Table, resized), static state => state.Table.Apply(in state.resized));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task EndStepShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Table, static table =>
        {
            table.BeginStep(1f / 60);
            table.EndStep();
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task EndFrameShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Table, static table => table.EndFrame());

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task AnyPressedShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Everyone, static actions => actions.AnyPressed);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task HeldForShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Everyone, static actions => actions.Button(TestInput.Jump).HeldFor);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task StepShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Everyone, static actions => actions.Stick(TestInput.Move).Step);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task StepEveryShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Everyone, static actions => actions.Stick(TestInput.Move).StepEvery(TimeSpan.FromSeconds(1)));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task BeginFrameShouldNotAllocate()
    {
        long allocated = Allocated.By(_input.Table, static table => table.BeginFrame(1f / 60));

        await allocated.Should().BeZero();
    }
}
