// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Allocations.Tests.Input;

internal sealed class GamepadAllocationTests
{
    private static readonly RumbleEffect _fade = RumbleEffect.Fade(1f, 0f, TimeSpan.FromMinutes(1));

    private readonly GamepadSeats _gamepads = new();

    [Test]
    public async Task IsDownShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads[0], static gamepad => gamepad.IsDown(GamepadButton.South));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task WasPressedShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads[0], static gamepad => gamepad.WasPressed(GamepadButton.South));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task WasReleasedShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads[0], static gamepad => gamepad.WasReleased(GamepadButton.South));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ForEachOverTheGamepadsShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads, static gamepads =>
        {
            int down = 0;

            foreach (Gamepad gamepad in gamepads)
                down += gamepad.IsDown(GamepadButton.South) ? 1 : 0;

            return down;
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task LeftStickShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads[0], static gamepad => gamepad.LeftStick);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task RightStickShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads[0], static gamepad => gamepad.RightStick);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task LeftTriggerShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads[0], static gamepad => gamepad.LeftTrigger);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task NameShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads[0], static gamepad => gamepad.Name);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task GetLabelShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads[0], static gamepad => gamepad.GetLabel(GamepadButton.South));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task RumbleShouldNotAllocateOnAnEmptySeat()
    {
        long allocated = Allocated.By(_gamepads[0], static gamepad => gamepad.Rumble(in _fade));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task IndexerShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads, static gamepads => gamepads[3]);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task FirstConnectedShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads, static gamepads => gamepads.FirstConnected);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ConnectedCountShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads, static gamepads => gamepads.ConnectedCount);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task GetEnumeratorShouldNotAllocateInAForeach()
    {
        long allocated = Allocated.By(_gamepads, static gamepads =>
        {
            int connected = 0;

            foreach (Gamepad gamepad in gamepads)
                connected += gamepad.Connected ? 1 : 0;

            return connected;
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ApplyShouldNotAllocateForAButton()
    {
        Event pressed = new(new GamepadButtonPressed(0, GamepadButton.South));

        long allocated = Allocated.By((_gamepads, pressed), static state => state._gamepads.Apply(in state.pressed));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ApplyShouldNotAllocateForAStick()
    {
        Event moved = new(new GamepadAxisMoved(0, GamepadAxis.LeftX, 0.5f));

        long allocated = Allocated.By((_gamepads, moved), static state => state._gamepads.Apply(in state.moved));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ApplyShouldNotAllocateWhenAGamepadComesAndLeaves()
    {
        Event connected = new(new GamepadConnected(0));
        Event disconnected = new(new GamepadDisconnected(0));

        long allocated = Allocated.By((_gamepads, connected, disconnected), static state =>
        {
            state._gamepads.Apply(in state.connected);
            state._gamepads.Apply(in state.disconnected);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task BeginStepShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads, static gamepads => gamepads.BeginStep());

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task EndStepShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads, static gamepads => gamepads.EndStep());

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task EndFrameShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads, static gamepads => gamepads.EndFrame());

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task AdvanceRumbleShouldNotAllocate()
    {
        long allocated = Allocated.By(_gamepads, static gamepads => gamepads.AdvanceRumble(0.016f));

        await allocated.Should().BeZero();
    }
}
