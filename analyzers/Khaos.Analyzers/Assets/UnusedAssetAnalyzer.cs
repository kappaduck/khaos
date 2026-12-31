// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Globalization;

namespace KappaDuck.Khaos.Analyzers.Assets;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UnusedAssetAnalyzer : DiagnosticAnalyzer
{
    private const string AttributesNamespace = "KappaDuck.Khaos.Assets";
    private const string FolderProperty = "Folder";
    private const int MaxListedFiles = 5;

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.UnusedAssets];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            if (start.Compilation.GetTypeByMetadataName(AssetFolderRules.AttributeName) is null)
                return;

            ConcurrentDictionary<IPropertySymbol, bool> properties = new(SymbolEqualityComparer.Default);
            ConcurrentDictionary<string, bool> texts = new(StringComparer.Ordinal);

            start.RegisterOperationAction(context => AddProperty((IPropertyReferenceOperation)context.Operation, properties), OperationKind.PropertyReference);
            start.RegisterOperationAction(context => AddText((ILiteralOperation)context.Operation, texts), OperationKind.Literal);
            start.RegisterCompilationEndAction(context => Report(context, properties, texts));
        });
    }

    private static void AddProperty(IPropertyReferenceOperation reference, ConcurrentDictionary<IPropertySymbol, bool> properties)
    {
        if (!reference.Property.IsReadOnly)
            return;

        bool whole = reference.Parent is not IPropertyReferenceOperation;
        _ = properties.AddOrUpdate(reference.Property, whole, (_, before) => before || whole);
    }

    private static void AddText(ILiteralOperation literal, ConcurrentDictionary<string, bool> texts)
    {
        if (literal.ConstantValue.Value is string text && (AssetPaths.Normalize(text) ?? FolderOf(text)) is not null && !IsInKhaosAttribute(literal))
            _ = texts.TryAdd(text, true);
    }

    private static string? FolderOf(string text)
    {
        int name = text.LastIndexOfAny(['/', '\\']);

        return name < 0 ? null : AssetPaths.Normalize(text[..name]);
    }

    private static bool IsInKhaosAttribute(IOperation operation)
    {
        for (IOperation? parent = operation.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is IObjectCreationOperation { Parent: IAttributeOperation } attribute)
                return string.Equals(attribute.Type?.ContainingNamespace.ToDisplayString(), AttributesNamespace, StringComparison.Ordinal);
        }

        return false;
    }

    private static void Report(CompilationAnalysisContext context, ConcurrentDictionary<IPropertySymbol, bool> properties, ConcurrentDictionary<string, bool> texts)
    {
        AssetPlan plan = AssetPlan.Create(context.Compilation, context.Options, context.CancellationToken);

        if (plan.Classes.Length == 0)
            return;

        HashSet<string> used = new(properties.Select(property => PathOf(property.Key, property.Value, plan)).Concat(PathsOf(texts.Keys, plan)).OfType<string>(), StringComparer.Ordinal);

        foreach (INamedTypeSymbol type in plan.Classes.Select(static @class => @class.Key).Where(static type => type.DeclaredAccessibility != Accessibility.Public))
        {
            if (!plan.TryGetTree(type, out AssetTree? tree))
                continue;

            IEnumerable<string?> kept = AssetFolderRules.AttributesOf(type, AssetFolderRules.KeepName).Select(static attribute => AssetPaths.Normalize(AssetFolderRules.TextOf(attribute, 0)));
            HashSet<string> covered = new(used.Concat(kept.OfType<string>()), StringComparer.Ordinal);

            foreach (AssetFolder folder in tree.AllFolders)
            {
                AssetFile[] unused = [.. folder.Files.Where(file => file.Placeholder is null && !IsCovered(file.Path, covered))];

                if (unused.Length > 0)
                {
                    ImmutableDictionary<string, string?> forQuickAction = ImmutableDictionary<string, string?>.Empty.Add(FolderProperty, folder.Path);
                    context.ReportDiagnostic(Diagnostic.Create(Descriptors.UnusedAssets, type.Locations[0], forQuickAction, folder.Path, Describe(unused)));
                }
            }
        }
    }

    private static string? PathOf(IPropertySymbol property, bool whole, AssetPlan plan)
    {
        INamedTypeSymbol type = property.ContainingType;

        if (!plan.TryGetTree(type.ContainingType ?? type, out AssetTree? tree))
            return null;

        AssetFolder? folder = type.IsExtension ? tree.Root : tree.FolderOf(type);

        if (folder is null)
            return null;

        if (folder.Files.Find(file => string.Equals(file.Name, property.Name, StringComparison.Ordinal)) is { } file)
            return file.Path;

        return whole ? folder.Folders.Find(child => string.Equals(child.Name, property.Name, StringComparison.Ordinal))?.Path : null;
    }

    private static IEnumerable<string?> PathsOf(IEnumerable<string> texts, AssetPlan plan)
    {
        HashSet<string> known = [with(StringComparer.Ordinal)];

        foreach (string file in plan.Files)
            AddWithFolders(known, file);

        return texts.Select(text => AssetPaths.Normalize(text) is { } path && known.Contains(path) ? path : FolderOf(text));
    }

    private static void AddWithFolders(HashSet<string> known, string file)
    {
        string? path = file;

        while (path is not null && known.Add(path))
            path = ParentOf(path);
    }

    private static bool IsCovered(string file, HashSet<string> covered)
    {
        string? path = file;

        while (path is not null && !covered.Contains(path))
            path = ParentOf(path);

        return path is not null;
    }

    private static string? ParentOf(string path)
    {
        int slash = path.LastIndexOf('/');

        return slash < 0 ? null : path[..slash];
    }

    private static string Describe(AssetFile[] files)
    {
        string names = string.Join(", ", files.Take(MaxListedFiles).Select(static file => $"'{file.Path[(file.Path.LastIndexOf('/') + 1)..]}'"));
        int others = files.Length - MaxListedFiles;

        return others > 0 ? $"{names} and {others.ToString(CultureInfo.InvariantCulture)} more" : names;
    }
}
