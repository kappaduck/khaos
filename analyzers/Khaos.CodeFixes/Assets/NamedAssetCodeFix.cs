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
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.CodeFixes.Assets;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(NamedAssetCodeFix))]
public sealed class NamedAssetCodeFix : CodeFixProvider
{
    private const string AssetPathWithName = "KHAOS405";
    private const string AssetPathWithoutFile = "KHAOS406";
    private const string NameProperty = "Name";
    private const string Title = "Use the name of the file in place of its path";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [AssetPathWithName, AssetPathWithoutFile];

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        if (!context.Diagnostics[0].Properties.TryGetValue(NameProperty, out string? name) || name is null)
            return;

        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root is null || !TryFindCall(root, context.Span, out InvocationExpressionSyntax? call))
            return;

        SyntaxNode replaced = root.ReplaceNode(call, SyntaxFactory.ParseExpression(name).WithTriviaFrom(call));
        context.RegisterCodeFix(CodeAction.Create(Title, _ => Task.FromResult(context.Document.WithSyntaxRoot(replaced)), Title), context.Diagnostics);
    }

    private static bool TryFindCall(SyntaxNode root, TextSpan span, [NotNullWhen(true)] out InvocationExpressionSyntax? call)
    {
        call = root.FindNode(span, getInnermostNodeForTie: true).FirstAncestorOrSelf<InvocationExpressionSyntax>();
        return call is not null;
    }
}
