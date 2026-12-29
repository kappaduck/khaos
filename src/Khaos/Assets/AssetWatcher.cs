// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Reflection;
using System.Runtime.Versioning;

namespace KappaDuck.Khaos.Assets;

internal sealed class AssetWatcher : IDisposable
{
    private const string SourceKey = "KhaosAssetsSource";

    private readonly FileSystemWatcher[] _folders;

    [UnsupportedOSPlatform("browser")]
    private AssetWatcher(IEnumerable<string> sources, ChangedAssetQueue queue)
        => _folders = [.. sources.Select(source => Watch(source, queue))];

    public void Dispose()
    {
        foreach (FileSystemWatcher folder in _folders)
            folder.Dispose();
    }

    internal static IReadOnlyList<string> SourcesOf(params ReadOnlySpan<Assembly?> assemblies)
    {
        List<string> sources = [];

        foreach (Assembly? assembly in assemblies)
        {
            string? source = assembly?.GetCustomAttributes<AssemblyMetadataAttribute>()
                                      .FirstOrDefault(static data => string.Equals(data.Key, SourceKey, StringComparison.Ordinal))
                                      ?.Value;

            if (source is not null && Directory.Exists(source) && !sources.Contains(source))
                sources.Add(source);
        }

        return sources;
    }

    [UnsupportedOSPlatform("browser")]
    internal static AssetWatcher Start(IEnumerable<string> sources, ChangedAssetQueue queue) => new(sources, queue);

    [UnsupportedOSPlatform("browser")]
    private static FileSystemWatcher Watch(string source, ChangedAssetQueue queue)
    {
        FileSystemWatcher watcher = new(source)
        {
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.CreationTime | NotifyFilters.FileName | NotifyFilters.LastWrite
        };

        watcher.Changed += (_, change) => queue.Add(source, change.FullPath);
        watcher.Created += (_, change) => queue.Add(source, change.FullPath);
        watcher.Renamed += (_, change) => queue.Add(source, change.FullPath);
        watcher.EnableRaisingEvents = true;

        return watcher;
    }
}
