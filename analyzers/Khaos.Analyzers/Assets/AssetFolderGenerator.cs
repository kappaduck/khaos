// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets.Helpers;
using KappaDuck.Khaos.Analyzers.Shared;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Globalization;

namespace KappaDuck.Khaos.Analyzers.Assets;

[Generator(LanguageNames.CSharp)]
public sealed class AssetFolderGenerator : IIncrementalGenerator
{
    private const string AssetType = "global::KappaDuck.Khaos.Assets.Asset";
    private const string ClassesTracking = "AssetClasses";
    private const string FilesTracking = "AssetFiles";
    private const string LibraryType = "global::KappaDuck.Khaos.Assets.AssetLibrary";
    private const string LoadersTracking = "AssetLoaders";
    private const string SourcesTracking = "AssetSources";

    private static readonly HashSet<string> _objectMembers =
    [
        with(StringComparer.Ordinal),
        nameof(Equals),
        nameof(GetHashCode),
        nameof(GetType),
        nameof(MemberwiseClone),
        nameof(ReferenceEquals),
        nameof(ToString)
    ];

    /// <inheritdoc/>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValueProvider<EquatableArray<AssetClass>> classes = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                AssetFolderRules.AttributeName,
                static (node, _) => node is ClassDeclarationSyntax,
                static (syntax, _) => AssetFolderRules.Read((INamedTypeSymbol)syntax.TargetSymbol))
            .Where(static @class => @class is not null)
            .Select(static (@class, _) => @class!)
            .Collect()
            .Select(static (classes, _) => classes.GroupBy(static @class => @class.Folder, StringComparer.Ordinal).Select(static same => same.First()).ToEquatableArray())
            .WithTrackingName(ClassesTracking);

        IncrementalValueProvider<EquatableArray<string>> files = context.AdditionalTextsProvider
            .Combine(context.AnalyzerConfigOptionsProvider)
            .Where(static file => AssetList.IsList(file.Left, file.Right))
            .Select(static (file, _) => file.Left)
            .Collect()
            .Select(static (lists, cancellationToken) => AssetList.Read(lists, cancellationToken))
            .WithTrackingName(FilesTracking);

        IncrementalValueProvider<EquatableArray<AssetKind>> loaders = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                AssetLoaderRules.AttributeName,
                static (node, _) => node is ClassDeclarationSyntax or RecordDeclarationSyntax,
                static (syntax, _) => AssetLoaderRules.Read((INamedTypeSymbol)syntax.TargetSymbol).ToEquatableArray())
            .Collect()
            .Select(static (loaders, _) => loaders.SelectMany(static kinds => kinds.AsSpan().ToArray()).GroupBy(static kind => kind.Extension, StringComparer.Ordinal).Select(static same => same.First()).ToEquatableArray())
            .WithTrackingName(LoadersTracking);

        IncrementalValuesProvider<AssetClassFiles> sources = classes
            .Combine(files)
            .Combine(loaders)
            .SelectMany(static (all, _) => FilesOf(all.Left.Left, all.Left.Right, all.Right))
            .WithTrackingName(SourcesTracking);

        context.RegisterSourceOutput(sources, static (output, source) => output.AddSource(HintName(source.Class), Emit(source)));
    }

    internal static string HintName(AssetClass @class)
        => @class.Namespace is null ? $"{@class.Name}.Assets.g.cs" : $"{@class.Namespace}.{@class.Name}.Assets.g.cs";

    private static ImmutableArray<AssetClassFiles> FilesOf(EquatableArray<AssetClass> classes, EquatableArray<string> files, EquatableArray<AssetKind> loaders)
    {
        AssetKinds kinds = new(loaders.AsSpan().ToArray());
        AssetClass[] all = classes.AsSpan().ToArray();
        string[] folders = [.. all.Select(static @class => @class.Folder)];
        string[] paths = files.AsSpan().ToArray();

        return [.. all.Select(@class => AssetClassFiles.Of(@class, folders, paths, kinds))];
    }

    private static string Emit(AssetClassFiles files)
    {
        AssetTree tree = AssetTree.Create(files);

        using CodeSourceBuilder builder = new();

        if (files.Class.Namespace is not null)
        {
            builder.AppendLine($"namespace {files.Class.Namespace};")
                   .AppendLine();
        }

        using (builder.AppendBlock($"static partial class {Identifiers.Escape(files.Class.Name)}"))
        {
            EmitNames(builder, tree.Root, "static ");
            EmitNamesOfTheGame(builder, tree.Root);

            foreach (AssetFolder folder in tree.AllFolders().Skip(1))
            {
                builder.AppendLine()
                       .AppendLine("/// <summary>")
                       .AppendLine($"/// Names the files of <c>{Escape(folder.Path)}</c>.")
                       .AppendLine("/// </summary>");

                using (builder.AppendBlock($"public readonly struct {folder.TypeName}"))
                    EmitNames(builder, folder, string.Empty);
            }
        }

        return builder.ToString();
    }

    private static void EmitNamesOfTheGame(CodeSourceBuilder builder, AssetFolder root)
    {
        if (!AssetPaths.IsGameName(root.Name) || (root.Folders.Count == 0 && root.Files.Count == 0))
            return;

        builder.AppendLine()
               .AppendLine("/// <summary>")
               .AppendLine($"/// Gives the names of <c>{Escape(root.Path)}</c> to the property <c>Assets</c> of the game.")
               .AppendLine("/// </summary>")
               .AppendLine("/// <param name=\"library\">The assets of the game.</param>");

        using (builder.AppendBlock($"extension({LibraryType} library)"))
            EmitNames(builder, root, string.Empty, false);
    }

    private static void EmitNames(CodeSourceBuilder builder, AssetFolder folder, string modifiers, bool hides = true)
    {
        bool first = true;

        foreach (AssetFolder child in folder.Folders)
        {
            Separate(builder, ref first);

            builder.AppendLine("/// <summary>")
                   .AppendLine($"/// Gets the names of the files of <c>{Escape(child.Path)}</c>.")
                   .AppendLine("/// </summary>")
                   .AppendLine($"public {modifiers}{New(child.Name, hides)}{child.TypeName} {child.Name} => default;");
        }

        foreach (AssetFile file in folder.Files)
        {
            Separate(builder, ref first);

            builder.AppendLine("/// <summary>")
                   .AppendLine($"/// Gets the name of the {(file.Kind.IsImage ? "image" : "file")} <c>{Escape(file.Path)}</c>{Describe(file.Placeholder)}.")
                   .AppendLine("/// </summary>")
                   .AppendLine($"{(file.Kind.IsPublic ? "public" : "internal")} {modifiers}{New(file.Name, hides)}{AssetType}<{file.Kind.TypeName}> {file.Name} => {AssetType}.{Create(file)};");
        }
    }

    private static void Separate(CodeSourceBuilder builder, ref bool first)
    {
        if (!first)
            builder.AppendLine();

        first = false;
    }

    private static string New(string name, bool hides) => hides && _objectMembers.Contains(name) ? "new " : string.Empty;

    private static string Describe(AssetPlaceholder? placeholder) => placeholder is null ? string.Empty : ", which is not drawn yet";

    private static string Create(AssetFile file)
    {
        string path = SymbolDisplay.FormatLiteral(file.Path, true);

        return file.Placeholder is { } placeholder
            ? $"PlaceholderImage({path}, {placeholder.Width.ToString(CultureInfo.InvariantCulture)}, {placeholder.Height.ToString(CultureInfo.InvariantCulture)})"
            : $"{file.Kind.Create}({path})";
    }

    private static string Escape(string path) => path.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
}
