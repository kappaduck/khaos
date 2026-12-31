// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace KappaDuck.Khaos.CodeFixes.Mathematics.Helpers;

internal static class Assignables
{
    internal static bool CanAssign(ExpressionSyntax value, SemanticModel model, CancellationToken cancellationToken) => model.GetSymbolInfo(value, cancellationToken).Symbol switch
    {
        IFieldSymbol field => !field.IsReadOnly && !field.IsConst,
        ILocalSymbol local => !local.IsConst && !local.IsForEach && !local.IsUsing && local.RefKind != RefKind.RefReadOnly,
        IParameterSymbol parameter => parameter.RefKind is not (RefKind.In or RefKind.RefReadOnlyParameter),
        IPropertySymbol { SetMethod: { IsInitOnly: false } set } => model.IsAccessible(value.SpanStart, set),
        _ => false
    };
}
