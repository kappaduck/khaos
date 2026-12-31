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

namespace KappaDuck.Khaos.CodeFixes.Events;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(EventGroupShapeCodeFix))]
public sealed class EventGroupShapeCodeFix : CodeFixProvider
{
    private const string EventGroupShape = "KHAOS201";
    private const string Title = "Declare the group as a readonly partial struct";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [EventGroupShape];

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root?.FindNode(context.Span).FirstAncestorOrSelf<TypeDeclarationSyntax>() is not StructDeclarationSyntax { TypeParameterList: null, Parent: not TypeDeclarationSyntax } declaration)
            return;

        context.RegisterCodeFix(CodeAction.Create(Title, cancellationToken => DeclareAsync(context.Document, declaration, cancellationToken), Title), context.Diagnostics);
    }

    private static async Task<Document> DeclareAsync(Document document, StructDeclarationSyntax declaration, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        IEnumerable<string> kept = declaration.Modifiers
            .Where(static modifier => modifier.Kind() is not (SyntaxKind.PartialKeyword or SyntaxKind.ReadOnlyKeyword or SyntaxKind.RefKeyword))
            .Select(static modifier => modifier.IsKind(SyntaxKind.FileKeyword) ? "internal" : modifier.Text);

        int start = declaration.Modifiers.Count > 0 ? declaration.Modifiers[0].SpanStart : declaration.Keyword.SpanStart;

        return document.WithText(text.Replace(TextSpan.FromBounds(start, declaration.Keyword.SpanStart), $"{string.Join(" ", [.. kept, "readonly", "partial"])} "));
    }
}
