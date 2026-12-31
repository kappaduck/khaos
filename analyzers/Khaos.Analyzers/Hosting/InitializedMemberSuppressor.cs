// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Hosting;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InitializedMemberSuppressor : DiagnosticSuppressor
{
    /// <inheritdoc/>
    public override ImmutableArray<SuppressionDescriptor> SupportedSuppressions { get; } = [Suppressions.InitializedMember];

    /// <inheritdoc/>
    public override void ReportSuppressions(SuppressionAnalysisContext context)
    {
        if (!GameTypes.TryFind(context.Compilation, out INamedTypeSymbol? game))
            return;

        ILookup<ISymbol, Diagnostic> reported = context.ReportedDiagnostics
            .Select(diagnostic => (Diagnostic: diagnostic, Member: MemberOf(diagnostic, context)))
            .Where(static report => report.Member is not null)
            .ToLookup(static report => report.Member!, static report => report.Diagnostic, SymbolEqualityComparer.Default);

        foreach (IGrouping<INamedTypeSymbol, ISymbol> members in reported.Select(static reports => reports.Key).GroupBy<ISymbol, INamedTypeSymbol>(static member => member.ContainingType, SymbolEqualityComparer.Default))
        {
            if (!GameTypes.IsGame(members.Key, game) || !GameTypes.TryGetStart(members.Key, out IMethodSymbol? start))
                continue;

            foreach (ISymbol member in StartFlow.MembersGivenBy(start, [.. members], method => BodyOf(method, context), context.CancellationToken))
            {
                foreach (Diagnostic diagnostic in reported[member])
                    context.ReportSuppression(Suppression.Create(Suppressions.InitializedMember, diagnostic));
            }
        }
    }

    private static IMethodBodyOperation? BodyOf(IMethodSymbol method, SuppressionAnalysisContext context)
    {
        SyntaxNode? syntax = method.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(context.CancellationToken);
        return syntax is null ? null : context.GetSemanticModel(syntax.SyntaxTree).GetOperation(syntax, context.CancellationToken) as IMethodBodyOperation;
    }

    private static ISymbol? MemberOf(Diagnostic diagnostic, SuppressionAnalysisContext context)
    {
        return diagnostic.AdditionalLocations
            .Prepend(diagnostic.Location)
            .Select(location => SymbolAt(location, context))
            .FirstOrDefault(static symbol => symbol is IFieldSymbol or IPropertySymbol);
    }

    private static ISymbol? SymbolAt(Location location, SuppressionAnalysisContext context)
    {
        SyntaxTree? tree = location.SourceTree;

        if (tree is null)
            return null;

        SyntaxNode node = tree.GetRoot(context.CancellationToken).FindNode(location.SourceSpan);
        return context.GetSemanticModel(tree).GetDeclaredSymbol(node, context.CancellationToken);
    }
}
