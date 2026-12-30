// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class GameLoopGamepadStartTests : IDisposable
{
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
}
