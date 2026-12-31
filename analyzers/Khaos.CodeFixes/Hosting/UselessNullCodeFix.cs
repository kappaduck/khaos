// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Composition;

namespace KappaDuck.Khaos.CodeFixes.Hosting;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(UselessNullCodeFix))]
public sealed class UselessNullCodeFix : CodeFixProvider
{
    private const string Title = "Remove the null!";
    private const string UselessNull = "KHAOS107";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [UselessNull];

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        EqualsValueClauseSyntax? initializer = root?.FindNode(context.Span).FirstAncestorOrSelf<EqualsValueClauseSyntax>();

        if (initializer is not null)
            context.RegisterCodeFix(CodeAction.Create(Title, cancellationToken => RemoveAsync(context.Document, initializer, cancellationToken), Title), context.Diagnostics);
    }

    private static async Task<Document> RemoveAsync(Document document, EqualsValueClauseSyntax initializer, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        int start = initializer.EqualsToken.GetPreviousToken().Span.End;
        int end = initializer.Parent is PropertyDeclarationSyntax property ? property.SemicolonToken.Span.End : initializer.Span.End;

        return document.WithText(text.Replace(TextSpan.FromBounds(start, end), string.Empty));
    }
}
