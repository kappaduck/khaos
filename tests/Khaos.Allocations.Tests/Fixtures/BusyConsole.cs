// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Logging.Console;

namespace KappaDuck.Khaos.Allocations.Tests.Fixtures;

internal sealed class BusyConsole : IDisposable
{
    private static readonly TimeSpan _patience = TimeSpan.FromSeconds(5);

    private readonly ManualResetEventSlim _free = new();
    private readonly ManualResetEventSlim _writing = new();

    public void Dispose()
    {
        _free.Dispose();
        _writing.Dispose();
    }

    internal void Free() => _free.Set();

    internal void WaitUntilWriting()
    {
        if (!_writing.Wait(_patience))
            throw new TimeoutException($"The console thread did not start writing within {_patience.TotalSeconds} s.");
    }

    internal void Write(ConsoleEntry _)
    {
        _writing.Set();
        _free.Wait();
    }
}
