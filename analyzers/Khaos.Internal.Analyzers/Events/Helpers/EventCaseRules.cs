// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Shared.Results;
using KappaDuck.Khaos.Analyzers.Shared.Unions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace KappaDuck.Khaos.Internal.Analyzers.Events.Helpers;

internal static class EventCaseRules
{
    private const string ContextName = "KappaDuck.Khaos.Events.Internals.EventContext";
    private const string NativeEventName = "KappaDuck.Khaos.Interop.SDL.Primitives.SDL_Event";

    internal const string AttributeName = "KappaDuck.Khaos.Events.Internals.KhaosEventAttribute";

    [SuppressMessage("Maintainability", "CA1508:Avoid dead conditional code", Justification = "The rule does not know unions: the result holds a NativeConstructor or a Diagnostic.")]
    internal static Checked<EventCase> Check(INamedTypeSymbol type, AttributeData attribute, Compilation compilation, CancellationToken cancellationToken)
    {
        Location location = GetLocation(type, attribute, cancellationToken);

        if (!IsPublicReadOnlyRecordStruct(type))
            return new Invalid([Diagnostic.Create(Descriptors.EventCaseShape, location, type.Name)]);

        if (!TryReadRange(attribute, out NativeType first, out NativeType last))
            return new Invalid([]);

        if (last.Value < first.Value)
            return new Invalid([Diagnostic.Create(Descriptors.EventCaseRange, location, type.Name)]);

        List<Diagnostic> problems = [];

        if (UnionCaseRules.FindReferenceField(type) is IFieldSymbol field)
            problems.Add(Diagnostic.Create(Descriptors.EventCaseField, location, type.Name, field.AssociatedSymbol?.Name ?? field.Name, field.Type.ToDisplayString()));

        return CheckConstructor(type, location, compilation, cancellationToken) switch
        {
            Diagnostic diagnostic => new Invalid([.. problems, diagnostic]),
            NativeConstructor when problems.Count > 0 => new Invalid([.. problems]),
            NativeConstructor native => new Valid<EventCase>(CreateCase(native), [])
        };

        EventCase CreateCase(NativeConstructor native)
        {
            UnionCase union = new(type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat), type.Name, !type.IsUnmanagedType);
            return new EventCase(union, first.Value, last.Value, first.Label, last.Label, native.Field, native.TakesContext);
        }
    }

    internal static Diagnostic Duplicate(EventCase dropped, EventCase kept, Location location)
        => Diagnostic.Create(Descriptors.EventCaseDuplicate, location, dropped.Union.MemberName, kept.Union.MemberName);

    internal static Location GetLocation(INamedTypeSymbol type, AttributeData attribute, CancellationToken cancellationToken)
        => attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken).FirstAncestorOrSelf<TypeDeclarationSyntax>()?.Identifier.GetLocation() ?? type.Locations[0];

    internal static EventCase? Read(ISymbol symbol, AttributeData attribute, Compilation compilation, CancellationToken cancellationToken)
        => Check((INamedTypeSymbol)symbol, attribute, compilation, cancellationToken) is Valid<EventCase> valid ? valid.Value : null;

    private static Result<NativeConstructor> CheckConstructor(INamedTypeSymbol type, Location location, Compilation compilation, CancellationToken cancellationToken)
    {
        List<IMethodSymbol> declared = [];

        foreach (IMethodSymbol constructor in type.InstanceConstructors)
        {
            if (!constructor.IsImplicitlyDeclared && !IsPositional(constructor, cancellationToken))
                declared.Add(constructor);
        }

        if (declared.Count == 0)
        {
            if (!HasInstanceFields(type))
                return new NativeConstructor(null, false);

            return RejectConstructor(type, location, "has a payload but no internal constructor that takes its native event");
        }

        if (declared.Count > 1)
            return RejectConstructor(type, location, "declares more than one constructor besides its positional one");

        IMethodSymbol native = declared[0];

        if (native.DeclaredAccessibility != Accessibility.Internal || !HasNativeParameters(native, compilation, out bool takesContext))
            return RejectConstructor(type, location, "must declare its native constructor internal, taking 'in' the type of one SDL_Event field, then optionally 'in EventContext'");

        ITypeSymbol payload = native.Parameters[0].Type;
        IFieldSymbol[] fields = FieldsOfType(compilation, payload);

        if (fields.Length != 1)
            return RejectConstructor(type, location, $"takes {payload.ToDisplayString()}, which is not the type of exactly one SDL_Event field");

        return new NativeConstructor(fields[0].Name, takesContext);

        static bool IsPositional(IMethodSymbol constructor, CancellationToken cancellationToken)
            => constructor.DeclaringSyntaxReferences.Any(reference => reference.GetSyntax(cancellationToken) is TypeDeclarationSyntax);

        static bool HasInstanceFields(INamedTypeSymbol type)
            => type.GetMembers().OfType<IFieldSymbol>().Any(static field => !field.IsStatic);
    }

    private static Diagnostic RejectConstructor(INamedTypeSymbol type, Location location, string reason)
        => Diagnostic.Create(Descriptors.EventCaseConstructor, location, type.Name, reason);

    private static IFieldSymbol[] FieldsOfType(Compilation compilation, ITypeSymbol payload)
    {
        INamedTypeSymbol? native = compilation.GetTypeByMetadataName(NativeEventName);

        if (native is null)
            return [];

        return
        [
            .. native.GetMembers()
                .OfType<IFieldSymbol>()
                .Where(field => !field.IsStatic && SymbolEqualityComparer.Default.Equals(field.Type, payload))
        ];
    }

    private static bool HasNativeParameters(IMethodSymbol constructor, Compilation compilation, out bool takesContext)
    {
        takesContext = false;

        if (constructor.Parameters is [{ RefKind: RefKind.In }])
            return true;

        if (constructor.Parameters is [{ RefKind: RefKind.In }, { RefKind: RefKind.In } context])
        {
            INamedTypeSymbol? expected = compilation.GetTypeByMetadataName(ContextName);
            takesContext = expected is not null && SymbolEqualityComparer.Default.Equals(context.Type, expected);

            return takesContext;
        }

        return false;
    }

    private static bool IsPublicReadOnlyRecordStruct(INamedTypeSymbol type) => type is
    {
        TypeKind: TypeKind.Struct,
        IsRecord: true,
        IsReadOnly: true,
        IsGenericType: false,
        ContainingType: null,
        DeclaredAccessibility: Accessibility.Public
    };

    private static bool TryReadRange(AttributeData attribute, out NativeType first, out NativeType last)
    {
        first = default;
        last = default;

        if (attribute.ConstructorArguments is [TypedConstant single])
        {
            if (!TryReadNativeType(single, out first))
                return false;

            last = first;
            return true;
        }

        if (attribute.ConstructorArguments is [TypedConstant from, TypedConstant to])
            return TryReadNativeType(from, out first) && TryReadNativeType(to, out last);

        return false;
    }

    private static bool TryReadNativeType(TypedConstant constant, out NativeType nativeType)
    {
        nativeType = default;

        if (constant is not { Kind: TypedConstantKind.Enum, Type: INamedTypeSymbol enumType, Value: not null })
            return false;

        uint value = Convert.ToUInt32(constant.Value, CultureInfo.InvariantCulture);
        string typeName = enumType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        IFieldSymbol[] members =
        [
            .. enumType.GetMembers()
                .OfType<IFieldSymbol>()
                .Where(member => member.HasConstantValue && Convert.ToUInt32(member.ConstantValue, CultureInfo.InvariantCulture) == value)
        ];

        string label = members is [IFieldSymbol member]
            ? $"{typeName}.{member.Name}"
            : $"({typeName})0x{value.ToString("X", CultureInfo.InvariantCulture)}";

        nativeType = new NativeType(value, label);
        return true;
    }

    private readonly record struct NativeConstructor(string? Field, bool TakesContext);

    private readonly record struct NativeType(uint Value, string Label);
}
