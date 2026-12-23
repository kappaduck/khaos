// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Logging.Console;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Allocations.Tests.Hosting.Logging.Console;

internal sealed class ConsoleQueueAllocationTests : IDisposable
{
    private const int Capacity = 10;

    private static readonly ConsoleEntry Scored = new(DateTimeOffset.UnixEpoch, LogLevel.Debug, "Score is now 10.", null);

    private readonly BusyConsole _console = new();

    private ConsoleQueue _queue = null!;

    [Before(Test)]
    public void StartAQueueWhoseConsoleIsBusy()
    {
        _queue = new ConsoleQueue(_console.Write, static () => { }, Capacity, ConsoleQueueFullMode.Wait);
        _queue.Enqueue(in Scored);

        _console.WaitUntilWriting();
    }

    public void Dispose()
    {
        _console.Free();

        _queue.Dispose();
        _console.Dispose();
    }

    [Test]
    public async Task EnqueueShouldNotAllocateOnTheGameThread()
    {
        long allocated = Allocated.By(_queue, static queue => queue.Enqueue(in Scored));

        await allocated.Should().BeZero();
    }
}
