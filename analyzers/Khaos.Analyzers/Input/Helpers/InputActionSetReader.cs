// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Shared;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Input.Helpers;

internal static class InputActionSetReader
{
    private const string BindingType = "global::KappaDuck.Khaos.Input.InputBinding";
    private const string ScancodeType = "Scancode";

    internal static InputActionSet Read(INamedTypeSymbol type, CancellationToken cancellationToken)
    {
        EnumNames names = new();
        List<InputAction> actions = [];

        foreach (IFieldSymbol field in type.GetMembers().OfType<IFieldSymbol>())
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (TryRead(field, names, cancellationToken, out InputAction? action))
                actions.Add(action);
        }

        string? @namespace = type.ContainingNamespace is { IsGlobalNamespace: false } containing ? containing.ToDisplayString() : null;
        string fullName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        return new InputActionSet(type.Name, fullName, @namespace, IsFullyPublic(type) ? "public" : "internal", actions.ToEquatableArray());
    }

    private static bool IsFullyPublic(INamedTypeSymbol type)
    {
        for (INamedTypeSymbol? current = type; current is not null; current = current.ContainingType)
        {
            if (current.DeclaredAccessibility != Accessibility.Public)
                return false;
        }

        return true;
    }

    private static bool TryRead(IFieldSymbol field, EnumNames names, CancellationToken cancellationToken, [NotNullWhen(true)] out InputAction? action)
    {
        string? kind = null;
        List<string> bindings = [];

        foreach (AttributeData attribute in field.GetAttributes())
        {
            string? attributeKind = InputActionRules.KindOf(attribute);

            if (attributeKind is null)
                continue;

            if (kind is not null && kind != attributeKind)
            {
                action = null;
                return false;
            }

            kind = attributeKind;
            bindings.AddRange(BindingsOf(attributeKind, attribute, names));
        }

        if (kind is null)
        {
            action = null;
            return false;
        }

        action = new InputAction(field.Name, kind, IsDocumented(field, cancellationToken), bindings.ToEquatableArray());
        return true;
    }

    private static string[] BindingsOf(string kind, AttributeData attribute, EnumNames names)
    {
        ImmutableArray<TypedConstant> arguments = attribute.ConstructorArguments;

        if (arguments.Any(static argument => argument is not { Kind: TypedConstantKind.Enum, Type: not null }))
            return [];

        string[] values = [.. arguments.Select(names.Spell)];

        if (values.Length < 2 || kind == "Button")
            return values;

        string factory = arguments[0].Type!.Name == ScancodeType ? "Keys" : "Buttons";

        return [$"{BindingType}.{factory}({string.Join(", ", values)})"];
    }

    private static bool IsDocumented(IFieldSymbol field, CancellationToken cancellationToken)
    {
        SyntaxTriviaList documentation = field.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken).GetLeadingTrivia();
        return documentation.Any(static d => d.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) || d.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia));
    }
}
