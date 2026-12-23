// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Logging.Console;

namespace KappaDuck.Khaos.Tests.Fixtures;

internal sealed class ConsoleRecorder : IConsole, IDisposable
{
    internal bool Disposed { get; private set; }

    internal string? LastLine { get; private set; }

    internal string TimestampFormat { get; set; } = string.Empty;

    public void Dispose() => Disposed = true;

    public void Write(in ConsoleEntry entry) => LastLine = ConsoleLine.Format(in entry, TimestampFormat, false);
}
