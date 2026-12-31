// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Composition;

namespace KappaDuck.Khaos.CodeFixes.Hosting;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RunApplicationCodeFix))]
[Shared]
public sealed class RunApplicationCodeFix : CodeFixProvider
{
    private const string ApplicationNeverRun = "KHAOS105";
    private const string Title = "Run the game";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [ApplicationNeverRun];

    /// <inheritdoc/>
    public override FixAllProvider? GetFixAllProvider() => null;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root?.FindNode(context.Span).FirstAncestorOrSelf<ExpressionStatementSyntax>() is { } statement)
            context.RegisterCodeFix(CodeAction.Create(Title, cancellationToken => RunAsync(context.Document, statement, cancellationToken), Title), context.Diagnostics);
    }

    private static bool EndsTheProgram(ExpressionStatementSyntax statement)
    {
        if (statement.Parent is not GlobalStatementSyntax { Parent: CompilationUnitSyntax program } last)
            return false;

        GlobalStatementSyntax[] statements = [.. program.Members.OfType<GlobalStatementSyntax>()];

        return statements[^1] == last && !statements.Any(static other => other.DescendantNodesAndSelf(static node => node is not (LocalFunctionStatementSyntax or AnonymousFunctionExpressionSyntax)).OfType<ReturnStatementSyntax>().Any());
    }

    private static async Task<Document> RunAsync(Document document, ExpressionStatementSyntax statement, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        TextChange run = new(new TextSpan(statement.Expression.Span.End, 0), ".Run()");

        return document.WithText(EndsTheProgram(statement) ? text.WithChanges(new TextChange(new TextSpan(statement.SpanStart, 0), "return "), run) : text.WithChanges(run));
    }
}
