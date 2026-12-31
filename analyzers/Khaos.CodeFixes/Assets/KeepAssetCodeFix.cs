// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.CodeFixes.Assets.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Composition;

namespace KappaDuck.Khaos.CodeFixes.Assets;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(KeepAssetCodeFix))]
public sealed class KeepAssetCodeFix : CodeFixProvider
{
    private const string FolderProperty = "Folder";
    private const string KeepAsset = "KeepAsset";
    private const string UnusedAssets = "KHAOS414";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [UnusedAssets];

    /// <inheritdoc/>
    public override FixAllProvider? GetFixAllProvider() => null;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        if (!context.Diagnostics[0].Properties.TryGetValue(FolderProperty, out string? folder) || folder is null)
            return;

        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        SemanticModel? model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

        ClassDeclarationSyntax? declaration = root?.FindNode(context.Span).FirstAncestorOrSelf<ClassDeclarationSyntax>();

        if (declaration is null || model is null)
            return;

        INamedTypeSymbol? type = model.GetDeclaredSymbol(declaration, context.CancellationToken);

        if (type is null)
            return;

        if (!AssetAttributes.TryFindFolder(type, context.CancellationToken, out AttributeSyntax? attribute))
            return;

        Document? document = context.Document.Project.Solution.GetDocument(attribute.SyntaxTree);

        if (document is null)
            return;

        string arguments = $"({SymbolDisplay.FormatLiteral(folder, true)})";
        string title = $"Keep the files of '{folder}' with [{KeepAsset}]";

        context.RegisterCodeFix(CodeAction.Create(title, cancellationToken => AssetAttributes.AddAsync(document, attribute, KeepAsset, arguments, cancellationToken), title), context.Diagnostics);
    }
}
