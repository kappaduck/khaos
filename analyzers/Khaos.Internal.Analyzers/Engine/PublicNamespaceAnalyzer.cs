// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Internal.Analyzers.Interop.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Internal.Analyzers.Engine;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class PublicNamespaceAnalyzer : DiagnosticAnalyzer
{
    private const string Root = "KappaDuck.Khaos";

    private static readonly HashSet<string> _namespaces =
    [
        with(StringComparer.Ordinal),
        Root,
        $"{Root}.Assets",
        $"{Root}.Events",
        $"{Root}.Graphics",
        $"{Root}.Hosting",
        $"{Root}.Input",
        $"{Root}.Mathematics",
        $"{Root}.Windowing"
    ];

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.PublicNamespace];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);

        context.RegisterSymbolAction(Analyze, SymbolKind.NamedType);
    }

    private static void Analyze(SymbolAnalysisContext context)
    {
        INamedTypeSymbol type = (INamedTypeSymbol)context.Symbol;

        if (type.ContainingType is not null || !Visibility.LeavesAssembly(type))
            return;

        string name = type.ContainingNamespace.ToDisplayString();

        if (!_namespaces.Contains(name))
            context.ReportDiagnostic(Diagnostic.Create(Descriptors.PublicNamespace, type.Locations[0], type.Name, name));
    }
}
