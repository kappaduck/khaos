// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Composition;

namespace KappaDuck.Khaos.CodeFixes.Assets;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(StaticPartialCodeFix))]
public sealed class StaticPartialCodeFix : CodeFixProvider
{
    private const string AssetFolderShape = "KHAOS401";
    private const string Title = "Declare the class as static partial";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [AssetFolderShape];

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root?.FindNode(context.Span).FirstAncestorOrSelf<ClassDeclarationSyntax>() is not { TypeParameterList: null, Parent: not TypeDeclarationSyntax } declaration)
            return;

        SyntaxTokenList modifiers = declaration.Modifiers;

        if (modifiers.Any(SyntaxKind.StaticKeyword) && modifiers.Any(SyntaxKind.PartialKeyword) && !modifiers.Any(SyntaxKind.FileKeyword))
            return;

        context.RegisterCodeFix(CodeAction.Create(Title, cancellationToken => DeclareAsync(context.Document, declaration, cancellationToken), Title), context.Diagnostics);
    }

    private static async Task<Document> DeclareAsync(Document document, ClassDeclarationSyntax declaration, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        IEnumerable<string> kept = declaration.Modifiers
            .Where(static modifier => modifier.Kind() is not (SyntaxKind.AbstractKeyword or SyntaxKind.PartialKeyword or SyntaxKind.SealedKeyword or SyntaxKind.StaticKeyword))
            .Select(static modifier => modifier.IsKind(SyntaxKind.FileKeyword) ? "internal" : modifier.Text);

        int start = declaration.Modifiers.Count > 0 ? declaration.Modifiers[0].SpanStart : declaration.Keyword.SpanStart;
        TextChange change = new(TextSpan.FromBounds(start, declaration.Keyword.SpanStart), $"{string.Join(" ", [.. kept, "static", "partial"])} ");

        return document.WithText(text.WithChanges(change));
    }
}
