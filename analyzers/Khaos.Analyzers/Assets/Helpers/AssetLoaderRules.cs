// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal static class AssetLoaderRules
{
    internal const string AttributeName = "KappaDuck.Khaos.Assets.AssetLoaderAttribute";

    private const string InterfaceName = "KappaDuck.Khaos.Assets.IAssetLoader<T>";

    internal static string? ExtensionOf(AttributeData attribute)
    {
        string? extension = AssetFolderRules.TextOf(attribute, 0);
        return IsExtension(extension) ? extension!.ToLowerInvariant() : null;
    }

    internal static bool IsExtension(string? text)
        => text is ['.', _, ..] && text[1..].Split('.').All(static part => part.Length > 0 && part.All(static character => !char.IsWhiteSpace(character) && character is not ('/' or '\\' or '*')));

    internal static string? ProblemOf(INamedTypeSymbol type)
    {
        if (type.IsStatic || type.IsAbstract)
            return "cannot be created; declare it without static nor abstract";

        if (type.IsGenericType)
            return "is generic; remove its type parameters";

        if (!IsAtLeast(type, Accessibility.Internal))
            return "cannot be reached by the code that Khaos writes; make it internal or public";

        ITypeSymbol[] results = [.. ResultsOf(type)];

        if (results.Length != 1)
            return "does not implement one IAssetLoader<T>; implement it for the type that a file gives";

        if (!IsAtLeast(results[0], Accessibility.Internal))
            return $"gives '{results[0].Name}', which the code that Khaos writes cannot reach; make it internal or public";

        return type.InstanceConstructors.Any(static constructor => constructor.Parameters.IsEmpty && constructor.DeclaredAccessibility == Accessibility.Public)
            ? null
            : "has no public constructor without a parameter; add one";
    }

    internal static IEnumerable<AssetKind> Read(INamedTypeSymbol type)
    {
        if (type.TypeKind != TypeKind.Class || ProblemOf(type) is not null)
            return [];

        ITypeSymbol result = ResultsOf(type).Single();
        string typeName = result.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        string loaderName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        return AssetFolderRules.AttributesOf(type, AttributeName)
            .Select(static attribute => ExtensionOf(attribute))
            .Where(static extension => extension is not null)
            .Select(extension => AssetKind.Custom(extension!, typeName, loaderName, IsAtLeast(result, Accessibility.Public)));
    }

    private static bool IsAtLeast(ITypeSymbol type, Accessibility accessibility)
    {
        if (type is IArrayTypeSymbol array)
            return IsAtLeast(array.ElementType, accessibility);

        if (type is INamedTypeSymbol named && (named.IsFileLocal || !named.TypeArguments.All(argument => IsAtLeast(argument, accessibility))))
            return false;

        for (ITypeSymbol? current = type; current is not null; current = current.ContainingType)
        {
            bool reached = current.DeclaredAccessibility is Accessibility.Public or Accessibility.NotApplicable
                || (accessibility == Accessibility.Internal && current.DeclaredAccessibility is Accessibility.Internal or Accessibility.ProtectedOrInternal);

            if (!reached)
                return false;
        }

        return true;
    }

    private static IEnumerable<ITypeSymbol> ResultsOf(INamedTypeSymbol type)
    {
        return type.AllInterfaces
            .Where(static @interface => string.Equals(@interface.OriginalDefinition.ToDisplayString(), InterfaceName, StringComparison.Ordinal))
            .Select(static @interface => @interface.TypeArguments[0]);
    }
}
