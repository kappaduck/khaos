// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.CodeFixes.Mathematics.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Composition;

namespace KappaDuck.Khaos.CodeFixes.Mathematics;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(KeptResultCodeFix))]
public sealed class KeptResultCodeFix : CodeFixProvider
{
    private const string DroppedResult = "KHAOS502";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [DroppedResult];

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        SemanticModel? model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

        if (root?.FindNode(context.Span).FirstAncestorOrSelf<InvocationExpressionSyntax>() is not { Expression: MemberAccessExpressionSyntax { Expression: { } value } } call || model is null)
            return;

        ITypeSymbol? held = model.GetTypeInfo(value, context.CancellationToken).Type;
        ITypeSymbol? given = model.GetTypeInfo(call, context.CancellationToken).Type;

        if (!SymbolEqualityComparer.Default.Equals(held, given) || !Assignables.CanAssign(value, model, context.CancellationToken))
            return;

        string title = $"Keep the result in '{value}'";
        context.RegisterCodeFix(CodeAction.Create(title, cancellationToken => KeepAsync(context.Document, call.SpanStart, value.ToString(), cancellationToken), nameof(KeptResultCodeFix)), context.Diagnostics);
    }

    private static async Task<Document> KeepAsync(Document document, int start, string value, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        return document.WithText(text.Replace(new TextSpan(start, 0), $"{value} = "));
    }
}
