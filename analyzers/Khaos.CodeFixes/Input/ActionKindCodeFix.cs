// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.CodeFixes.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Composition;

namespace KappaDuck.Khaos.CodeFixes.Input;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(ActionKindCodeFix))]
public sealed class ActionKindCodeFix : CodeFixProvider
{
    private const string ActionKind = "KHAOS303";
    private const string InputNamespace = "KappaDuck.Khaos.Input";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [ActionKind];

    /// <inheritdoc/>
    public override FixAllProvider? GetFixAllProvider() => null;

    private static readonly string[] _kinds = ["Button", "Axis", "Stick"];

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        SemanticModel? model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

        EnumMemberDeclarationSyntax? action = root?.FindNode(context.Span).FirstAncestorOrSelf<EnumMemberDeclarationSyntax>();

        if (action is null || model is null)
            return;

        ILookup<string, AttributeSyntax> given = action.AttributeLists
            .SelectMany(static list => list.Attributes)
            .ToLookup(attribute => KindOf(attribute, model, context.CancellationToken) ?? string.Empty, StringComparer.Ordinal);

        string[] kinds = [.. _kinds.Where(kind => given[kind].Any())];

        foreach (string kind in kinds.Length == 0 ? _kinds : kinds)
        {
            string title = kinds.Length == 0 ? $"Mark '{action.Identifier.ValueText}' as a [{kind}]" : $"Keep '{action.Identifier.ValueText}' as a [{kind}]";
            AttributeSyntax[] others = [.. kinds.Where(other => other != kind).SelectMany(other => given[other])];

            context.RegisterCodeFix(
                CodeAction.Create(title, cancellationToken => kinds.Length == 0 ? MarkAsync(context.Document, action, kind, cancellationToken) : KeepAsync(context.Document, others, cancellationToken), title),
                context.Diagnostics);
        }
    }

    private static async Task<Document> KeepAsync(Document document, AttributeSyntax[] others, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        return document.WithText(text.WithChanges(Removals.Of(others, text)));
    }

    private static string? KindOf(AttributeSyntax attribute, SemanticModel model, CancellationToken cancellationToken)
    {
        INamedTypeSymbol? type = model.GetTypeInfo(attribute, cancellationToken).Type as INamedTypeSymbol;

        return type?.ContainingNamespace.ToDisplayString() == InputNamespace ? _kinds.FirstOrDefault(kind => type.Name == $"{kind}Attribute") : null;
    }

    private static async Task<Document> MarkAsync(Document document, EnumMemberDeclarationSyntax action, string kind, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        TextLine line = text.Lines.GetLineFromPosition(action.SpanStart);

        string before = text.ToString(TextSpan.FromBounds(line.Start, action.SpanStart));
        string lineBreak = text.ToString(TextSpan.FromBounds(line.End, line.EndIncludingLineBreak));
        string separator = string.IsNullOrWhiteSpace(before) && lineBreak.Length > 0 ? $"{lineBreak}{before}" : " ";

        return document.WithText(text.Replace(new TextSpan(action.SpanStart, 0), $"[{kind}]{separator}"));
    }
}
