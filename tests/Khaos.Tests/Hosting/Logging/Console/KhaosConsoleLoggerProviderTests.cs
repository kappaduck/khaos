// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting;
using KappaDuck.Khaos.Hosting.Logging.Console;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Tests.Hosting.Logging.Console;

internal sealed class KhaosConsoleLoggerProviderTests : IDisposable
{
    private readonly ConsoleRecorder _console = new();
    private readonly FixedTime _time = new(new DateTimeOffset(2026, 11, 11, 19, 32, 7, 481, TimeSpan.Zero), TimeSpan.FromHours(-5));

    public void Dispose() => _console.Dispose();

    [Test]
    public async Task LoggerShouldLeaveTheTimeOutWhenTheFormatIsEmpty()
    {
        ConsoleLogOptions options = new() { TimestampFormat = "" };

        _console.TimestampFormat = options.TimestampFormat;

        using (KhaosConsoleLoggerProvider provider = new(options, _time, _console))
            provider.CreateLogger("MyGame.Forest").Log(LogLevel.Information, default, "Level Forest loaded.", null, static (state, _) => state);

        await _console.LastLine.Should().BeEqualTo("[info]:  Level Forest loaded.");
    }

    [Test]
    public async Task LoggerShouldWriteTheLocalTimeFirst()
    {
        ConsoleLogOptions options = new();

        _console.TimestampFormat = options.TimestampFormat;

        using (KhaosConsoleLoggerProvider provider = new(options, _time, _console))
            provider.CreateLogger("MyGame.Forest").Log(LogLevel.Information, default, "Level Forest loaded.", null, static (state, _) => state);

        await _console.LastLine.Should().BeEqualTo("14:32:07.481 [info]:  Level Forest loaded.");
    }

    [Test]
    public async Task LoggerShouldWriteTheTimeInUtcWhenAsked()
    {
        ConsoleLogOptions options = new() { UseUtcTimestamp = true };

        _console.TimestampFormat = options.TimestampFormat;

        using (KhaosConsoleLoggerProvider provider = new(options, _time, _console))
            provider.CreateLogger("MyGame.Forest").Log(LogLevel.Information, default, "Level Forest loaded.", null, static (state, _) => state);

        await _console.LastLine.Should().BeEqualTo("19:32:07.481 [info]:  Level Forest loaded.");
    }

    [Test]
    public async Task LoggerShouldFollowTheTimestampFormat()
    {
        ConsoleLogOptions options = new() { TimestampFormat = "HH:mm" };

        _console.TimestampFormat = options.TimestampFormat;

        using (KhaosConsoleLoggerProvider provider = new(options, _time, _console))
            provider.CreateLogger("MyGame.Forest").Log(LogLevel.Information, default, "Level Forest loaded.", null, static (state, _) => state);

        await _console.LastLine.Should().BeEqualTo("14:32 [info]:  Level Forest loaded.");
    }

    [Test]
    public async Task LoggerShouldWriteNothingAtTheLevelNone()
    {
        using (KhaosConsoleLoggerProvider provider = new(new ConsoleLogOptions(), _time, _console))
            provider.CreateLogger("MyGame.Forest").Log(LogLevel.None, default, "Level Forest loaded.", null, static (state, _) => state);

        await _console.LastLine.Should().BeNull();
    }

    [Test]
    public async Task DisposeShouldDisposeTheConsole()
    {
        KhaosConsoleLoggerProvider provider = new(new ConsoleLogOptions(), _time, _console);

        provider.Dispose();

        await _console.Disposed.Should().BeTrue();
    }

    [Test]
    public async Task CreateLoggerShouldReturnTheSameLoggerForEveryCategory()
    {
        using KhaosConsoleLoggerProvider provider = new(new ConsoleLogOptions(), _time, _console);

        ILogger forest = provider.CreateLogger("MyGame.Forest");
        ILogger physics = provider.CreateLogger("MyGame.Physics");

        await physics.Should().BeSameReferenceAs(forest);
    }
}
