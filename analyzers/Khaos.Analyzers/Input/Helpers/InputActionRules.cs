// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Input.Helpers;

internal static class InputActionRules
{
    internal const string AttributeName = "KappaDuck.Khaos.Input.InputActionsAttribute";

    private const string InputActionsName = "KappaDuck.Khaos.Input.InputActions";
    private const int MaxActions = 64;

    internal static ImmutableArray<Diagnostic> Check(INamedTypeSymbol type, Compilation compilation)
    {
        INamedTypeSymbol? inputActions = compilation.GetTypeByMetadataName(InputActionsName);
        ImmutableArray<Diagnostic>.Builder problems = ImmutableArray.CreateBuilder<Diagnostic>();
        Dictionary<string, string> names = [with(StringComparer.OrdinalIgnoreCase)];
        int count = 0;

        foreach (IFieldSymbol action in type.GetMembers().OfType<IFieldSymbol>())
        {
            count++;

            if (WrongKind(action) is { } reason)
                problems.Add(Diagnostic.Create(Descriptors.ActionKind, action.Locations[0], action.Name, type.Name, reason));

            if (IsNamedLikeMember(action.Name, inputActions))
                problems.Add(Diagnostic.Create(Descriptors.ActionNamedLikeMember, action.Locations[0], action.Name, type.Name));

            if (names.TryGetValue(action.Name, out string? first))
            {
                problems.Add(Diagnostic.Create(Descriptors.ActionNamedTwice, action.Locations[0], action.Name, type.Name, first));
                continue;
            }

            names.Add(action.Name, action.Name);
        }

        if (count > MaxActions)
            problems.Add(Diagnostic.Create(Descriptors.TooManyActions, type.Locations[0], type.Name, count));

        return problems.ToImmutable();
    }

    internal static string? KindOf(AttributeData attribute) => attribute.AttributeClass switch
    {
        { Name: "ButtonAttribute" } type when IsFromKhaos(type) => "Button",
        { Name: "AxisAttribute" } type when IsFromKhaos(type) => "Axis",
        { Name: "StickAttribute" } type when IsFromKhaos(type) => "Stick",
        _ => null
    };

    private static bool IsFromKhaos(INamedTypeSymbol type) => type.ContainingNamespace is
    {
        Name: "Input",
        ContainingNamespace: { Name: "Khaos", ContainingNamespace: { Name: "KappaDuck", ContainingNamespace.IsGlobalNamespace: true } }
    };

    private static bool IsNamedLikeMember(string name, INamedTypeSymbol? inputActions)
    {
        for (INamedTypeSymbol? type = inputActions; type is not null; type = type.BaseType)
        {
            if (type.GetMembers(name).Any(static member => member.DeclaredAccessibility == Accessibility.Public))
                return true;
        }

        return false;
    }

    private static string? WrongKind(IFieldSymbol action)
    {
        string[] kinds = [.. action.GetAttributes().Select(KindOf).OfType<string>().Distinct()];

        return kinds.Length switch
        {
            0 => "has no kind; mark it [Button], [Axis] or [Stick]",
            1 => null,
            _ => $"is marked both [{kinds[0]}] and [{kinds[1]}]; give it one kind"
        };
    }
}
