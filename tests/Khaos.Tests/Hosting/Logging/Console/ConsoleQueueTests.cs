// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Logging.Console;
using Microsoft.Extensions.Logging;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Hosting.Logging.Console;

internal sealed class ConsoleQueueTests : IDisposable
{
    private static readonly ConsoleEntry Loaded = new(null, LogLevel.Information, "Level Forest loaded.", null);
    private static readonly ConsoleEntry Scored = new(null, LogLevel.Debug, "Score is now 10.", null);
    private static readonly ConsoleEntry Fell = new(null, LogLevel.Warning, "The ball fell off the table.", null);
    private static readonly ConsoleEntry Saved = new(null, LogLevel.Information, "Game saved.", null);

    private readonly GatedWriter _writer = new();

    public void Dispose() => _writer.Dispose();

    [Test]
    public async Task EnqueueShouldReachTheWriter()
    {
        _writer.Open();
        ConsoleQueue queue = new(_writer.Write, _writer.Flush, 10, ConsoleQueueFullMode.Wait);

        queue.Enqueue(in Loaded);
        queue.Dispose();

        await _writer.Written.Single().Should().BeEqualTo(Loaded);
    }

    [Test]
    public async Task EnqueueShouldKeepTheOrderOfTheLogs()
    {
        _writer.Open();
        ConsoleQueue queue = new(_writer.Write, _writer.Flush, 10, ConsoleQueueFullMode.Wait);

        queue.Enqueue(in Loaded);
        queue.Enqueue(in Scored);
        queue.Enqueue(in Fell);
        queue.Dispose();

        await _writer.Written.Should().BeEquivalentTo([Loaded, Scored, Fell], EqualityComparer<ConsoleEntry>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task EnqueueShouldWriteRightAwayOnceDisposed()
    {
        _writer.Open();
        ConsoleQueue queue = new(_writer.Write, _writer.Flush, 10, ConsoleQueueFullMode.Wait);
        queue.Dispose();

        queue.Enqueue(in Loaded);

        await _writer.Written.Single().Should().BeEqualTo(Loaded);
    }

    [Test]
    public async Task EnqueueShouldWaitWhileTheQueueIsFull()
    {
        _writer.Open();
        ConsoleQueue queue = new(_writer.Write, _writer.Flush, 1, ConsoleQueueFullMode.Wait);

        queue.Enqueue(in Loaded);
        queue.Enqueue(in Scored);
        queue.Enqueue(in Fell);
        queue.Dispose();

        await _writer.Flushes.Should().BeEqualTo(3);
    }

    [Test]
    public async Task EnqueueShouldDropALogWhenTheQueueIsFull()
    {
        ConsoleQueue queue = new(_writer.Write, _writer.Flush, 1, ConsoleQueueFullMode.Drop);

        queue.Enqueue(in Loaded);

        _writer.WaitUntilWriting();
        queue.Enqueue(in Scored);

        queue.Enqueue(in Fell);

        _writer.Open();
        queue.Dispose();

        await _writer.Written.Contains(Fell).Should().BeFalse();
    }

    [Test]
    public async Task EnqueueShouldReportTheDroppedLogsBeforeTheNextOne()
    {
        ConsoleQueue queue = new(_writer.Write, _writer.Flush, 1, ConsoleQueueFullMode.Drop);

        queue.Enqueue(in Loaded);

        _writer.WaitUntilWriting();
        queue.Enqueue(in Scored);
        queue.Enqueue(in Fell);

        _writer.Open();
        _writer.WaitFor(2);

        queue.Enqueue(in Saved);
        queue.Dispose();

        ConsoleEntry dropped = _writer.Written[2];
        await dropped.Message.Should().BeEqualTo("The console could not keep up, so 1 log was dropped.");
    }

    [Test]
    public async Task DisposeShouldReportTheLogsDroppedJustBefore()
    {
        ConsoleQueue queue = new(_writer.Write, _writer.Flush, 1, ConsoleQueueFullMode.Drop);

        queue.Enqueue(in Loaded);

        _writer.WaitUntilWriting();
        queue.Enqueue(in Scored);
        queue.Enqueue(in Fell);

        _writer.Open();

        queue.Dispose();

        ConsoleEntry last = _writer.Written[^1];
        await last.Message.Should().BeEqualTo("The console could not keep up, so 1 log was dropped.");
    }

    [Test]
    public async Task DisposeShouldGiveTheReportTheTimeOfTheLastDroppedLog()
    {
        DateTimeOffset fellAt = new(2026, 11, 14, 21, 30, 0, TimeSpan.Zero);
        ConsoleEntry fell = Fell with { Time = fellAt };
        ConsoleQueue queue = new(_writer.Write, _writer.Flush, 1, ConsoleQueueFullMode.Drop);

        queue.Enqueue(in Loaded);

        _writer.WaitUntilWriting();
        queue.Enqueue(in Scored);
        queue.Enqueue(in fell);

        _writer.Open();

        queue.Dispose();

        ConsoleEntry last = _writer.Written[^1];
        await last.Time.Should().BeEqualTo(fellAt);
    }

    [Test]
    public async Task EnqueueShouldKeepWritingAfterAWriteFails()
    {
        _writer.Open();
        _writer.FailOn(Fell);

        ConsoleQueue queue = new(_writer.Write, _writer.Flush, 10, ConsoleQueueFullMode.Wait);

        queue.Enqueue(in Fell);
        queue.Enqueue(in Saved);

        _writer.WaitFor(1);
        queue.Dispose();

        await _writer.Written.Single().Should().BeEqualTo(Saved);
    }

    [Test]
    public async Task EnqueueShouldFlushOnlyWhenNothingElseWaits()
    {
        ConsoleQueue queue = new(_writer.Write, _writer.Flush, 10, ConsoleQueueFullMode.Wait);

        queue.Enqueue(in Loaded);

        _writer.WaitUntilWriting();
        queue.Enqueue(in Scored);
        queue.Enqueue(in Fell);

        _writer.Open();
        queue.Dispose();

        await _writer.Flushes.Should().BeEqualTo(2);
    }
}
