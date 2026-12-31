// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets.Helpers;
using KappaDuck.Khaos.CodeFixes.Assets.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Composition;
using System.Text;

namespace KappaDuck.Khaos.CodeFixes.Assets;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(PlaceholderImageCodeFix))]
public sealed class PlaceholderImageCodeFix : CodeFixProvider
{
    private const string AssetWithoutFile = "KHAOS402";
    private const string FolderProperty = "Folder";
    private const string PlaceholderImage = "PlaceholderImage";
    private const int Size = 64;

    private static readonly string[] _assetMembers = [nameof(Equals), nameof(GetHashCode), nameof(GetType), "Path", nameof(ToString)];

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [AssetWithoutFile];

    /// <inheritdoc/>
    public override FixAllProvider? GetFixAllProvider() => null;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        if (!context.Diagnostics[0].Properties.TryGetValue(FolderProperty, out string? folder) || folder is null)
            return;

        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        SemanticModel? model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

        MemberAccessExpressionSyntax? access = root?.FindNode(context.Span).FirstAncestorOrSelf<MemberAccessExpressionSyntax>();

        if (access is null || model is null)
            return;

        if (!AssetNames.TryFindFolder(access, model, context.CancellationToken, out INamedTypeSymbol? folderType))
            return;

        INamedTypeSymbol type = folderType.ContainingType ?? folderType;

        if (!AssetAttributes.TryFindFolder(type, context.CancellationToken, out AttributeSyntax? attribute))
            return;

        Document? document = context.Document.Project.Solution.GetDocument(attribute.SyntaxTree);

        if (document is null)
            return;

        (string Name, string File)[] missing = [.. MissingNames(access).Select(static name => (name, FileNameOf(name)))];

        if (!Array.TrueForAll(missing, static part => string.Equals(AssetPaths.NameOf(part.File), part.Name, StringComparison.Ordinal)))
            return;

        string path = $"{folder}/{string.Join("/", missing.Select(static part => part.File))}.png";
        string title = $"Add [PlaceholderImage(\"{path}\", {Size}, {Size})] to '{type.Name}'";

        context.RegisterCodeFix(CodeAction.Create(title, cancellationToken => AssetAttributes.AddAsync(document, attribute, PlaceholderImage, $"({SymbolDisplay.FormatLiteral(path, true)}, {Size}, {Size})", cancellationToken), title), context.Diagnostics);
    }

    private static List<string> MissingNames(MemberAccessExpressionSyntax access)
    {
        List<string> names = [access.Name.Identifier.ValueText];

        for (SyntaxNode? node = access.Parent; node is MemberAccessExpressionSyntax next && !IsAssetMember(next); node = node.Parent)
            names.Add(next.Name.Identifier.ValueText);

        return names;
    }

    private static bool IsAssetMember(MemberAccessExpressionSyntax access) => _assetMembers.Contains(access.Name.Identifier.ValueText, StringComparer.Ordinal);

    private static string FileNameOf(string name)
    {
        string written = name.TrimStart('_');
        StringBuilder file = new(written.Length + 4);

        for (int i = 0; i < written.Length; i++)
        {
            bool starts = i > 0 && char.IsUpper(written[i]);

            if (starts && char.IsUpper(written[i - 1]))
                return written;

            if (starts)
                file.Append('-');

            file.Append(char.ToLowerInvariant(written[i]));
        }

        return file.ToString();
    }
}
