// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal static class AssetScope
{
    internal static bool Contains(SemanticModel model, int position, string name, CancellationToken cancellationToken)
    {
        if (SymbolOf(model, position, name).Symbol is null)
            return false;

        SymbolInfo first = SymbolOf(model, position, name.Split('.')[0]);
        bool needsGame = (first.Symbol ?? first.CandidateSymbols.FirstOrDefault()) is IPropertySymbol { IsStatic: false };

        return !needsGame || HasGame(model, position, cancellationToken);
    }

    internal static bool HasGame(SemanticModel model, int position, CancellationToken cancellationToken)
    {
        for (ISymbol? symbol = model.GetEnclosingSymbol(position, cancellationToken); symbol is not null and not INamedTypeSymbol; symbol = symbol.ContainingSymbol)
        {
            if (symbol.IsStatic || symbol is IFieldSymbol or IPropertySymbol)
                return false;
        }

        return true;
    }

    private static SymbolInfo SymbolOf(SemanticModel model, int position, string name)
        => model.GetSpeculativeSymbolInfo(position, SyntaxFactory.ParseExpression(name), SpeculativeBindingOption.BindAsExpression);
}
