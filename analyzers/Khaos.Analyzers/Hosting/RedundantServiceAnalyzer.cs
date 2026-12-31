// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Hosting;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RedundantServiceAnalyzer : DiagnosticAnalyzer
{
    private const string ServiceProperty = "Service";

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.RedundantService];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            if (!GameTypes.TryFind(start.Compilation, out INamedTypeSymbol? game))
                return;

            ImmutableArray<IPropertySymbol> services = [.. game.GetMembers().OfType<IPropertySymbol>().Where(GameTypes.IsService)];
            start.RegisterSymbolAction(context => Analyze(context, game, services), SymbolKind.Method);
        });
    }

    private static void Analyze(SymbolAnalysisContext context, INamedTypeSymbol game, ImmutableArray<IPropertySymbol> services)
    {
        if (context.Symbol is not IMethodSymbol { MethodKind: MethodKind.Constructor } constructor || !GameTypes.IsGame(constructor.ContainingType, game))
            return;

        foreach (IParameterSymbol parameter in constructor.Parameters)
        {
            IPropertySymbol? service = services.FirstOrDefault(property => SymbolEqualityComparer.Default.Equals(property.Type, parameter.Type));

            if (service is not null)
            {
                ImmutableDictionary<string, string?> properties = ImmutableDictionary<string, string?>.Empty.Add(ServiceProperty, service.Name);
                context.ReportDiagnostic(Diagnostic.Create(Descriptors.RedundantService, parameter.Locations[0], properties, constructor.ContainingType.Name, parameter.Name, service.Name));
            }
        }
    }
}
