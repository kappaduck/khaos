// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Logging;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Tests.Hosting.Logging;

[NotInParallel(Sequential.Engine)]
internal sealed class NativeLogTests : IDisposable
{
    private const string Pond = "The duck left the pond.";

    private readonly LogRecorder _logs = new();

    public void Dispose()
    {
        NativeLog.Detach();
        _logs.Dispose();
    }

    [Test]
    public async Task AttachShouldSendALogToTheLoggerOfItsCategory()
    {
        using ILoggerFactory loggers = _logs.Factory(LogLevel.Information);
        NativeLog.Attach(loggers);

        SDLLog.WriteWithoutFormatArguments(SDL_LogCategory.Video, SDL_LogPriority.Warn, Pond);

        await Assert.That(_logs.Entries).Contains(new RecordedLog($"{NativeLog.Category}.Video", LogLevel.Warning, Pond));
    }

    [Test]
    [Arguments(SDL_LogPriority.Trace, LogLevel.Trace)]
    [Arguments(SDL_LogPriority.Verbose, LogLevel.Trace)]
    [Arguments(SDL_LogPriority.Debug, LogLevel.Debug)]
    [Arguments(SDL_LogPriority.Info, LogLevel.Information)]
    [Arguments(SDL_LogPriority.Warn, LogLevel.Warning)]
    [Arguments(SDL_LogPriority.Error, LogLevel.Error)]
    [Arguments(SDL_LogPriority.Critical, LogLevel.Critical)]
    public async Task AttachShouldSendALogAtTheLevelOfItsPriority(SDL_LogPriority priority, LogLevel expected)
    {
        using ILoggerFactory loggers = _logs.Factory(LogLevel.Trace);
        NativeLog.Attach(loggers);

        SDLLog.WriteWithoutFormatArguments(SDL_LogCategory.Render, priority, Pond);

        await Assert.That(_logs.Entries).Contains(new RecordedLog($"{NativeLog.Category}.Render", expected, Pond));
    }

    [Test]
    public async Task AttachShouldSendALogOfAnotherCategoryToTheNativeLogger()
    {
        using ILoggerFactory loggers = _logs.Factory(LogLevel.Information);
        NativeLog.Attach(loggers);

        SDLLog.WriteWithoutFormatArguments(SDL_LogCategory.Custom, SDL_LogPriority.Critical, Pond);

        await Assert.That(_logs.Entries).Contains(new RecordedLog(NativeLog.Category, LogLevel.Critical, Pond));
    }

    [Test]
    [Arguments(LogLevel.Trace, SDL_LogPriority.Trace)]
    [Arguments(LogLevel.Debug, SDL_LogPriority.Debug)]
    [Arguments(LogLevel.Information, SDL_LogPriority.Info)]
    [Arguments(LogLevel.Warning, SDL_LogPriority.Warn)]
    [Arguments(LogLevel.Error, SDL_LogPriority.Error)]
    [Arguments(LogLevel.Critical, SDL_LogPriority.Critical)]
    [Arguments(LogLevel.None, SDL_LogPriority.Count)]
    public async Task AttachShouldTurnOffThePrioritiesTheLoggerDoesNotWrite(LogLevel minimum, SDL_LogPriority expected)
    {
        using ILoggerFactory loggers = _logs.Factory(minimum);

        NativeLog.Attach(loggers);

        await SDLLog.PriorityOf(SDL_LogCategory.Video).Should().BeEqualTo(expected);
    }

    [Test]
    public async Task AttachShouldSurviveALoggerThatThrows()
    {
        using ThrowingLogProvider broken = new($"{NativeLog.Category}.Test");
        using ILoggerFactory loggers = broken.Factory(LogLevel.Information);
        NativeLog.Attach(loggers);

        SDLLog.WriteWithoutFormatArguments(SDL_LogCategory.Test, SDL_LogPriority.Warn, Pond);

        await broken.Thrown.Should().BeEqualTo(1);
    }

    [Test]
    public async Task DetachShouldRestoreTheDefaultOutput()
    {
        using ILoggerFactory loggers = _logs.Factory(LogLevel.Information);
        NativeLog.Attach(loggers);

        NativeLog.Detach();

        await SDLLog.OutputFunction().Should().BeEqualTo(SDLLog.DefaultOutputFunction());
    }
}
