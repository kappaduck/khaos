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

namespace KappaDuck.Khaos.CodeFixes.Events;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(DuplicateEventCodeFix))]
public sealed class DuplicateEventCodeFix : CodeFixProvider
{
    private const string EventDuplicate = "KHAOS204";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [EventDuplicate];

    /// <inheritdoc/>
    public override FixAllProvider? GetFixAllProvider() => null;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        SemanticModel? model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

        if (root?.FindNode(context.Span).FirstAncestorOrSelf<AttributeArgumentSyntax>() is not { Parent: AttributeArgumentListSyntax list } argument || model is null)
            return;

        int index = list.Arguments.IndexOf(argument);
        ITypeSymbol? listed = TypeOf(argument, model, context.CancellationToken);

        if (listed is null || !list.Arguments.Take(index).Any(other => SymbolEqualityComparer.Default.Equals(TypeOf(other, model, context.CancellationToken), listed)))
            return;

        string title = $"Remove the second '{listed.Name}'";
        context.RegisterCodeFix(CodeAction.Create(title, cancellationToken => RemoveAsync(context.Document, list, index, cancellationToken), title), context.Diagnostics);
    }

    private static async Task<Document> RemoveAsync(Document document, AttributeArgumentListSyntax list, int index, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        return document.WithText(text.Replace(Removals.Of(list.Arguments, index), string.Empty));
    }

    private static ITypeSymbol? TypeOf(AttributeArgumentSyntax argument, SemanticModel model, CancellationToken cancellationToken)
        => argument.Expression is TypeOfExpressionSyntax listed ? model.GetTypeInfo(listed.Type, cancellationToken).Type : null;
}
