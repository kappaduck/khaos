// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Composition;

namespace KappaDuck.Khaos.CodeFixes.Assets;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(DrawnPlaceholderCodeFix))]
public sealed class DrawnPlaceholderCodeFix : CodeFixProvider
{
    private const string PlaceholderWithFile = "KHAOS017";
    private const string Title = "Remove the [PlaceholderImage] of an image that is there";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [PlaceholderWithFile];

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider()
        => FixAllProvider.Create(static async (context, document, diagnostics) => await RemoveAsync(document, diagnostics, context.CancellationToken).ConfigureAwait(false));

    /// <inheritdoc/>
    public override Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        context.RegisterCodeFix(CodeAction.Create(Title, cancellationToken => RemoveAsync(context.Document, context.Diagnostics, cancellationToken), Title), context.Diagnostics);
        return Task.CompletedTask;
    }

    private static async Task<Document> RemoveAsync(Document document, ImmutableArray<Diagnostic> diagnostics, CancellationToken cancellationToken)
    {
        SyntaxNode? root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root is null)
            return document;

        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        IEnumerable<TextChange> changes = diagnostics
            .Select(diagnostic => root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<AttributeSyntax>())
            .OfType<AttributeSyntax>()
            .GroupBy(static attribute => (AttributeListSyntax)attribute.Parent!)
            .SelectMany(drawn => SpansOf(drawn.Key, [.. drawn], text))
            .OrderBy(static span => span.Start)
            .Select(static span => new TextChange(span, string.Empty));

        return document.WithText(text.WithChanges(changes));
    }

    private static IEnumerable<TextSpan> SpansOf(AttributeListSyntax list, HashSet<AttributeSyntax> drawn, SourceText text)
    {
        SeparatedSyntaxList<AttributeSyntax> attributes = list.Attributes;

        if (drawn.Count == attributes.Count)
            return [SpanOf(list, text)];

        int firstKept = attributes.IndexOf(attribute => !drawn.Contains(attribute));

        return drawn.Select(attributes.IndexOf).Select(index => index < firstKept
            ? TextSpan.FromBounds(attributes[index].SpanStart, attributes[index + 1].SpanStart)
            : TextSpan.FromBounds(attributes[index - 1].Span.End, attributes[index].Span.End));
    }

    private static TextSpan SpanOf(AttributeListSyntax list, SourceText text)
    {
        TextLine first = text.Lines.GetLineFromPosition(list.SpanStart);
        TextLine last = text.Lines.GetLineFromPosition(list.Span.End);

        bool alone = string.IsNullOrWhiteSpace(text.ToString(TextSpan.FromBounds(first.Start, list.SpanStart)))
            && string.IsNullOrWhiteSpace(text.ToString(TextSpan.FromBounds(list.Span.End, last.End)));

        return alone ? TextSpan.FromBounds(first.Start, last.EndIncludingLineBreak) : TextSpan.FromBounds(list.SpanStart, list.FullSpan.End);
    }
}
