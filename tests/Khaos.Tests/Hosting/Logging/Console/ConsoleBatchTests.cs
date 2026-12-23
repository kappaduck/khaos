// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Logging.Console;
using System.Text;

namespace KappaDuck.Khaos.Tests.Hosting.Logging.Console;

internal sealed class ConsoleBatchTests
{
    private const int Capacity = 10;

    private readonly ConsoleBatch _batch = new(Capacity);
    private readonly List<string> _writes = [];

    [Test]
    public async Task AddShouldKeepTheLinesUntilFlush()
    {
        await using ListWriter output = new("out", _writes);

        _batch.Add(output, "one ");
        _batch.Add(output, "two ");

        int before = _writes.Count;

        _batch.Flush();

        await before.Should().BeZero();
        await _writes.Single().Should().BeEqualTo("out:one two ");
    }

    [Test]
    public async Task AddShouldWriteWhatWaitsWhenTheNextLineDoesNotFit()
    {
        await using ListWriter output = new("out", _writes);

        _batch.Add(output, "1234567");
        _batch.Add(output, "89ab");

        await _writes.Single().Should().BeEqualTo("out:1234567");
    }

    [Test]
    public async Task AddShouldKeepTheOrderBetweenTheTwoOutputs()
    {
        await using ListWriter output = new("out", _writes);
        await using ListWriter error = new("error", _writes);

        _batch.Add(output, "one");
        _batch.Add(error, "two");
        _batch.Add(output, "three");

        _batch.Flush();

        await string.Join(' ', _writes).Should().BeEqualTo("out:one error:two out:three");
    }

    [Test]
    public async Task AddShouldWriteALineLongerThanTheBatchInOnePiece()
    {
        await using ListWriter output = new("out", _writes);

        _batch.Add(output, "one");
        _batch.Add(output, "a line of its own");
        _batch.Add(output, "two");

        _batch.Flush();

        await string.Join(' ', _writes).Should().BeEqualTo("out:one out:a line of its own out:two");
    }

    [Test]
    public async Task FlushShouldNotWriteAgainWhatFailed()
    {
        await using ListWriter output = new("out", _writes) { Fails = true };

        _batch.Add(output, "one");

        try
        {
            _batch.Flush();
        }
        catch (IOException)
        {
            output.Fails = false;
        }

        _batch.Add(output, "two");
        _batch.Flush();

        await _writes.Single().Should().BeEqualTo("out:two");
    }

    private sealed class ListWriter(string name, List<string> writes) : TextWriter
    {
        public override Encoding Encoding => Encoding.UTF8;

        internal bool Fails { get; set; }

        public override void Write(ReadOnlySpan<char> buffer)
        {
            if (Fails)
                throw new IOException("The console is gone.");

            writes.Add($"{name}:{buffer}");
        }
    }
}
