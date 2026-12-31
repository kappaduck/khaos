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
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(WrittenAssetCodeFix))]
public sealed class WrittenAssetCodeFix : CodeFixProvider
{
    private const string AssetLoaderShape = "KHAOS411";
    private const string AssetNameHidden = "KHAOS407";
    private const string PlaceholderShape = "KHAOS408";
    private const string WrittenProperty = "Written";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [AssetLoaderShape, AssetNameHidden, PlaceholderShape];

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        if (!context.Diagnostics[0].Properties.TryGetValue(WrittenProperty, out string? written) || written is null)
            return;

        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        TextSpan span = context.Span;

        if (root?.FindNode(span).FirstAncestorOrSelf<AttributeSyntax>() is { } attribute)
        {
            if (attribute.ArgumentList?.Arguments.FirstOrDefault()?.Expression is not LiteralExpressionSyntax text)
                return;

            span = text.Span;
            written = SymbolDisplay.FormatLiteral(written, true);
        }

        context.RegisterCodeFix(CodeAction.Create($"Write {written}", cancellationToken => WriteAsync(context.Document, span, written, cancellationToken), nameof(WrittenAssetCodeFix)), context.Diagnostics);
    }

    private static async Task<Document> WriteAsync(Document document, TextSpan span, string written, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        return document.WithText(text.Replace(span, written));
    }
}
