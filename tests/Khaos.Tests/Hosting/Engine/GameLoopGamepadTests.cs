// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameLoopGamepadTests : IDisposable
{
    private const short FullyPushed = 32767;

    private readonly SteppedClock _clock = new();
    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly GamepadSeats _gamepads = new();

    private readonly RunningLoop _loop;

    public GameLoopGamepadTests()
    {
        _loop = TestEngine.Start(_game, _gamepads, _clock);
    }

    public void Dispose()
    {
        _loop.Dispose();
        GameMetadata.Clear();
    }

    [Test]
    public async Task ReceiveShouldSeatAGamepadPluggedInMidGame()
    {
        using VirtualGamepad plugged = VirtualGamepad.Attach();
        VirtualGamepad.DeliverEventsTo(_loop);

        await _gamepads[0].Connected.Should().BeTrue();
    }

    [Test]
    public void ReceiveShouldTellTheGameAGamepadIsConnected()
    {
        using VirtualGamepad plugged = VirtualGamepad.Attach();
        VirtualGamepad.DeliverEventsTo(_loop);

        _game.OnEvent(static received => received is GamepadConnected { Seat: 0 }).WasCalled(Times.Once);
    }

    [Test]
    public async Task ReceiveShouldSeatASecondGamepadInTheNextSeat()
    {
        using VirtualGamepad first = VirtualGamepad.AttachTo(_loop);

        using VirtualGamepad second = VirtualGamepad.Attach();
        VirtualGamepad.DeliverEventsTo(_loop);

        await _gamepads[1].Connected.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldPressAButtonOfTheGamepad()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        plugged.Press(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(_loop);

        await _gamepads[0].IsDown(GamepadButton.South).Should().BeTrue();
    }

    [Test]
    public void ReceiveShouldTellTheGameAButtonWentDownWithTheSeatOfTheGamepad()
    {
        using VirtualGamepad first = VirtualGamepad.AttachTo(_loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(_loop);

        second.Press(GamepadButton.East);
        VirtualGamepad.DeliverEventsTo(_loop);

        _game.OnEvent(static received => received is GamepadButtonPressed { Seat: 1, Button: GamepadButton.East }).WasCalled(Times.Once);
    }

    [Test]
    public async Task ReceiveShouldReleaseAButtonOfTheGamepad()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        plugged.Press(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(_loop);

        plugged.Release(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(_loop);

        await _gamepads[0].IsDown(GamepadButton.South).Should().BeFalse();
    }

    [Test]
    public async Task ReceiveShouldMoveAStickOfTheGamepad()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        plugged.Move(GamepadAxis.LeftX, FullyPushed);
        VirtualGamepad.DeliverEventsTo(_loop);

        await _gamepads[0].LeftStick.Should().BeEqualTo(Vector2.UnitX);
    }

    [Test]
    public async Task ReceiveShouldMoveATriggerOfTheGamepad()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        plugged.Move(GamepadAxis.RightTrigger, FullyPushed);
        VirtualGamepad.DeliverEventsTo(_loop);

        await _gamepads[0].RightTrigger.Should().BeEqualTo(1f);
    }

    [Test]
    public async Task ReceiveShouldEmptyTheSeatOfAGamepadUnpluggedMidGame()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        plugged.Detach();
        VirtualGamepad.DeliverEventsTo(_loop);

        await _gamepads[0].Connected.Should().BeFalse();
    }

    [Test]
    public void ReceiveShouldTellTheGameAGamepadIsDisconnected()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        plugged.Detach();
        VirtualGamepad.DeliverEventsTo(_loop);

        _game.OnEvent(static received => received is GamepadDisconnected { Seat: 0 }).WasCalled(Times.Once);
    }

    [Test]
    public async Task ReceiveShouldReleaseTheButtonsOfAGamepadUnpluggedMidGame()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        plugged.Press(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(_loop);

        plugged.Detach();
        VirtualGamepad.DeliverEventsTo(_loop);

        await _gamepads[0].IsDown(GamepadButton.South).Should().BeFalse();
    }

    [Test]
    public async Task ReceiveShouldTellTheGameTheButtonsWentUpBeforeTheGamepadLeft()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        plugged.Press(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(_loop);

        plugged.Detach();
        VirtualGamepad.DeliverEventsTo(_loop);

        await Assert.That(() => Mock.VerifyInOrder(() =>
        {
            _game.OnEvent(static received => received is GamepadButtonReleased { Seat: 0, Button: GamepadButton.South }).WasCalled();
            _game.OnEvent(static received => received is GamepadDisconnected { Seat: 0 }).WasCalled();
        })).ThrowsNothing();
    }

    [Test]
    public async Task ReceiveShouldGiveTheSeatOfAGamepadThatLeftToTheNextOne()
    {
        using VirtualGamepad first = VirtualGamepad.AttachTo(_loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(_loop);

        first.Detach();
        VirtualGamepad.DeliverEventsTo(_loop);

        using VirtualGamepad third = VirtualGamepad.AttachTo(_loop);

        await _gamepads[0].Connected.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldGiveItsSeatBackToAGamepadPluggedBackIn()
    {
        using VirtualGamepad first = VirtualGamepad.AttachTo(_loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(_loop, GamepadModel.Other);

        first.Detach();
        second.Detach();

        VirtualGamepad.DeliverEventsTo(_loop);

        using VirtualGamepad pluggedBack = VirtualGamepad.AttachTo(_loop, GamepadModel.Other);

        await (_gamepads[0].Connected, _gamepads[1].Connected).Should().BeEqualTo((false, true));
    }

    [Test]
    public async Task ReceiveShouldGiveItsSeatBackToAGamepadThatComesBackByCable()
    {
        using VirtualGamepad wireless = VirtualGamepad.AttachTo(_loop);
        wireless.Detach();

        VirtualGamepad.DeliverEventsTo(_loop);

        using VirtualGamepad byCable = VirtualGamepad.AttachTo(_loop, GamepadModel.ByCable);

        await _gamepads[0].Connected.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldGiveTheNumberOfItsSeatToTheGamepad()
    {
        using VirtualGamepad first = VirtualGamepad.AttachTo(_loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(_loop);

        first.Detach();
        VirtualGamepad.DeliverEventsTo(_loop);

        using VirtualGamepad third = VirtualGamepad.AttachTo(_loop, GamepadModel.Other);

        await (_gamepads[2].Connected, third.PlayerIndex).Should().BeEqualTo((true, 2));
    }

    [Test]
    public async Task ReceiveShouldIgnoreAFifthGamepad()
    {
        using VirtualGamepad first = VirtualGamepad.AttachTo(_loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(_loop);
        using VirtualGamepad third = VirtualGamepad.AttachTo(_loop);
        using VirtualGamepad fourth = VirtualGamepad.AttachTo(_loop);

        using VirtualGamepad fifth = VirtualGamepad.AttachTo(_loop);

        await _gamepads.ConnectedCount.Should().BeEqualTo(4);
    }

    [Test]
    public void ReceiveShouldNotTellTheGameAboutAGamepadWithoutASeat()
    {
        using VirtualGamepad first = VirtualGamepad.AttachTo(_loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(_loop);
        using VirtualGamepad third = VirtualGamepad.AttachTo(_loop);
        using VirtualGamepad fourth = VirtualGamepad.AttachTo(_loop);

        using VirtualGamepad fifth = VirtualGamepad.AttachTo(_loop);

        _game.OnEvent(static received => received is GamepadConnected).WasCalled(Times.Exactly(4));
    }

    [Test]
    public async Task DispatchShouldUpdateTheGamepadsBeforeOnEvent()
    {
        bool downInOnEvent = false;
        _game.OnEvent(Any()).Callback(() => downInOnEvent = _gamepads[0].IsDown(GamepadButton.South));

        Event e = new(new GamepadButtonPressed(0, GamepadButton.South));

        _loop.Dispatch(in e);

        await downInOnEvent.Should().BeTrue();
    }

    [Test]
    public async Task IterateShouldForgetAPressOnceItsFrameEnds()
    {
        bool pressed = true;
        _game.Update(Any()).Callback(() => pressed = _gamepads[0].WasPressed(GamepadButton.South));

        Event e = new(new GamepadButtonPressed(0, GamepadButton.South));

        _loop.Dispatch(in e);

        _ = _loop.Iterate();
        _ = _loop.Iterate();

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task IterateShouldLetOnlyOneFixedStepSeeAPress()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _gamepads[0].WasPressed(GamepadButton.South) ? 1 : 0);

        Event e = new(new GamepadButtonPressed(0, GamepadButton.South));

        _loop.Dispatch(in e);
        _clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);

        _ = _loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldForgetAPressMadeWhileTheClockIsStopped()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _gamepads[0].WasPressed(GamepadButton.South) ? 1 : 0);

        Event e = new(new GamepadButtonPressed(0, GamepadButton.South));

        _game.Object.Clock.Speed = 0f;
        _loop.Dispatch(in e);
        _ = _loop.Iterate();

        _game.Object.Clock.Speed = 1f;
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);

        _ = _loop.Iterate();

        await stepsWithPress.Should().BeZero();
    }

    [Test]
    public async Task IterateShouldKeepAPressForTheNextFixedStepWhenTheFrameHasNone()
    {
        bool pressed = false;
        _game.FixedUpdate(Any()).Callback(() => pressed = _gamepads[0].WasPressed(GamepadButton.South));

        Event e = new(new GamepadButtonPressed(0, GamepadButton.South));

        _loop.Dispatch(in e);
        _ = _loop.Iterate();
        _clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = _loop.Iterate();

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task DisposeShouldEmptyTheSeats()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        _loop.Dispose();

        await _gamepads[0].Connected.Should().BeFalse();
    }
}
