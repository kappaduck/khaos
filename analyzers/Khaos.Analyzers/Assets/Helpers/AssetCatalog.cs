// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Shared;
using Microsoft.CodeAnalysis.Text;

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal sealed class AssetCatalog
{
    private static volatile AssetCatalog? _last;

    private readonly EquatableArray<AssetClass> _classes;
    private readonly SourceText[] _lists;
    private readonly EquatableArray<AssetKind> _loaders;

    private AssetCatalog(SourceText[] lists, EquatableArray<AssetClass> classes, EquatableArray<AssetKind> loaders)
    {
        _classes = classes;
        _lists = lists;
        _loaders = loaders;

        AssetClass[] all = classes.AsSpan().ToArray();
        string[] folders = [.. all.Select(static @class => @class.Folder)];

        Files = AssetList.Read(lists).AsSpan().ToArray();
        Kinds = new AssetKinds(loaders.AsSpan().ToArray());
        Trees = [.. all.Select(@class => AssetTree.Create(AssetClassFiles.Of(@class, folders, Files, Kinds)))];
    }

    internal string[] Files { get; }

    internal AssetKinds Kinds { get; }

    internal AssetTree[] Trees { get; }

    internal static AssetCatalog Of(SourceText[] lists, EquatableArray<AssetClass> classes, EquatableArray<AssetKind> loaders)
    {
        if (_last is { } last && last._classes.Equals(classes) && last._loaders.Equals(loaders) && HaveTheSameFiles(last._lists, lists))
            return last;

        AssetCatalog catalog = new(lists, classes, loaders);
        _last = catalog;

        return catalog;
    }

    private static bool HaveTheSameFiles(SourceText[] left, SourceText[] right)
        => left.Length == right.Length && left.Zip(right, static (one, other) => ReferenceEquals(one, other) || one.ContentEquals(other)).All(static same => same);
}
