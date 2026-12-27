// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Hosting;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RedundantServiceAnalyzer : DiagnosticAnalyzer
{
    private const string GameName = "KappaDuck.Khaos.Game2D";

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.RedundantService];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            INamedTypeSymbol? game = start.Compilation.GetTypeByMetadataName(GameName);

            if (game is null)
                return;

            ImmutableArray<IPropertySymbol> services = [.. game.GetMembers().OfType<IPropertySymbol>().Where(IsService)];
            start.RegisterSymbolAction(context => Analyze(context, game, services), SymbolKind.Method);
        });

        static bool IsService(IPropertySymbol property) => property is
        {
            DeclaredAccessibility: Accessibility.Public,
            IsStatic: false,
            Type:
            {
                TypeKind: TypeKind.Class,
                SpecialType: SpecialType.None
            }
        };
    }

    private static void Analyze(SymbolAnalysisContext context, INamedTypeSymbol game, ImmutableArray<IPropertySymbol> services)
    {
        if (context.Symbol is not IMethodSymbol { MethodKind: MethodKind.Constructor } constructor || !IsGame(constructor.ContainingType, game))
            return;

        foreach (IParameterSymbol parameter in constructor.Parameters)
        {
            IPropertySymbol? service = services.FirstOrDefault(p => SymbolEqualityComparer.Default.Equals(p.Type, parameter.Type));

            if (service is not null)
                context.ReportDiagnostic(Diagnostic.Create(Descriptors.RedundantService, parameter.Locations[0], constructor.ContainingType.Name, parameter.Name, service.Name));
        }
    }

    private static bool IsGame(INamedTypeSymbol type, INamedTypeSymbol game)
    {
        for (INamedTypeSymbol? current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(current, game))
                return true;
        }

        return false;
    }
}
