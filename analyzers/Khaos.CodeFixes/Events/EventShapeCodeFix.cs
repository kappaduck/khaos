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
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(EventShapeCodeFix))]
public sealed class EventShapeCodeFix : CodeFixProvider
{
    private const string EventShape = "KHAOS203";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [EventShape];

    /// <inheritdoc/>
    public override FixAllProvider? GetFixAllProvider() => null;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        SemanticModel? model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

        TypeOfExpressionSyntax? listed = root?.FindNode(context.Span).DescendantNodesAndSelf().OfType<TypeOfExpressionSyntax>().FirstOrDefault();

        if (listed is null || model is null)
            return;

        if (model.GetTypeInfo(listed.Type, context.CancellationToken).Type is not INamedTypeSymbol { IsRecord: true, DeclaringSyntaxReferences: [{ } reference] } type || type is { IsValueType: true, IsReadOnly: true })
            return;

        Document? document = context.Document.Project.Solution.GetDocument(reference.SyntaxTree);

        if (document is null || type.BaseType is { SpecialType: not (SpecialType.System_Object or SpecialType.System_ValueType) })
            return;

        if (await reference.GetSyntaxAsync(context.CancellationToken).ConfigureAwait(false) is not RecordDeclarationSyntax { TypeParameterList: null } declaration)
            return;

        string title = $"Declare '{type.Name}' as a readonly record struct";
        context.RegisterCodeFix(CodeAction.Create(title, cancellationToken => DeclareAsync(document, declaration, cancellationToken), title), context.Diagnostics);
    }

    private static async Task<Document> DeclareAsync(Document document, RecordDeclarationSyntax declaration, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        string kind = declaration.Modifiers.Any(SyntaxKind.PartialKeyword) ? "readonly partial record struct" : "readonly record struct";

        IEnumerable<string> kept = declaration.Modifiers
            .Where(static modifier => modifier.Kind() is not (SyntaxKind.AbstractKeyword or SyntaxKind.PartialKeyword or SyntaxKind.ReadOnlyKeyword or SyntaxKind.SealedKeyword))
            .Select(static modifier => modifier.Text);

        int start = declaration.Modifiers.Count > 0 ? declaration.Modifiers[0].SpanStart : declaration.Keyword.SpanStart;
        string written = string.Join(" ", kept.Append(kind));

        return document.WithText(text.Replace(TextSpan.FromBounds(start, declaration.Identifier.SpanStart), $"{written} "));
    }
}
