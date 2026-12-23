// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Runtime.Versioning;

namespace KappaDuck.Khaos.Hosting.Logging.Console;

[UnsupportedOSPlatform("browser")]
internal sealed class DesktopConsole : IConsole, IDisposable
{
    private const int BatchLength = 4096;
    private const string NoColor = "NO_COLOR";

    private readonly ConsoleBatch _batch = new(BatchLength);
    private readonly bool _colorsOnError;
    private readonly bool _colorsOnOutput;
    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Console.Error, or a writer a test owns: the console only borrows it.")]
    private readonly TextWriter _error;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Console.Out, or a writer a test owns: the console only borrows it.")]
    private readonly TextWriter _output;
    private readonly ConsoleQueue _queue;
    private readonly VirtualTerminal? _terminal;
    private readonly string _timestampFormat;

    internal DesktopConsole(ConsoleLogOptions options, TextWriter output, TextWriter error, bool colorsOnOutput, bool colorsOnError, VirtualTerminal? terminal)
    {
        _output = output;
        _error = error;
        _colorsOnOutput = colorsOnOutput;
        _colorsOnError = colorsOnError;
        _terminal = terminal;
        _timestampFormat = options.TimestampFormat;
        _queue = new ConsoleQueue(Print, _batch.Flush, options.MaxQueueLength, options.QueueFullMode);
    }

    public void Dispose()
    {
        _queue.Dispose();
        _terminal?.Dispose();
    }

    public void Write(in ConsoleEntry entry) => _queue.Enqueue(in entry);

    internal static DesktopConsole Create(ConsoleLogOptions options)
    {
        VirtualTerminal? terminal = options.ColorMode == ConsoleColorMode.Never ? null : VirtualTerminal.Enable();

        string? noColor = Environment.GetEnvironmentVariable(NoColor);

        bool colorsOnOutput = UsesColors(options.ColorMode, System.Console.IsOutputRedirected, terminal?.OnOutput ?? false, noColor);
        bool colorsOnError = UsesColors(options.ColorMode, System.Console.IsErrorRedirected, terminal?.OnError ?? false, noColor);

        return new DesktopConsole(options, System.Console.Out, System.Console.Error, colorsOnOutput, colorsOnError, terminal);
    }

    internal static bool UsesColors(ConsoleColorMode mode, bool redirected, bool terminal, string? noColor) => mode switch
    {
        ConsoleColorMode.Always => true,
        ConsoleColorMode.Never => false,
        ConsoleColorMode.Auto => !redirected && terminal && string.IsNullOrEmpty(noColor),
        _ => !redirected && terminal && string.IsNullOrEmpty(noColor)
    };

    private void Print(ConsoleEntry entry)
    {
        bool isProblem = entry.Level >= LogLevel.Warning;
        TextWriter writer = isProblem ? _error : _output;
        bool colored = isProblem ? _colorsOnError : _colorsOnOutput;

        DefaultInterpolatedStringHandler text = new(0, 0, CultureInfo.InvariantCulture, stackalloc char[ConsoleLine.StackLength]);

        try
        {
            ConsoleLine.Append(ref text, in entry, _timestampFormat, colored);
            text.AppendLiteral(Environment.NewLine);

            _batch.Add(writer, text.Text);
        }
        finally
        {
            text.Clear();
        }
    }
}
