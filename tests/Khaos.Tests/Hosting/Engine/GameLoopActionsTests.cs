// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameLoopActionsTests : IDisposable
{
    private const short FullyPushed = 32767;

    private static readonly Event _spacePressed = new(new KeyPressed(Scancode.Space));

    private readonly SteppedClock _clock = new();
    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);

    private readonly InputDevices _input = TestEngine.DevicesWith(
        new GamepadSeats(),
        InputActionDefinition.Button("Jump", Scancode.Space, GamepadButton.South),
        InputActionDefinition.Stick("Move", InputBinding.Keys(Scancode.A, Scancode.D, Scancode.W, Scancode.S), GamepadStick.Left));

    private readonly RunningLoop _loop;

    public GameLoopActionsTests()
    {
        _loop = TestEngine.Start(_game, _input, _clock);
    }

    private InputButton Jump => _input.Actions.Button(0);

    private InputStick Move => _input.Actions.Stick(1);

    public void Dispose()
    {
        _loop.Dispose();
        GameMetadata.Clear();
    }

    [Test]
    public async Task DispatchShouldUpdateTheActionsBeforeOnEvent()
    {
        bool downInOnEvent = false;
        _game.OnEvent(Any()).Callback(() => downInOnEvent = Jump.IsDown);

        _loop.Dispatch(in _spacePressed);

        await downInOnEvent.Should().BeTrue();
    }

    [Test]
    public async Task IterateShouldLetFixedUpdateSeeAPressOfTheAction()
    {
        bool pressed = false;
        _game.FixedUpdate(Any()).Callback(() => pressed |= Jump.WasPressed);

        _loop.Dispatch(in _spacePressed);
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);

        _ = _loop.Iterate();

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task IterateShouldLetOnlyOneFixedStepSeeAPressOfTheAction()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += Jump.WasPressed ? 1 : 0);

        _loop.Dispatch(in _spacePressed);
        _clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);

        _ = _loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldForgetAPressOfTheActionMadeWhileTheClockIsStopped()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += Jump.WasPressed ? 1 : 0);

        _game.Object.Clock.Speed = 0f;

        _loop.Dispatch(in _spacePressed);
        _ = _loop.Iterate();

        _game.Object.Clock.Speed = 1f;
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);

        _ = _loop.Iterate();

        await stepsWithPress.Should().BeZero();
    }

    [Test]
    public async Task IterateShouldForgetAPressOfTheActionOnceItsFrameEnds()
    {
        bool pressed = true;
        _game.Update(Any()).Callback(() => pressed = Jump.WasPressed);

        _loop.Dispatch(in _spacePressed);

        _ = _loop.Iterate();
        _ = _loop.Iterate();

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task ReceiveShouldPressTheActionWithTheKeyboard()
    {
        _loop.Dispatch(in _spacePressed);

        await Jump.IsDown.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldPressTheSameActionWithAGamepad()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        plugged.Press(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(_loop);

        await Jump.IsDown.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldReleaseTheActionOfAGamepadUnpluggedWithItsButtonHeld()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        plugged.Press(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(_loop);

        plugged.Detach();
        VirtualGamepad.DeliverEventsTo(_loop);

        await Jump.IsDown.Should().BeFalse();
    }

    [Test]
    public async Task ReceiveShouldMoveTheStickActionWithAGamepad()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        plugged.Move(GamepadAxis.LeftX, FullyPushed);
        VirtualGamepad.DeliverEventsTo(_loop);

        await Move.Value.Should().BeEqualTo(Vector2.UnitX);
    }

    [Test]
    public async Task ReceiveShouldGiveTheActionOfASecondGamepadToTheSecondPlayer()
    {
        using VirtualGamepad first = VirtualGamepad.AttachTo(_loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(_loop);

        second.Press(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(_loop);

        await _input.Players[1].Actions.Button(0).IsDown.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldKeepTheActionOfASecondGamepadFromTheFirstPlayer()
    {
        using VirtualGamepad first = VirtualGamepad.AttachTo(_loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(_loop);

        second.Press(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(_loop);

        await _input.Players[0].Actions.Button(0).IsDown.Should().BeFalse();
    }

    [Test]
    public async Task IterateShouldCountHowLongAnActionIsHeldInItsSteps()
    {
        float held = 0f;
        _game.FixedUpdate(Any()).Callback(() => held = Jump.HeldFor);

        _loop.Dispatch(in _spacePressed);
        _clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);

        _ = _loop.Iterate();

        await held.Should().BeEqualTo(1f / 60);
    }

    [Test]
    public async Task IterateShouldCountHowLongAnActionIsHeldInItsFrames()
    {
        float held = 0f;
        float delta = 0f;
        _game.Update(Any()).Callback(time => (held, delta) = (Jump.HeldFor, time.Delta));

        _loop.Dispatch(in _spacePressed);
        _ = _loop.Iterate();

        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        await held.Should().BeEqualTo(delta);
    }
}
