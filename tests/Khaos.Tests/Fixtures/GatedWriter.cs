// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Logging.Console;

namespace KappaDuck.Khaos.Tests.Fixtures;

internal sealed class GatedWriter : IDisposable
{
    private static readonly TimeSpan _patience = TimeSpan.FromSeconds(5);

    private readonly ManualResetEventSlim _gate = new();
    private readonly ManualResetEventSlim _writing = new();
    private readonly List<ConsoleEntry> _written = [];

    private ConsoleEntry? _failing;
    private bool _failsToFlush;

    internal int Flushes { get; private set; }

    internal IReadOnlyList<ConsoleEntry> Written
    {
        get
        {
            lock (_written)
                return [.. _written];
        }
    }

    public void Dispose()
    {
        _gate.Set();

        _gate.Dispose();
        _writing.Dispose();
    }

    internal void FailOn(ConsoleEntry entry) => _failing = entry;

    internal void FailToFlush() => _failsToFlush = true;

    internal void Flush()
    {
        Flushes++;

        if (_failsToFlush)
            throw new IOException("The console is gone.");
    }

    internal void Open() => _gate.Set();

    internal void WaitFor(int count)
    {
        if (!SpinWait.SpinUntil(() => Written.Count >= count, _patience))
            throw new TimeoutException($"The console wrote {Written.Count} of {count} logs within {_patience.TotalSeconds} s.");
    }

    internal void WaitUntilWriting()
    {
        if (!_writing.Wait(_patience))
            throw new TimeoutException($"The console thread did not start writing within {_patience.TotalSeconds} s.");
    }

    internal void Write(ConsoleEntry entry)
    {
        _writing.Set();
        _gate.Wait();

        if (entry == _failing)
            throw new IOException("The console is gone.");

        lock (_written)
            _written.Add(entry);
    }
}
