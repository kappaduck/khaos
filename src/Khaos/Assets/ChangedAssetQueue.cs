// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Collections.Concurrent;

namespace KappaDuck.Khaos.Assets;

internal sealed class ChangedAssetQueue(TimeProvider clock)
{
    private const int MaxAttempts = 5;

    private static readonly TimeSpan _quietTime = TimeSpan.FromMilliseconds(100);

    private readonly ConcurrentQueue<(ChangedAsset Asset, long Time)> _received = [];
    private readonly Dictionary<ChangedAsset, long> _waiting = [];

    internal bool Pending => !_received.IsEmpty || _waiting.Count > 0;

    internal void Add(string source, string file)
    {
        ChangedAsset asset = new($"assets/{Path.GetRelativePath(source, file).Replace('\\', '/')}", file, 0);
        _received.Enqueue((asset, clock.GetTimestamp()));
    }

    internal IReadOnlyList<ChangedAsset> TakeQuiet()
    {
        while (_received.TryDequeue(out (ChangedAsset Asset, long Time) received))
            _waiting[received.Asset] = received.Time;

        ChangedAsset[] quiet = [.. _waiting.Where(waiting => clock.GetElapsedTime(waiting.Value) >= _quietTime).Select(static waiting => waiting.Key)];

        foreach (ChangedAsset asset in quiet)
            _ = _waiting.Remove(asset);

        return quiet;
    }

    internal bool TryAgain(ChangedAsset asset)
    {
        if (asset.Attempts + 1 >= MaxAttempts)
            return false;

        _waiting[asset with { Attempts = asset.Attempts + 1 }] = clock.GetTimestamp();
        return true;
    }
}
