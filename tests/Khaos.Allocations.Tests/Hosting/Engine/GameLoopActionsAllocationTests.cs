// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL.Primitives;

namespace KappaDuck.Khaos.Allocations.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameLoopActionsAllocationTests : IDisposable
{
    private static readonly SDL_Event _keyDown = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, (int)Scancode.Space, 0));
    private static readonly SDL_Event _keyUp = new(new SDL_KeyboardEvent(SDL_EventType.KeyUp, (int)Scancode.Space, 0));

    private readonly InputDevices _input = TestEngine.DevicesWith(
        new GamepadSeats(),
        InputActionDefinition.Button("Jump", Scancode.Space, GamepadButton.South),
        InputActionDefinition.Button("Dash", Scancode.LeftShift, GamepadButton.East),
        InputActionDefinition.Axis("Steer", InputBinding.Keys(Scancode.A, Scancode.D), GamepadAxis.LeftX),
        InputActionDefinition.Stick("Move", InputBinding.Keys(Scancode.A, Scancode.D, Scancode.W, Scancode.S), GamepadStick.Left));

    private readonly SteppedClock _clock = new();

    private readonly RunningLoop _loop;
    private readonly VirtualGamepad _plugged;

    public GameLoopActionsAllocationTests()
    {
        SpyGame game = new() { OnDraw = static spy => ReadEveryAction(spy) };
        _loop = TestEngine.Start(game, _input, _clock);
        _plugged = VirtualGamepad.Attach();
        VirtualGamepad.DeliverEventsTo(_loop);
    }

    public void Dispose()
    {
        _plugged.Dispose();
        _loop.Dispose();
    }

    [Test]
    public async Task ReceiveShouldNotAllocateForAKeyBoundToAnAction()
    {
        long allocated = Allocated.By(_loop, static loop =>
        {
            loop.Receive(in _keyDown);
            loop.Receive(in _keyUp);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ReceiveShouldNotAllocateForAGamepadButtonBoundToAnAction()
    {
        SDL_Event down = new(new SDL_GamepadButtonEvent(SDL_EventType.GamepadButtonDown, _plugged.Id, (byte)GamepadButton.South));
        SDL_Event up = new(new SDL_GamepadButtonEvent(SDL_EventType.GamepadButtonUp, _plugged.Id, (byte)GamepadButton.South));

        long allocated = Allocated.By((_loop, down, up), static state =>
        {
            state._loop.Receive(in state.down);
            state._loop.Receive(in state.up);
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task IterateShouldNotAllocateForAFrameThatReadsEveryAction()
    {
        long allocated = Allocated.By((_loop, _clock), static state =>
        {
            state._clock.Advance(4 * SteppedClock.TicksPerStepAt60Hz);
            state._loop.Iterate();
        });

        await allocated.Should().BeZero();
    }

    private static void ReadEveryAction(SpyGame game)
    {
        InputActions actions = game.Actions;

        _ = actions.Button(0).WasPressed;
        _ = actions.Button(1).IsDown;
        _ = actions.Axis(2).Value;
        _ = actions.Stick(3).Value;
        _ = game.Players[1].Actions.Stick(3).Value;
    }
}
