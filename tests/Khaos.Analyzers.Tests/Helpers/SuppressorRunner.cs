// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Tests.Helpers;

internal static class SuppressorRunner<TSuppressor> where TSuppressor : DiagnosticSuppressor, new()
{
    internal static async Task<AnalyzerResult> RunAsync(string id, CSharpCompilation compilation)
    {
        CompilationWithAnalyzersOptions analysis = new(new AnalyzerOptions([]), static (exception, _, _) => throw new InvalidOperationException($"{typeof(TSuppressor).Name} threw during analysis.", exception), true, false);
        ImmutableArray<Diagnostic> reported = await compilation.WithAnalyzers([new TSuppressor()], analysis).GetAllDiagnosticsAsync();

        return new AnalyzerResult([.. DiagnosticText.InSourceOrder(reported.Where(diagnostic => string.Equals(diagnostic.Id, id, StringComparison.Ordinal)))], [.. compilation.GetDiagnostics()]);
    }
}
