// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.CodeFixes.Helpers;
using KappaDuck.Khaos.CodeFixes.Hosting.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Composition;

namespace KappaDuck.Khaos.CodeFixes.Hosting;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RedundantServiceCodeFix))]
public sealed class RedundantServiceCodeFix : CodeFixProvider
{
    private const string RedundantService = "KHAOS101";
    private const string ServiceProperty = "Service";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [RedundantService];

    /// <inheritdoc/>
    public override FixAllProvider? GetFixAllProvider() => null;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        if (!context.Diagnostics[0].Properties.TryGetValue(ServiceProperty, out string? property) || property is null)
            return;

        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        SemanticModel? model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

        if (root?.FindNode(context.Span).FirstAncestorOrSelf<ParameterSyntax>() is not { Parent: ParameterListSyntax list } parameter || model is null)
            return;

        TypeDeclarationSyntax? type = parameter.FirstAncestorOrSelf<TypeDeclarationSyntax>();

        if (type is null || model.GetDeclaredSymbol(type, context.CancellationToken) is not { DeclaringSyntaxReferences.Length: 1 } symbol)
            return;

        if (!symbol.GetMembers(property).IsEmpty || !ParameterUses.TryFind(parameter, type, model, context.CancellationToken, out ParameterUses? uses))
            return;

        string title = $"Use '{property}' of the game in place of '{parameter.Identifier.ValueText}'";
        context.RegisterCodeFix(CodeAction.Create(title, cancellationToken => RemoveAsync(context.Document, list, parameter, uses, property, cancellationToken), nameof(RedundantServiceCodeFix)), context.Diagnostics);
    }

    private static async Task<Document> RemoveAsync(Document document, ParameterListSyntax list, ParameterSyntax parameter, ParameterUses uses, string property, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        TextChange removed = new(Removals.Of(list.Parameters, list.Parameters.IndexOf(parameter)), string.Empty);

        return document.WithText(text.WithChanges(uses.ReplaceWith(property, text).Append(removed).OrderBy(static change => change.Span.Start)));
    }
}
