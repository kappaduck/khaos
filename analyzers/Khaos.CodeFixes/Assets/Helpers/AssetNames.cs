// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace KappaDuck.Khaos.CodeFixes.Assets.Helpers;

internal static class AssetNames
{
    private const string LibraryName = "KappaDuck.Khaos.Assets.AssetLibrary";

    internal static INamedTypeSymbol? FolderOf(MemberAccessExpressionSyntax access, SemanticModel model, CancellationToken cancellationToken)
    {
        ISymbol? owner = model.GetSymbolInfo(access.Expression, cancellationToken).Symbol;
        INamedTypeSymbol? type = owner as INamedTypeSymbol ?? model.GetTypeInfo(access.Expression, cancellationToken).Type as INamedTypeSymbol;

        if (!string.Equals(type?.ToDisplayString(), LibraryName, StringComparison.Ordinal))
            return type;

        return model.LookupNamespacesAndTypes(access.SpanStart, name: AssetPaths.GameName).OfType<INamedTypeSymbol>().FirstOrDefault();
    }

    internal static async Task<MemberAccessExpressionSyntax[]> UsesOfAsync(Document document, INamedTypeSymbol folder, Func<string, bool> isWanted, CancellationToken cancellationToken)
    {
        if (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false) is not { } root)
            return [];

        MemberAccessExpressionSyntax[] uses = [.. root.DescendantNodes().OfType<MemberAccessExpressionSyntax>().Where(access => isWanted(access.Name.Identifier.ValueText))];

        if (uses.Length == 0 || await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false) is not { } model)
            return [];

        return [.. uses.Where(access => SymbolEqualityComparer.Default.Equals(FolderOf(access, model, cancellationToken), folder))];
    }
}
