// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Hosting.Helpers;

internal static class GameTypes
{
    private const string GameName = "KappaDuck.Khaos.Game2D";
    private const string StartName = "Initialize";

    internal static bool IsGame(INamedTypeSymbol type, INamedTypeSymbol game)
    {
        for (INamedTypeSymbol? current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(current, game))
                return true;
        }

        return false;
    }

    internal static bool IsService(IPropertySymbol property)
        => property is { DeclaredAccessibility: Accessibility.Public, IsStatic: false, Type: { TypeKind: TypeKind.Class, SpecialType: SpecialType.None } };

    internal static bool TryFind(Compilation compilation, [NotNullWhen(true)] out INamedTypeSymbol? game)
    {
        game = compilation.GetTypeByMetadataName(GameName);
        return game is not null;
    }

    internal static bool TryGetStart(INamedTypeSymbol type, [NotNullWhen(true)] out IMethodSymbol? start)
    {
        start = type.GetMembers(StartName).OfType<IMethodSymbol>().FirstOrDefault(static method => method.IsOverride && method.Parameters.IsEmpty);
        return start is not null;
    }
}
