// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using Microsoft.Extensions.Logging;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameLoopGamepadTests : IDisposable
{
    private const short FullyPushed = 32767;
    private const string MappedGuid = "03000000aaaa0000bbbb000011110000";
    private const string MappingWithoutPlatform = MappedGuid + ",Khaos Mapped Gamepad,a:b0,b:b1,";
    private const uint UnknownDevice = 999_999;

    private static readonly string _mappings = $"{MappingWithoutPlatform}platform:{SDLGamepad.PlatformName()},";
    private static readonly string _mappingsFile = $"khaos-test-mappings-{Environment.ProcessId}.txt";

    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly GamepadSeats _gamepads = new();

    public void Dispose()
    {
        GameMetadata.Clear();
        File.Delete(Path.Combine(AppContext.BaseDirectory, _mappingsFile));
    }

    [Test]
    public async Task StartShouldStartTheGamepads()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);

        SDL_InitFlags started = SDL3.WasInit(SDL_InitFlags.Gamepad);

        await started.Should().BeEqualTo(SDL_InitFlags.Gamepad);
    }

    [Test]
    public async Task StartShouldNotStartTheGamepadsWhenTheyAreTurnedOff()
    {
        InputOptions input = new();
        input.Gamepads.Enabled = false;

        using RunningLoop loop = TestEngine.Start(_game, _gamepads, input);

        await SDL3.WasInit(SDL_InitFlags.Gamepad).Should().BeEqualTo(SDL_InitFlags.None);
    }

    [Test]
    public async Task StartShouldReadTheMappingsFromTheFolderOfTheGame()
    {
        await File.WriteAllTextAsync(Path.Combine(AppContext.BaseDirectory, _mappingsFile), _mappings);

        InputOptions input = new();
        input.Gamepads.MappingsPath = _mappingsFile;

        using RunningLoop loop = TestEngine.Start(_game, input);

        await SDLGamepad.HasMappingFor(MappedGuid).Should().BeTrue();
    }

    [Test]
    public async Task StartShouldSkipAMappingWithoutItsPlatform()
    {
        await File.WriteAllTextAsync(Path.Combine(AppContext.BaseDirectory, _mappingsFile), MappingWithoutPlatform);

        InputOptions input = new();
        input.Gamepads.MappingsPath = _mappingsFile;

        using RunningLoop loop = TestEngine.Start(_game, input);

        await SDLGamepad.HasMappingFor(MappedGuid).Should().BeFalse();
    }

    [Test]
    public async Task StartShouldTellHowManyGamepadsTheMappingsAdded()
    {
        await File.WriteAllTextAsync(Path.Combine(AppContext.BaseDirectory, _mappingsFile), _mappings);

        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Information);

        InputOptions input = new();
        input.Gamepads.MappingsPath = _mappingsFile;

        using RunningLoop loop = TestEngine.Start(_game, input, loggers);

        await logs.Entries.Count(static log => log.Level == LogLevel.Information && log.Message.Contains("added 1 gamepad", StringComparison.Ordinal)).Should().BeEqualTo(1);
    }

    [Test]
    public async Task StartShouldReadTheMappingsFromAFullPath()
    {
        string path = Path.Combine(AppContext.BaseDirectory, _mappingsFile);
        await File.WriteAllTextAsync(path, _mappings);

        InputOptions input = new();
        input.Gamepads.MappingsPath = path;

        using RunningLoop loop = TestEngine.Start(_game, input);

        await SDLGamepad.HasMappingFor(MappedGuid).Should().BeTrue();
    }

    [Test]
    public async Task StartShouldReadNoMappingsByDefault()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);

        bool mapped = SDLGamepad.HasMappingFor(MappedGuid);

        await mapped.Should().BeFalse();
    }

    [Test]
    public async Task StartShouldWarnWhenTheMappingsCannotBeRead()
    {
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Warning);

        InputOptions input = new();
        input.Gamepads.MappingsPath = "missing-mappings.txt";

        using RunningLoop loop = TestEngine.Start(_game, input, loggers);

        await logs.Entries.Count(static log => log.Level == LogLevel.Warning && log.Message.Contains("missing-mappings.txt", StringComparison.Ordinal)).Should().BeEqualTo(1);
    }

    [Test]
    public async Task StartShouldSeatAGamepadPluggedInBeforeInitialize()
    {
        bool connectedInInitialize = false;
        _game.Initialize().Callback(() => connectedInInitialize = _gamepads[0].Connected);

        using VirtualGamepad plugged = VirtualGamepad.AttachBeforeEngine();

        using RunningLoop loop = TestEngine.Start(_game, _gamepads);

        await connectedInInitialize.Should().BeTrue();
    }

    [Test]
    public void ReceiveShouldTellTheGameOnceAboutAGamepadPluggedInBeforeTheStart()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachBeforeEngine();
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);

        VirtualGamepad.DeliverEventsTo(loop);

        _game.OnEvent(static received => received is GamepadConnected { Seat: 0 }).WasCalled(Times.Once);
    }

    [Test]
    public async Task ReceiveShouldKeepOneSeatForAGamepadPluggedInBeforeTheStart()
    {
        using VirtualGamepad plugged = VirtualGamepad.AttachBeforeEngine();
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);

        VirtualGamepad.DeliverEventsTo(loop);

        await _gamepads.ConnectedCount.Should().BeEqualTo(1);
    }

    [Test]
    public async Task ReceiveShouldWarnOnceWhenAGamepadPluggedInBeforeTheStartFindsNoSeat()
    {
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Warning);
        using VirtualGamepad first = VirtualGamepad.AttachBeforeEngine();
        using VirtualGamepad second = VirtualGamepad.Attach();
        using VirtualGamepad third = VirtualGamepad.Attach();
        using VirtualGamepad fourth = VirtualGamepad.Attach();
        using VirtualGamepad fifth = VirtualGamepad.Attach();
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, loggers);

        VirtualGamepad.DeliverEventsTo(loop);

        await logs.Entries.Count(static log => log.Level == LogLevel.Warning && log.Message.Contains("seat", StringComparison.Ordinal)).Should().BeEqualTo(1);
    }

    [Test]
    public async Task ReceiveShouldSeatAGamepadPluggedInMidGame()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);

        using VirtualGamepad plugged = VirtualGamepad.Attach();
        VirtualGamepad.DeliverEventsTo(loop);

        await _gamepads[0].Connected.Should().BeTrue();
    }

    [Test]
    public void ReceiveShouldTellTheGameAGamepadIsConnected()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);

        using VirtualGamepad plugged = VirtualGamepad.Attach();
        VirtualGamepad.DeliverEventsTo(loop);

        _game.OnEvent(static received => received is GamepadConnected { Seat: 0 }).WasCalled(Times.Once);
    }

    [Test]
    public async Task ReceiveShouldSeatASecondGamepadInTheNextSeat()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad first = VirtualGamepad.AttachTo(loop);

        using VirtualGamepad second = VirtualGamepad.Attach();
        VirtualGamepad.DeliverEventsTo(loop);

        await _gamepads[1].Connected.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldPressAButtonOfTheGamepad()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        plugged.Press(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(loop);

        await _gamepads[0].IsDown(GamepadButton.South).Should().BeTrue();
    }

    [Test]
    public void ReceiveShouldTellTheGameAButtonWentDownWithTheSeatOfTheGamepad()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad first = VirtualGamepad.AttachTo(loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(loop);

        second.Press(GamepadButton.East);
        VirtualGamepad.DeliverEventsTo(loop);

        _game.OnEvent(static received => received is GamepadButtonPressed { Seat: 1, Button: GamepadButton.East }).WasCalled(Times.Once);
    }

    [Test]
    public async Task ReceiveShouldReleaseAButtonOfTheGamepad()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        plugged.Press(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(loop);

        plugged.Release(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(loop);

        await _gamepads[0].IsDown(GamepadButton.South).Should().BeFalse();
    }

    [Test]
    public async Task ReceiveShouldMoveAStickOfTheGamepad()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        plugged.Move(GamepadAxis.LeftX, FullyPushed);
        VirtualGamepad.DeliverEventsTo(loop);

        await _gamepads[0].LeftStick.Should().BeEqualTo(Vector2.UnitX);
    }

    [Test]
    public async Task ReceiveShouldMoveATriggerOfTheGamepad()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        plugged.Move(GamepadAxis.RightTrigger, FullyPushed);
        VirtualGamepad.DeliverEventsTo(loop);

        await _gamepads[0].RightTrigger.Should().BeEqualTo(1f);
    }

    [Test]
    public async Task ReceiveShouldEmptyTheSeatOfAGamepadUnpluggedMidGame()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        plugged.Detach();
        VirtualGamepad.DeliverEventsTo(loop);

        await _gamepads[0].Connected.Should().BeFalse();
    }

    [Test]
    public void ReceiveShouldTellTheGameAGamepadIsDisconnected()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        plugged.Detach();
        VirtualGamepad.DeliverEventsTo(loop);

        _game.OnEvent(static received => received is GamepadDisconnected { Seat: 0 }).WasCalled(Times.Once);
    }

    [Test]
    public async Task ReceiveShouldReleaseTheButtonsOfAGamepadUnpluggedMidGame()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        plugged.Press(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(loop);

        plugged.Detach();
        VirtualGamepad.DeliverEventsTo(loop);

        await _gamepads[0].IsDown(GamepadButton.South).Should().BeFalse();
    }

    [Test]
    public async Task ReceiveShouldTellTheGameTheButtonsWentUpBeforeTheGamepadLeft()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);
        plugged.Press(GamepadButton.South);
        VirtualGamepad.DeliverEventsTo(loop);

        plugged.Detach();
        VirtualGamepad.DeliverEventsTo(loop);

        await Assert.That(() => Mock.VerifyInOrder(() =>
        {
            _game.OnEvent(static received => received is GamepadButtonReleased { Seat: 0, Button: GamepadButton.South }).WasCalled();
            _game.OnEvent(static received => received is GamepadDisconnected { Seat: 0 }).WasCalled();
        })).ThrowsNothing();
    }

    [Test]
    public async Task ReceiveShouldGiveTheSeatOfAGamepadThatLeftToTheNextOne()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad first = VirtualGamepad.AttachTo(loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(loop);
        first.Detach();
        VirtualGamepad.DeliverEventsTo(loop);

        using VirtualGamepad third = VirtualGamepad.AttachTo(loop);

        await _gamepads[0].Connected.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldGiveItsSeatBackToAGamepadPluggedBackIn()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad first = VirtualGamepad.AttachTo(loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(loop, GamepadModel.Other);
        first.Detach();
        second.Detach();
        VirtualGamepad.DeliverEventsTo(loop);

        using VirtualGamepad pluggedBack = VirtualGamepad.AttachTo(loop, GamepadModel.Other);

        await (_gamepads[0].Connected, _gamepads[1].Connected).Should().BeEqualTo((false, true));
    }

    [Test]
    public async Task ReceiveShouldGiveItsSeatBackToAGamepadThatComesBackByCable()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad wireless = VirtualGamepad.AttachTo(loop);
        wireless.Detach();
        VirtualGamepad.DeliverEventsTo(loop);

        using VirtualGamepad byCable = VirtualGamepad.AttachTo(loop, GamepadModel.ByCable);

        await _gamepads[0].Connected.Should().BeTrue();
    }

    [Test]
    public async Task ReceiveShouldGiveTheNumberOfItsSeatToTheGamepad()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad first = VirtualGamepad.AttachTo(loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(loop);
        first.Detach();
        VirtualGamepad.DeliverEventsTo(loop);

        using VirtualGamepad third = VirtualGamepad.AttachTo(loop, GamepadModel.Other);

        await (_gamepads[2].Connected, third.PlayerIndex).Should().BeEqualTo((true, 2));
    }

    [Test]
    public async Task ReceiveShouldIgnoreAFifthGamepad()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad first = VirtualGamepad.AttachTo(loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(loop);
        using VirtualGamepad third = VirtualGamepad.AttachTo(loop);
        using VirtualGamepad fourth = VirtualGamepad.AttachTo(loop);

        using VirtualGamepad fifth = VirtualGamepad.AttachTo(loop);

        await _gamepads.ConnectedCount.Should().BeEqualTo(4);
    }

    [Test]
    public void ReceiveShouldNotTellTheGameAboutAGamepadWithoutASeat()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad first = VirtualGamepad.AttachTo(loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(loop);
        using VirtualGamepad third = VirtualGamepad.AttachTo(loop);
        using VirtualGamepad fourth = VirtualGamepad.AttachTo(loop);

        using VirtualGamepad fifth = VirtualGamepad.AttachTo(loop);

        _game.OnEvent(static received => received is GamepadConnected).WasCalled(Times.Exactly(4));
    }

    [Test]
    public async Task ReceiveShouldWarnWhenAGamepadFindsNoSeat()
    {
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Warning);
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, loggers);
        using VirtualGamepad first = VirtualGamepad.AttachTo(loop);
        using VirtualGamepad second = VirtualGamepad.AttachTo(loop);
        using VirtualGamepad third = VirtualGamepad.AttachTo(loop);
        using VirtualGamepad fourth = VirtualGamepad.AttachTo(loop);

        using VirtualGamepad fifth = VirtualGamepad.AttachTo(loop);

        await logs.Entries.Count(static log => log.Level == LogLevel.Warning && log.Message.Contains("seat", StringComparison.Ordinal)).Should().BeEqualTo(1);
    }

    [Test]
    public async Task ReceiveShouldWarnWhenAGamepadCannotBeOpened()
    {
        using LogRecorder logs = new();
        using ILoggerFactory loggers = logs.Factory(LogLevel.Warning);
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, loggers);
        SDL_Event added = new(new SDL_GamepadDeviceEvent(SDL_EventType.GamepadAdded, UnknownDevice));

        loop.Receive(in added);

        await logs.Entries.Count(static log => log.Level == LogLevel.Warning && log.Message.Contains("could not be opened", StringComparison.Ordinal)).Should().BeEqualTo(1);
    }

    [Test]
    public async Task DispatchShouldUpdateTheGamepadsBeforeOnEvent()
    {
        bool downInOnEvent = false;
        _game.OnEvent(Any()).Callback(() => downInOnEvent = _gamepads[0].IsDown(GamepadButton.South));
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        Event e = new(new GamepadButtonPressed(0, GamepadButton.South));

        loop.Dispatch(in e);

        await downInOnEvent.Should().BeTrue();
    }

    [Test]
    public async Task IterateShouldForgetAPressOnceItsFrameEnds()
    {
        bool pressed = true;
        _game.Update(Any()).Callback(() => pressed = _gamepads[0].WasPressed(GamepadButton.South));
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        Event e = new(new GamepadButtonPressed(0, GamepadButton.South));

        loop.Dispatch(in e);
        _ = loop.Iterate();
        _ = loop.Iterate();

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task IterateShouldLetOnlyOneFixedStepSeeAPress()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _gamepads[0].WasPressed(GamepadButton.South) ? 1 : 0);
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, clock);
        Event e = new(new GamepadButtonPressed(0, GamepadButton.South));

        loop.Dispatch(in e);
        clock.Advance(2 * SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        await stepsWithPress.Should().BeEqualTo(1);
    }

    [Test]
    public async Task IterateShouldForgetAPressMadeWhileTheClockIsStopped()
    {
        int stepsWithPress = 0;
        _game.FixedUpdate(Any()).Callback(() => stepsWithPress += _gamepads[0].WasPressed(GamepadButton.South) ? 1 : 0);

        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, clock);
        Event e = new(new GamepadButtonPressed(0, GamepadButton.South));

        _game.Object.Clock.Speed = 0f;

        loop.Dispatch(in e);
        _ = loop.Iterate();

        _game.Object.Clock.Speed = 1f;

        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        await stepsWithPress.Should().BeZero();
    }

    [Test]
    public async Task IterateShouldKeepAPressForTheNextFixedStepWhenTheFrameHasNone()
    {
        bool pressed = false;
        _game.FixedUpdate(Any()).Callback(() => pressed = _gamepads[0].WasPressed(GamepadButton.South));
        SteppedClock clock = new();
        using RunningLoop loop = TestEngine.Start(_game, _gamepads, clock);
        Event e = new(new GamepadButtonPressed(0, GamepadButton.South));

        loop.Dispatch(in e);
        _ = loop.Iterate();
        clock.Advance(SteppedClock.TicksPerStepAt60Hz);
        _ = loop.Iterate();

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task DisposeShouldEmptyTheSeats()
    {
        RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        loop.Dispose();

        await _gamepads[0].Connected.Should().BeFalse();
    }
}
