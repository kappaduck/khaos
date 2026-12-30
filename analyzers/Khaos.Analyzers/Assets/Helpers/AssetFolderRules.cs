// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Shared;
using KappaDuck.Khaos.Analyzers.Shared.Results;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal static class AssetFolderRules
{
    internal const string AttributeName = "KappaDuck.Khaos.Assets.AssetFolderAttribute";
    internal const string KeepName = "KappaDuck.Khaos.Assets.KeepAssetAttribute";
    internal const string PlaceholderName = "KappaDuck.Khaos.Assets.PlaceholderImageAttribute";

    internal static IEnumerable<AttributeData> AttributesOf(INamedTypeSymbol type, string name)
        => type.GetAttributes().Where(attribute => attribute.AttributeClass is { } @class && name.EndsWith(@class.Name, StringComparison.Ordinal) && string.Equals(@class.ToDisplayString(), name, StringComparison.Ordinal));

    internal static Checked<AssetClass> Check(INamedTypeSymbol type)
    {
        string? path = AttributesOf(type, AttributeName).Select(static attribute => TextOf(attribute, 0)).FirstOrDefault();
        string? folder = AssetPaths.Normalize(path);
        string? @namespace = type.ContainingNamespace is { IsGlobalNamespace: false } containing ? containing.ToDisplayString() : null;

        string? problem = ProblemOf(type);

        if (problem is null && folder is null)
            problem = $"names '{path}'; name 'assets' or a folder in it, such as 'assets/sprites'";

        if (problem is not null)
            return Checked<AssetClass>.From(new AssetClass(type.Name, @namespace, string.Empty, EquatableArray<AssetPlaceholder>.Empty), [Diagnostic.Create(Descriptors.AssetFolderShape, type.Locations[0], type.Name, problem)]);

        IEnumerable<AssetPlaceholder> placeholders = AttributesOf(type, PlaceholderName)
            .Select(static attribute => (Path: AssetPaths.Normalize(TextOf(attribute, 0)), Width: NumberOf(attribute, 1), Height: NumberOf(attribute, 2)))
            .Where(placeholder => placeholder is { Path: not null, Width: > 0, Height: > 0 } && AssetPaths.IsIn(placeholder.Path, folder!))
            .GroupBy(static placeholder => placeholder.Path!, StringComparer.Ordinal)
            .Select(static same => new AssetPlaceholder(same.Key, same.First().Width, same.First().Height));

        return Checked<AssetClass>.From(new AssetClass(type.Name, @namespace, folder!, placeholders.ToEquatableArray()), []);
    }

    internal static int NumberOf(AttributeData attribute, int index)
        => attribute.ConstructorArguments.Length > index && attribute.ConstructorArguments[index].Value is int number ? number : 0;

    internal static AssetClass? Read(INamedTypeSymbol type) => Check(type) is Valid<AssetClass> valid ? valid.Value : null;

    internal static string? TextOf(AttributeData attribute, int index)
        => attribute.ConstructorArguments.Length > index ? attribute.ConstructorArguments[index].Value as string : null;

    private static string? ProblemOf(INamedTypeSymbol type)
    {
        if (type.ContainingType is not null)
            return "is inside another type; move it out";

        if (type.Arity > 0)
            return "is generic; remove its type parameters";

        if (type.IsFileLocal)
            return "is a file class, which Khaos cannot complete from another file; make it internal or public";

        return type.IsStatic && IsPartial(type) ? null : "is not a static partial class; declare it as one";
    }

    private static bool IsPartial(INamedTypeSymbol type)
        => type.DeclaringSyntaxReferences.Any(static reference => reference.GetSyntax() is ClassDeclarationSyntax declaration && declaration.Modifiers.Any(SyntaxKind.PartialKeyword));
}
