// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Mathematics.Helpers;

internal static class Values
{
    private const string ColorName = "KappaDuck.Khaos.Graphics.Color";
    private const string MathematicsName = "KappaDuck.Khaos.Mathematics";

    internal static bool NeverChanges(INamedTypeSymbol? type)
    {
        while (type?.ContainingType is { } container)
            type = container;

        return type is { IsReadOnly: true } or { IsStatic: true } && (IsNamed(type, ColorName) || IsNamed(type.ContainingNamespace, MathematicsName));
    }

    private static bool IsNamed(ISymbol symbol, string name)
        => name.EndsWith(symbol.Name, StringComparison.Ordinal) && string.Equals(symbol.ToDisplayString(), name, StringComparison.Ordinal);
}
