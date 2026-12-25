// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Logging;
using System.Runtime.Versioning;

namespace KappaDuck.Khaos.Hosting.Logging.Console;

[UnsupportedOSPlatform("browser")]
internal sealed class ConsoleQueue : IDisposable
{
    private const int LogsPerTake = 64;

    private static readonly TimeSpan DrainTimeout = TimeSpan.FromSeconds(1.5);

    private readonly int _capacity;
    private readonly Queue<ConsoleEntry> _entries = new();
    private readonly Action _flush;
    private readonly ConsoleQueueFullMode _mode;
    private readonly Thread _thread;
    private readonly Action<ConsoleEntry> _write;

    private bool _completed;
    private int _dropped;
    private DateTimeOffset? _lastDroppedTime;

    internal ConsoleQueue(Action<ConsoleEntry> write, Action flush, int capacity, ConsoleQueueFullMode mode)
    {
        _write = write;
        _flush = flush;
        _capacity = capacity;
        _mode = mode;

        _thread = new Thread(Run)
        {
            IsBackground = true,
            Name = "Khaos console"
        };

        _thread.Start();
    }

    public void Dispose()
    {
        lock (_entries)
        {
            if (_completed)
                return;

            if (_dropped > 0)
                _entries.Enqueue(Dropped(_lastDroppedTime, _dropped));

            _completed = true;
            Monitor.PulseAll(_entries);
        }

        _ = _thread.Join(DrainTimeout);
    }

    internal void Enqueue(in ConsoleEntry entry)
    {
        if (TryEnqueue(in entry))
            return;

        _write(entry);
        _flush();
    }

    private void FlushSafely()
    {
        try
        {
            _flush();
        }
        catch (Exception exception)
        {
            _ = LogFailure.TryReport("Logs could not be written to the console", exception);
        }
    }

    private void Run()
    {
        ConsoleEntry[] taken = new ConsoleEntry[LogsPerTake];

        while (Take(taken, out bool last) is > 0 and int count)
        {
            for (int i = 0; i < count; i++)
                WriteSafely(taken[i]);

            if (last)
                FlushSafely();

            Array.Clear(taken, 0, count);
        }
    }

    private int Take(ConsoleEntry[] taken, out bool last)
    {
        lock (_entries)
        {
            while (_entries.Count == 0 && !_completed)
                _ = Monitor.Wait(_entries);

            bool wasFull = _entries.Count >= _capacity;
            int count = 0;

            while (count < taken.Length && _entries.TryDequeue(out taken[count]))
                count++;

            last = _entries.Count == 0;

            if (wasFull)
                Monitor.PulseAll(_entries);

            return count;
        }
    }

    private bool TryEnqueue(in ConsoleEntry entry)
    {
        lock (_entries)
        {
            while (_entries.Count >= _capacity && !_completed)
            {
                if (_mode == ConsoleQueueFullMode.Drop)
                {
                    _dropped++;
                    _lastDroppedTime = entry.Time;
                    return true;
                }

                _ = Monitor.Wait(_entries);
            }

            if (_completed)
                return false;

            bool writerWaits = _entries.Count == 0;

            if (_dropped > 0)
            {
                _entries.Enqueue(Dropped(entry.Time, _dropped));
                _dropped = 0;
            }

            _entries.Enqueue(entry);

            if (writerWaits)
                Monitor.PulseAll(_entries);

            return true;
        }
    }

    private void WriteSafely(ConsoleEntry entry)
    {
        try
        {
            _write(entry);
        }
        catch (Exception exception)
        {
            _ = LogFailure.TryReport("A log could not be written to the console", exception);
        }
    }

    private static ConsoleEntry Dropped(DateTimeOffset? time, int count)
    {
        string message = count == 1
            ? "The console could not keep up, so 1 log was dropped."
            : $"The console could not keep up, so {count} logs were dropped.";

        return new ConsoleEntry(time, LogLevel.Warning, message, null);
    }
}
