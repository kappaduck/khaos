// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Composition;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.CodeFixes.Assets;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(AssetLoadedByPathCodeFix))]
public sealed class AssetLoadedByPathCodeFix : CodeFixProvider
{
    private const string AssetLoadedByPath = "KHAOS018";
    private const string NameProperty = "Name";
    private const string QualifierProperty = "Qualifier";
    private const string Title = "Use the name of the file in place of its path";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [AssetLoadedByPath];

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        if (!TryGetName(context.Diagnostics[0], out string? name, out string? qualifier))
            return;

        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        SemanticModel? model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

        if (root?.FindNode(context.Span).FirstAncestorOrSelf<ArgumentSyntax>() is not { Expression: { } path } || model is null)
            return;

        ExpressionSyntax written = SyntaxFactory.ParseExpression(name);

        if (!IsInScope(model, path.SpanStart, written))
            written = SyntaxFactory.ParseExpression(qualifier + name);

        SyntaxNode replaced = root.ReplaceNode(path, written.WithTriviaFrom(path));
        context.RegisterCodeFix(CodeAction.Create(Title, _ => Task.FromResult(context.Document.WithSyntaxRoot(replaced)), Title), context.Diagnostics);

        static bool IsInScope(SemanticModel model, int position, ExpressionSyntax written)
            => model.GetSpeculativeSymbolInfo(position, written, SpeculativeBindingOption.BindAsExpression).Symbol is not null;
    }

    private static bool TryGetName(Diagnostic diagnostic, [NotNullWhen(true)] out string? name, out string? qualifier)
    {
        qualifier = null;

        return diagnostic.Properties.TryGetValue(NameProperty, out name) && name is not null
            && diagnostic.Properties.TryGetValue(QualifierProperty, out qualifier);
    }
}
