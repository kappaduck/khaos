// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Shared.Results;

internal readonly union Checked<T>(Valid<T>, Invalid) where T : class
{
    internal ImmutableArray<Diagnostic> Diagnostics => this switch
    {
        Valid<T> valid => valid.Diagnostics,
        Invalid invalid => invalid.Diagnostics
    };

    internal static Checked<T> From(T value, ImmutableArray<Diagnostic> diagnostics)
    {
        if (diagnostics.Any(static d => d.Descriptor.DefaultSeverity == DiagnosticSeverity.Error))
            return new Invalid(diagnostics);

        return new Valid<T>(value, diagnostics);
    }
}
