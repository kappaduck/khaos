// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Shared;

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal sealed record AssetClassFiles(AssetClass Class, EquatableArray<AssetSource> Files)
{
    internal static AssetClassFiles Of(AssetClass @class, IReadOnlyCollection<string> folders, IEnumerable<string> files, AssetKinds kinds)
    {
        IEnumerable<AssetSource> named = files
            .Where(file => AssetPaths.IsNamedBy(file, @class.Folder, folders))
            .Select(file => (Path: file, Kind: kinds.Of(file)))
            .Where(static file => file.Kind is not null)
            .Select(static file => new AssetSource(file.Path, file.Kind!));

        IEnumerable<AssetPlaceholder> placeholders = @class.Placeholders.AsSpan().ToArray()
            .Where(placeholder => AssetPaths.IsNamedBy(placeholder.Path, @class.Folder, folders) && kinds.Of(placeholder.Path) is { IsImage: true });

        return new AssetClassFiles(@class with { Placeholders = placeholders.ToEquatableArray() }, named.ToEquatableArray());
    }
}
