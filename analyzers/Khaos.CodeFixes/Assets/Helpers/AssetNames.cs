// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.CodeFixes.Assets.Helpers;

internal static class AssetNames
{
    private const string LibraryName = "KappaDuck.Khaos.Assets.AssetLibrary";

    internal static bool TryFindFolder(MemberAccessExpressionSyntax access, SemanticModel model, CancellationToken cancellationToken, [NotNullWhen(true)] out INamedTypeSymbol? folder)
    {
        ISymbol? owner = model.GetSymbolInfo(access.Expression, cancellationToken).Symbol;
        folder = owner as INamedTypeSymbol ?? model.GetTypeInfo(access.Expression, cancellationToken).Type as INamedTypeSymbol;

        if (string.Equals(folder?.ToDisplayString(), LibraryName, StringComparison.Ordinal))
            folder = model.LookupNamespacesAndTypes(access.SpanStart, name: AssetPaths.GameName).OfType<INamedTypeSymbol>().FirstOrDefault();

        return folder is not null;
    }

    internal static async Task<MemberAccessExpressionSyntax[]> UsesOfAsync(Document document, INamedTypeSymbol folder, Func<string, bool> isWanted, CancellationToken cancellationToken)
    {
        SyntaxNode? root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root is null)
            return [];

        MemberAccessExpressionSyntax[] uses = [.. root.DescendantNodes().OfType<MemberAccessExpressionSyntax>().Where(access => isWanted(access.Name.Identifier.ValueText))];

        if (uses.Length == 0)
            return [];

        SemanticModel? model = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);

        if (model is null)
            return [];

        return [.. uses.Where(access => TryFindFolder(access, model, cancellationToken, out INamedTypeSymbol? found) && SymbolEqualityComparer.Default.Equals(found, folder))];
    }
}
