// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KappaDuck.Khaos.Hosting.Logging.Console;

[ProviderAlias("Console")]
internal sealed class KhaosConsoleLoggerProvider(ConsoleLogOptions options, TimeProvider time, IConsole console) : ILoggerProvider
{
    private readonly KhaosConsoleLogger _logger = new(options, time, console);

    public ILogger CreateLogger(string categoryName) => _logger;

    public void Dispose() => (console as IDisposable)?.Dispose();

    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "The provider owns the console and disposes it in Dispose.")]
    internal static KhaosConsoleLoggerProvider Create(IServiceProvider services)
    {
        ConsoleLogOptions options = services.GetRequiredService<IOptions<ConsoleLogOptions>>().Value;
        IConsole console = OperatingSystem.IsBrowser() ? new BrowserConsole(options.TimestampFormat) : DesktopConsole.Create(options);

        TimeProvider time = services.GetService<TimeProvider>() ?? TimeProvider.System;

        return new KhaosConsoleLoggerProvider(options, time, console);
    }

    private sealed class KhaosConsoleLogger(ConsoleLogOptions options, TimeProvider time, IConsole console) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            Write(logLevel, formatter(state, exception), exception);
        }

        private DateTimeOffset? Now()
        {
            if (string.IsNullOrEmpty(options.TimestampFormat))
                return null;

            return options.UseUtcTimestamp ? time.GetUtcNow() : time.GetLocalNow();
        }

        private void Write(LogLevel level, string message, Exception? exception)
        {
            ConsoleEntry entry = new(Now(), level, message, exception);
            console.Write(in entry);
        }
    }
}
