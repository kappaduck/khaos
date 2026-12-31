// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Hosting;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AsyncGameMethodAnalyzer : DiagnosticAnalyzer
{
    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.AsyncGameMethod];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            if (GameTypes.TryFind(start.Compilation, out INamedTypeSymbol? game))
                start.RegisterSymbolAction(context => Analyze(context, game), SymbolKind.Method);
        });
    }

    private static void Analyze(SymbolAnalysisContext context, INamedTypeSymbol game)
    {
        if (context.Symbol is IMethodSymbol { IsAsync: true, IsOverride: true, ReturnsVoid: true } method && IsFromGame(method, game))
            context.ReportDiagnostic(Diagnostic.Create(Descriptors.AsyncGameMethod, method.Locations[0], method.Name));
    }

    private static bool IsFromGame(IMethodSymbol method, INamedTypeSymbol game)
    {
        IMethodSymbol real = method;

        while (real.OverriddenMethod is { } overridden)
            real = overridden;

        return SymbolEqualityComparer.Default.Equals(real.ContainingType, game);
    }
}
