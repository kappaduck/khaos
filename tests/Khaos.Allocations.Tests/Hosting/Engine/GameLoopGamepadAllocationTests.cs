// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL.Primitives;

namespace KappaDuck.Khaos.Allocations.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameLoopGamepadAllocationTests : IDisposable
{
    private const short HalfWay = 16384;

    private static readonly RumbleEffect _fade = RumbleEffect.Fade(1f, 0f, TimeSpan.FromMinutes(1));
    private static readonly TimeSpan _oneSecond = TimeSpan.FromSeconds(1);
    private static readonly RumbleEffect _pulses = RumbleEffect.Pulse(1f, TimeSpan.FromSeconds(0.25), 1000);

    private readonly SteppedClock _clock = new();
    private readonly SpyGame _game = new();

    private readonly RunningLoop _loop;
    private readonly VirtualGamepad _plugged;

    public GameLoopGamepadAllocationTests()
    {
        _loop = TestEngine.Start(_game, _clock);
        _plugged = VirtualGamepad.Attach();
        VirtualGamepad.DeliverEventsTo(_loop);
    }

    public void Dispose()
    {
        _plugged.Dispose();
        _loop.Dispose();
    }

    [Test]
    public async Task ReceiveShouldNotAllocateForAGamepadButton()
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
    public async Task ReceiveShouldNotAllocateForAGamepadStick()
    {
        SDL_Event moved = new(new SDL_GamepadAxisEvent(_plugged.Id, (byte)GamepadAxis.LeftX, HalfWay));

        long allocated = Allocated.By((_loop, moved), static state => state._loop.Receive(in state.moved));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task ReceiveShouldNotAllocateForAGamepadWithoutASeat()
    {
        SDL_Event down = new(new SDL_GamepadButtonEvent(SDL_EventType.GamepadButtonDown, uint.MaxValue, (byte)GamepadButton.South));

        long allocated = Allocated.By((_loop, down), static state => state._loop.Receive(in state.down));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task IterateShouldNotAllocateWithAGamepadConnected()
    {
        long allocated = Allocated.By((_loop, _clock), static state =>
        {
            state._clock.Advance(4 * SteppedClock.TicksPerStepAt60Hz);
            state._loop.Iterate();
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task IterateShouldNotAllocateWhileAFadePlays()
    {
        _game.Gamepads[0].Rumble(in _fade);

        long allocated = Allocated.By((_loop, _clock), static state =>
        {
            state._clock.Advance(SteppedClock.Frequency / 4);
            state._loop.Iterate();
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task IterateShouldNotAllocateWhilePulsesPlay()
    {
        _game.Gamepads[0].Rumble(in _pulses);

        long allocated = Allocated.By((_loop, _clock), static state =>
        {
            state._clock.Advance(SteppedClock.Frequency / 4);
            state._loop.Iterate();
        });

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task SetLightShouldNotAllocate()
    {
        long allocated = Allocated.By(_game.Gamepads[0], static gamepad => gamepad.SetLight(Color.Gold));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task RumbleShouldNotAllocate()
    {
        long allocated = Allocated.By((_game.Gamepads[0], _oneSecond), static state => state.Item1.Rumble(1f, 0.5f, state._oneSecond));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task RumbleShouldNotAllocateWithAnEffect()
    {
        long allocated = Allocated.By(_game.Gamepads[0], static gamepad => gamepad.Rumble(in _fade));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task RumbleTriggersShouldNotAllocate()
    {
        long allocated = Allocated.By((_game.Gamepads[0], _oneSecond), static state => state.Item1.RumbleTriggers(1f, 0.5f, state._oneSecond));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task StopRumbleShouldNotAllocate()
    {
        long allocated = Allocated.By(_game.Gamepads[0], static gamepad => gamepad.StopRumble());

        await allocated.Should().BeZero();
    }
}
