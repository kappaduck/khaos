// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal sealed class AssetPlan
{
    private readonly Dictionary<ISymbol, AssetTree> _trees = [with(SymbolEqualityComparer.Default)];

    private AssetPlan(string[] files, KeyValuePair<INamedTypeSymbol, AssetClass>[] classes, KeyValuePair<INamedTypeSymbol, AssetKind>[] loaders)
    {
        Classes = classes;
        Files = files;
        Kinds = new AssetKinds(loaders.Select(static loader => loader.Value));
        Loaders = loaders;

        string[] folders = [.. classes.Select(static @class => @class.Value.Folder)];

        foreach (KeyValuePair<INamedTypeSymbol, AssetClass> @class in classes)
            _trees.Add(@class.Key, AssetTree.Create(AssetClassFiles.Of(@class.Value, folders, files, Kinds)));
    }

    internal KeyValuePair<INamedTypeSymbol, AssetClass>[] Classes { get; }

    internal string[] Files { get; }

    internal AssetKinds Kinds { get; }

    internal KeyValuePair<INamedTypeSymbol, AssetKind>[] Loaders { get; }

    internal static AssetPlan Create(Compilation compilation, AnalyzerOptions options, CancellationToken cancellationToken)
    {
        IEnumerable<AdditionalText> lists = options.AdditionalFiles.Where(file => AssetList.IsList(file, options.AnalyzerConfigOptionsProvider));
        List<KeyValuePair<INamedTypeSymbol, AssetClass>> classes = [];
        List<KeyValuePair<INamedTypeSymbol, AssetKind>> loaders = [];

        foreach (INamedTypeSymbol type in TypesOf(compilation.Assembly.GlobalNamespace))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (AssetFolderRules.AttributesOf(type, AssetLoaderRules.AttributeName).Any())
                loaders.AddRange(AssetLoaderRules.Read(type).Select(kind => new KeyValuePair<INamedTypeSymbol, AssetKind>(type, kind)));

            if (AssetFolderRules.AttributesOf(type, AssetFolderRules.AttributeName).Any() && AssetFolderRules.Read(type) is { } @class)
                classes.Add(new KeyValuePair<INamedTypeSymbol, AssetClass>(type, @class));
        }

        return new AssetPlan(AssetList.Read(lists, cancellationToken).AsSpan().ToArray(), InSourceOrder(classes), InSourceOrder(loaders));
    }

    internal AssetTree? GameTreeAt(SemanticModel model, int position)
    {
        return model.LookupNamespacesAndTypes(position, name: AssetPaths.GameName)
            .OfType<INamedTypeSymbol>()
            .Select(TreeOf)
            .FirstOrDefault(static tree => tree is not null);
    }

    internal AssetTree? TreeOf(INamedTypeSymbol type) => _trees.TryGetValue(type, out AssetTree? tree) ? tree : null;

    internal string? FullNameOf(string path) => _trees.Values.Select(tree => tree.FullNameOf(path)).FirstOrDefault(static name => name is not null);

    internal string? OwnerOf(string path)
    {
        return Classes
            .Where(@class => AssetPaths.IsIn(path, @class.Value.Folder) || string.Equals(path, @class.Value.Folder, StringComparison.Ordinal))
            .OrderByDescending(static @class => @class.Value.Folder.Length)
            .Select(static @class => @class.Value.Name)
            .FirstOrDefault();
    }

    private static KeyValuePair<INamedTypeSymbol, T>[] InSourceOrder<T>(IEnumerable<KeyValuePair<INamedTypeSymbol, T>> types)
    {
        return
        [
            .. types.OrderBy(static type => type.Key.Locations[0].SourceTree?.FilePath, StringComparer.Ordinal)
                    .ThenBy(static type => type.Key.Locations[0].SourceSpan.Start)
        ];
    }

    private static IEnumerable<INamedTypeSymbol> TypesOf(INamespaceOrTypeSymbol container)
    {
        foreach (INamespaceOrTypeSymbol member in container.GetMembers().OfType<INamespaceOrTypeSymbol>())
        {
            if (member is INamedTypeSymbol { TypeKind: TypeKind.Class } type)
                yield return type;

            foreach (INamedTypeSymbol nested in TypesOf(member))
                yield return nested;
        }
    }
}
