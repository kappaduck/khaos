// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.CodeFixes.Mathematics.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Composition;

namespace KappaDuck.Khaos.CodeFixes.Mathematics;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(WholeValueCodeFix))]
public sealed class WholeValueCodeFix : CodeFixProvider
{
    private const string LoneCoordinate = "KHAOS503";
    private const string VectorName = "System.Numerics.Vector2";

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = [LoneCoordinate];

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        SemanticModel? model = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);

        if (root?.FindNode(context.Span).FirstAncestorOrSelf<AssignmentExpressionSyntax>() is not { Left: MemberAccessExpressionSyntax access, Parent: ExpressionStatementSyntax } assignment || model is null)
            return;

        if (!Assignables.CanAssign(access.Expression, model, context.CancellationToken))
            return;

        string written = MovedBy(assignment, access, model, context.CancellationToken) ?? CopiedWith(assignment, access);
        string title = $"Give '{access.Expression}' a whole new value";

        context.RegisterCodeFix(CodeAction.Create(title, cancellationToken => WriteAsync(context.Document, assignment.Span, written, cancellationToken), nameof(WholeValueCodeFix)), context.Diagnostics);
    }

    private static string CopiedWith(AssignmentExpressionSyntax assignment, MemberAccessExpressionSyntax access)
    {
        string value = assignment.IsKind(SyntaxKind.SimpleAssignmentExpression)
            ? assignment.Right.ToString()
            : $"{access} {assignment.OperatorToken.ValueText.TrimEnd('=')} {InParentheses(assignment.Right)}";

        return $"{access.Expression} = {access.Expression} with {{ {access.Name} = {value} }}";
    }

    private static string InParentheses(ExpressionSyntax value)
        => value is LiteralExpressionSyntax or IdentifierNameSyntax or InvocationExpressionSyntax or MemberAccessExpressionSyntax or ParenthesizedExpressionSyntax ? value.ToString() : $"({value})";

    private static string? MovedBy(AssignmentExpressionSyntax assignment, MemberAccessExpressionSyntax access, SemanticModel model, CancellationToken cancellationToken)
    {
        if (!assignment.IsKind(SyntaxKind.AddAssignmentExpression) && !assignment.IsKind(SyntaxKind.SubtractAssignmentExpression))
            return null;

        if (model.GetTypeInfo(access.Expression, cancellationToken).Type?.ToDisplayString() is not (VectorName or "KappaDuck.Khaos.Mathematics.Point"))
            return null;

        INamedTypeSymbol? vector = model.Compilation.GetTypeByMetadataName(VectorName);

        if (vector is null)
            return null;

        string vectorName = vector.ToMinimalDisplayString(model, assignment.SpanStart);
        string parts = access.Name.Identifier.ValueText == "X" ? $"{assignment.Right}, 0f" : $"0f, {assignment.Right}";

        return $"{access.Expression} {assignment.OperatorToken.ValueText} new {vectorName}({parts})";
    }

    private static async Task<Document> WriteAsync(Document document, TextSpan span, string written, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        return document.WithText(text.Replace(span, written));
    }
}
