// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Hosting;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InitializedMemberSuppressor : DiagnosticSuppressor
{
    private const string StartName = "Initialize";

    /// <inheritdoc/>
    public override ImmutableArray<SuppressionDescriptor> SupportedSuppressions { get; } = [Suppressions.InitializedMember];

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
            if (!GameTypes.IsGame(members.Key, game) || !TryGetStart(members.Key, out IMethodSymbol? start))
                continue;

            foreach (ISymbol member in GivenBy(start, [.. members], context))
            {
                foreach (Diagnostic diagnostic in reported[member])
                    context.ReportSuppression(Suppression.Create(Suppressions.InitializedMember, diagnostic));
            }
        }
    }

    private static ISymbol? MemberOf(Diagnostic diagnostic, SuppressionAnalysisContext context)
    {
        return diagnostic.AdditionalLocations
            .Prepend(diagnostic.Location)
            .Select(location => SymbolAt(location, context))
            .FirstOrDefault(static symbol => symbol is IFieldSymbol or IPropertySymbol);

        static ISymbol? SymbolAt(Location location, SuppressionAnalysisContext context)
        {
            SyntaxTree? tree = location.SourceTree;

            if (tree is null)
                return null;

            SyntaxNode node = tree.GetRoot(context.CancellationToken).FindNode(location.SourceSpan);
            return context.GetSemanticModel(tree).GetDeclaredSymbol(node, context.CancellationToken);
        }
    }

    private static bool TryGetStart(INamedTypeSymbol type, [NotNullWhen(true)] out IMethodSymbol? start)
    {
        start = type.GetMembers(StartName)
                    .OfType<IMethodSymbol>()
                    .FirstOrDefault(static method => method.IsOverride && method.Parameters.IsEmpty);

        return start is not null;
    }

    private static IEnumerable<ISymbol> GivenBy(IMethodSymbol start, ImmutableArray<ISymbol> members, SuppressionAnalysisContext context)
    {
        Dictionary<ISymbol, int> indexes = [with(SymbolEqualityComparer.Default)];

        foreach (ISymbol member in members)
            indexes.Add(member, indexes.Count);

        FirstUse use = new StartFlow(indexes, context.GetSemanticModel, context.CancellationToken).In(start);

        return members.Where(member => use.Given.Contains(indexes[member]) && !use.ReadBefore.Contains(indexes[member]));
    }
}
