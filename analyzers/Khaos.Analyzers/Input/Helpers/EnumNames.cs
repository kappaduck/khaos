// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using System.Globalization;
using EnumName = (string Type, System.Collections.Generic.Dictionary<object, string> Members);

namespace KappaDuck.Khaos.Analyzers.Input.Helpers;

internal sealed class EnumNames
{
    private readonly Dictionary<ITypeSymbol, EnumName> _names = [with(SymbolEqualityComparer.Default)];

    internal string Spell(TypedConstant argument)
    {
        ITypeSymbol type = argument.Type!;
        object value = argument.Value!;

        if (!_names.TryGetValue(type, out EnumName names))
            _names[type] = names = (type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat), MembersOf(type));

        return names.Members.TryGetValue(value, out string? member)
            ? $"{names.Type}.{member}"
            : $"(({names.Type})({Convert.ToString(value, CultureInfo.InvariantCulture)}))";
    }

    private static Dictionary<object, string> MembersOf(ITypeSymbol type)
    {
        Dictionary<object, string> members = [];

        foreach (ISymbol member in type.GetMembers())
        {
            if (member is IFieldSymbol { ConstantValue: { } value } && !members.ContainsKey(value))
                members.Add(value, member.Name);
        }

        return members;
    }
}
