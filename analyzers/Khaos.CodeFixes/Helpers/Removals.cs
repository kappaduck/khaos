// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace KappaDuck.Khaos.CodeFixes.Helpers;

internal static class Removals
{
    internal static IEnumerable<TextChange> Of(IEnumerable<AttributeSyntax> attributes, SourceText text)
    {
        return attributes
            .GroupBy(static attribute => (AttributeListSyntax)attribute.Parent!)
            .SelectMany(removed => SpansOf(removed.Key, [.. removed], text))
            .OrderBy(static span => span.Start)
            .Select(static span => new TextChange(span, string.Empty));
    }

    internal static TextSpan Of<TNode>(SeparatedSyntaxList<TNode> list, int index) where TNode : SyntaxNode
    {
        if (list.Count == 1)
            return list[0].Span;

        return index < list.Count - 1
            ? TextSpan.FromBounds(list[index].SpanStart, list[index + 1].SpanStart)
            : TextSpan.FromBounds(list[index - 1].Span.End, list[index].Span.End);
    }

    internal static TextSpan OfLines(SyntaxNode node, SourceText text)
    {
        TextLine first = text.Lines.GetLineFromPosition(node.SpanStart);
        TextLine last = text.Lines.GetLineFromPosition(node.Span.End);

        bool alone = string.IsNullOrWhiteSpace(text.ToString(TextSpan.FromBounds(first.Start, node.SpanStart)))
            && string.IsNullOrWhiteSpace(text.ToString(TextSpan.FromBounds(node.Span.End, last.End)));

        return alone ? TextSpan.FromBounds(first.Start, last.EndIncludingLineBreak) : TextSpan.FromBounds(node.SpanStart, node.FullSpan.End);
    }

    private static IEnumerable<TextSpan> SpansOf(AttributeListSyntax list, HashSet<AttributeSyntax> removed, SourceText text)
    {
        SeparatedSyntaxList<AttributeSyntax> attributes = list.Attributes;

        if (removed.Count == attributes.Count)
            return [OfLines(list, text)];

        int firstKept = attributes.IndexOf(attribute => !removed.Contains(attribute));

        return removed.Select(attributes.IndexOf).Select(index => index < firstKept
            ? TextSpan.FromBounds(attributes[index].SpanStart, attributes[index + 1].SpanStart)
            : TextSpan.FromBounds(attributes[index - 1].Span.End, attributes[index].Span.End));
    }
}
