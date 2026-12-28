// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;

namespace KappaDuck.Khaos.Tests.Assets;

internal sealed class ChangedAssetQueueTests
{
    private const long QuietTicks = SteppedClock.Frequency / 10;

    private static readonly string _source = Path.Combine(Path.GetTempPath(), "pond", "assets");

    private readonly ChangedAssetQueue _queue;
    private readonly SteppedClock _clock = new();

    public ChangedAssetQueueTests() => _queue = new ChangedAssetQueue(_clock);

    [Test]
    public async Task PendingShouldBeFalseWithoutAChange()
    {
        await _queue.Pending.Should().BeFalse();
    }

    [Test]
    public async Task TakeQuietShouldLeaveAFileThatStillChanges()
    {
        _queue.Add(_source, Path.Combine(_source, "duck.png"));
        _clock.Advance(QuietTicks - 1);

        IReadOnlyList<ChangedAsset> quiet = _queue.TakeQuiet();

        await quiet.Should().BeEmpty();
    }

    [Test]
    public async Task PendingShouldStayTrueWhileAFileStillChanges()
    {
        _queue.Add(_source, Path.Combine(_source, "duck.png"));
        _clock.Advance(QuietTicks - 1);

        _ = _queue.TakeQuiet();

        await _queue.Pending.Should().BeTrue();
    }

    [Test]
    public async Task TakeQuietShouldGiveAFileOnce()
    {
        string file = Path.Combine(_source, "duck.png");

        _queue.Add(_source, file);
        _queue.Add(_source, file);
        _clock.Advance(QuietTicks);

        IReadOnlyList<ChangedAsset> quiet = _queue.TakeQuiet();

        await quiet.Count.Should().BeEqualTo(1);
    }

    [Test]
    public async Task TakeQuietShouldGiveTheNameTheGameLoadsTheFileBy()
    {
        _queue.Add(_source, Path.Combine(_source, "sprites", "duck.png"));
        _clock.Advance(QuietTicks);

        IReadOnlyList<ChangedAsset> quiet = _queue.TakeQuiet();

        await quiet[0].Key.Should().BeEqualTo("assets/sprites/duck.png");
    }

    [Test]
    public async Task PendingShouldBeFalseOnceTheFilesAreTaken()
    {
        _queue.Add(_source, Path.Combine(_source, "duck.png"));
        _clock.Advance(QuietTicks);

        _ = _queue.TakeQuiet();

        await _queue.Pending.Should().BeFalse();
    }

    [Test]
    [Arguments(0)]
    [Arguments(3)]
    public async Task TryAgainShouldReturnTrueBeforeTheFifthAttempt(int attempts)
    {
        bool again = _queue.TryAgain(new ChangedAsset("assets/duck.png", "duck.png", attempts));

        await again.Should().BeTrue();
    }

    [Test]
    public async Task TryAgainShouldReturnFalseAfterTheFifthAttempt()
    {
        bool again = _queue.TryAgain(new ChangedAsset("assets/duck.png", "duck.png", 4));

        await again.Should().BeFalse();
    }

    [Test]
    public async Task TryAgainShouldGiveTheFileBackWithOneMoreAttempt()
    {
        _ = _queue.TryAgain(new ChangedAsset("assets/duck.png", "duck.png", 2));
        _clock.Advance(QuietTicks);
        ChangedAsset again = _queue.TakeQuiet()[0];

        await again.Attempts.Should().BeEqualTo(3);
    }

    [Test]
    public async Task PendingShouldStayFalseOnceTryAgainGivesUp()
    {
        _ = _queue.TryAgain(new ChangedAsset("assets/duck.png", "duck.png", 4));

        await _queue.Pending.Should().BeFalse();
    }
}
