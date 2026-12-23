// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Tests.Fixtures;

internal sealed class ThrowingLogProvider(string category) : ILoggerProvider
{
    internal int Thrown { get; private set; }

    public ILogger CreateLogger(string categoryName) => categoryName == category ? new ThrowingLogger(this) : NullLogger.Instance;

    public void Dispose()
    {
    }

    internal ILoggerFactory Factory(LogLevel minimum) => LoggerFactory.Create(logging => logging.SetMinimumLevel(minimum).AddProvider(this));

    private sealed class ThrowingLogger(ThrowingLogProvider provider) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            provider.Thrown++;
            throw new InvalidOperationException("The log sink is broken.");
        }
    }
}
