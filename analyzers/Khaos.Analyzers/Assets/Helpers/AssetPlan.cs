// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Shared;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal sealed class AssetPlan
{
    private readonly AssetCatalog _catalog;
    private readonly Dictionary<ISymbol, AssetTree> _trees = [with(SymbolEqualityComparer.Default)];

    private AssetPlan(SourceText[] lists, KeyValuePair<INamedTypeSymbol, AssetClass>[] classes, KeyValuePair<INamedTypeSymbol, AssetKind>[] loaders, bool hasClass)
    {
        _catalog = AssetCatalog.Of(lists, classes.Select(static @class => @class.Value).ToEquatableArray(), loaders.Select(static loader => loader.Value).ToEquatableArray());

        Classes = classes;
        HasClass = hasClass;
        Loaders = loaders;

        for (int i = 0; i < classes.Length; i++)
            _trees.Add(classes[i].Key, _catalog.Trees[i]);
    }

    internal KeyValuePair<INamedTypeSymbol, AssetClass>[] Classes { get; }

    internal string[] Files => _catalog.Files;

    internal bool HasClass { get; }

    internal AssetKinds Kinds => _catalog.Kinds;

    internal KeyValuePair<INamedTypeSymbol, AssetKind>[] Loaders { get; }

    internal static AssetPlan Create(Compilation compilation, AnalyzerOptions options, CancellationToken cancellationToken)
    {
        IEnumerable<AdditionalText> lists = options.AdditionalFiles.Where(file => AssetList.IsList(file, options.AnalyzerConfigOptionsProvider));
        List<KeyValuePair<INamedTypeSymbol, AssetClass>> classes = [];
        List<KeyValuePair<INamedTypeSymbol, AssetKind>> loaders = [];
        bool hasClass = false;

        foreach (INamedTypeSymbol type in TypesOf(compilation))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (AssetFolderRules.AttributesOf(type, AssetLoaderRules.AttributeName).Any())
                loaders.AddRange(AssetLoaderRules.Read(type).Select(kind => new KeyValuePair<INamedTypeSymbol, AssetKind>(type, kind)));

            if (!AssetFolderRules.AttributesOf(type, AssetFolderRules.AttributeName).Any())
                continue;

            hasClass = true;

            if (AssetFolderRules.Read(type) is { } @class)
                classes.Add(new KeyValuePair<INamedTypeSymbol, AssetClass>(type, @class));
        }

        return new AssetPlan(AssetList.TextsOf(lists, cancellationToken), InSourceOrder(classes), InSourceOrder(loaders), hasClass);
    }

    internal (string? FullName, string? Qualifier) FullNameOf(string path)
        => _trees.Values.Select(tree => (FullName: tree.FullNameOf(path), tree.Qualifier)).FirstOrDefault(static name => name.FullName is not null);

    internal string? OwnerOf(string path)
    {
        return Classes
            .Where(@class => AssetPaths.IsIn(path, @class.Value.Folder) || string.Equals(path, @class.Value.Folder, StringComparison.Ordinal))
            .OrderByDescending(static @class => @class.Value.Folder.Length)
            .Select(static @class => @class.Value.Name)
            .FirstOrDefault();
    }

    internal bool TryGetGameTree(SemanticModel model, int position, [NotNullWhen(true)] out AssetTree? tree)
    {
        tree = null;

        foreach (INamedTypeSymbol type in model.LookupNamespacesAndTypes(position, name: AssetPaths.GameName).OfType<INamedTypeSymbol>())
        {
            if (TryGetTree(type, out tree))
                return true;
        }

        return false;
    }

    internal bool TryGetTree(INamedTypeSymbol type, [NotNullWhen(true)] out AssetTree? tree) => _trees.TryGetValue(type, out tree);

    private static KeyValuePair<INamedTypeSymbol, T>[] InSourceOrder<T>(IEnumerable<KeyValuePair<INamedTypeSymbol, T>> types)
    {
        return
        [
            .. types.OrderBy(static type => type.Key.Locations[0].SourceTree?.FilePath, StringComparer.Ordinal)
                    .ThenBy(static type => type.Key.Locations[0].SourceSpan.Start)
        ];
    }

    private static List<INamedTypeSymbol> TypesOf(Compilation compilation)
    {
        List<INamedTypeSymbol> types = [];
        AddTypes(types, compilation.Assembly.GlobalNamespace);

        return types;
    }

    private static void AddTypes(List<INamedTypeSymbol> types, INamespaceSymbol @namespace)
    {
        foreach (INamespaceSymbol child in @namespace.GetNamespaceMembers())
            AddTypes(types, child);

        // GetMembers would build every property of the generated names, on each key.
        foreach (INamedTypeSymbol type in @namespace.GetTypeMembers())
            AddWithNested(types, type);
    }

    private static void AddWithNested(List<INamedTypeSymbol> types, INamedTypeSymbol type)
    {
        if (type.TypeKind == TypeKind.Class)
            types.Add(type);

        foreach (INamedTypeSymbol nested in type.GetTypeMembers())
            AddWithNested(types, nested);
    }
}
