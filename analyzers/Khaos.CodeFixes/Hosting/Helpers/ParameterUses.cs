// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.CodeFixes.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.CodeFixes.Hosting.Helpers;

internal sealed class ParameterUses
{
    private readonly List<SyntaxNode> _removed = [];
    private readonly List<IdentifierNameSyntax> _replaced = [];

    internal static bool TryFind(ParameterSyntax parameter, TypeDeclarationSyntax type, SemanticModel model, CancellationToken cancellationToken, [NotNullWhen(true)] out ParameterUses? uses)
    {
        uses = null;

        ParameterUses found = new();
        ISymbol symbol = model.GetDeclaredSymbol(parameter, cancellationToken)!;

        foreach (IdentifierNameSyntax use in ReferencesTo(symbol, type, model, cancellationToken))
        {
            if (use.FirstAncestorOrSelf<ArgumentListSyntax>(static list => list.Parent is ConstructorInitializerSyntax or PrimaryConstructorBaseTypeSyntax) is not null)
                return false;

            if (StoreOf(use) is var (field, stored))
            {
                if (!found.TryReplaceField(field, stored, type, model, cancellationToken))
                    return false;

                continue;
            }

            if (use.FirstAncestorOrSelf<EqualsValueClauseSyntax>() is { Parent: PropertyDeclarationSyntax or VariableDeclaratorSyntax { Parent.Parent: FieldDeclarationSyntax } })
                return false;

            found._replaced.Add(use);
        }

        uses = found;
        return true;
    }

    internal IEnumerable<TextChange> ReplaceWith(string property, SourceText text)
    {
        return _replaced
            .Where(use => !_removed.Exists(removed => removed.Span.Contains(use.Span)))
            .Select(use => new TextChange(use.Span, property))
            .Concat(_removed.Select(node => new TextChange(SpanOf(node, text), string.Empty)));
    }

    private static bool IsBlank(TextLine line) => string.IsNullOrWhiteSpace(line.ToString());

    private static IEnumerable<IdentifierNameSyntax> ReferencesTo(ISymbol symbol, TypeDeclarationSyntax type, SemanticModel model, CancellationToken cancellationToken)
    {
        return type.DescendantNodes()
            .OfType<IdentifierNameSyntax>()
            .Where(name => name.Identifier.ValueText == symbol.Name && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name, cancellationToken).Symbol, symbol));
    }

    private static TextSpan SpanOf(SyntaxNode node, SourceText text)
    {
        TextSpan lines = Removals.OfLines(node, text);
        TextLine next = text.Lines.GetLineFromPosition(lines.End);
        int before = text.Lines.IndexOf(lines.Start) - 1;

        bool opensTheBlock = before >= 0 && (IsBlank(text.Lines[before]) || text.Lines[before].ToString().Trim() == "{");

        return node is FieldDeclarationSyntax && opensTheBlock && IsBlank(next) ? TextSpan.FromBounds(lines.Start, next.EndIncludingLineBreak) : lines;
    }

    private static (SyntaxNode Field, SyntaxNode Stored)? StoreOf(IdentifierNameSyntax use) => use.Parent switch
    {
        EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent.Parent: FieldDeclarationSyntax } field } => (field, field),
        AssignmentExpressionSyntax { Parent: ExpressionStatementSyntax statement } assignment when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) && assignment.Right == use => (assignment.Left, statement),
        _ => null
    };

    private bool TryReplaceField(SyntaxNode field, SyntaxNode stored, TypeDeclarationSyntax type, SemanticModel model, CancellationToken cancellationToken)
    {
        ISymbol? symbol = field is VariableDeclaratorSyntax ? model.GetDeclaredSymbol(field, cancellationToken) : model.GetSymbolInfo(field, cancellationToken).Symbol;

        if (symbol is not IFieldSymbol { DeclaredAccessibility: Accessibility.Private, DeclaringSyntaxReferences: [{ } reference] })
            return false;

        if (reference.GetSyntax(cancellationToken).Parent is not VariableDeclarationSyntax { Variables.Count: 1, Parent: FieldDeclarationSyntax declaration })
            return false;

        IdentifierNameSyntax[] names = [.. ReferencesTo(symbol, type, model, cancellationToken).Where(name => !stored.Span.Contains(name.Span))];

        if (Array.Exists(names, static name => IsChanged(name)))
            return false;

        _removed.Add(declaration);

        if (stored is ExpressionStatementSyntax)
            _removed.Add(stored);

        _replaced.AddRange(names);

        return true;
    }

    private static bool IsChanged(IdentifierNameSyntax name)
    {
        ExpressionSyntax whole = name.Parent is MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax } access ? access : name;

        return (whole.Parent is AssignmentExpressionSyntax assignment && assignment.Left == whole)
            || whole.Parent is ArgumentSyntax { RefKindKeyword.RawKind: not 0 };
    }
}
