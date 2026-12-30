// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Input.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Concurrent;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Input;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InputActionsAnalyzer : DiagnosticAnalyzer
{
    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
    [
        Descriptors.InputActionsTwice,
        Descriptors.TooManyActions,
        Descriptors.ActionKind,
        Descriptors.ActionNamedLikeMember
    ];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            INamedTypeSymbol? attribute = start.Compilation.GetTypeByMetadataName(InputActionRules.AttributeName);

            if (attribute is null)
                return;

            ConcurrentBag<INamedTypeSymbol> marked = [];

            start.RegisterSymbolAction(context => Analyze(context, attribute, marked), SymbolKind.NamedType);
            start.RegisterCompilationEndAction(context => ReportDuplicateEnums(context, marked));
        });
    }

    private static void Analyze(SymbolAnalysisContext context, INamedTypeSymbol attribute, ConcurrentBag<INamedTypeSymbol> marked)
    {
        INamedTypeSymbol type = (INamedTypeSymbol)context.Symbol;

        if (type.TypeKind != TypeKind.Enum || !HasInputActionsAttribute(type, attribute))
            return;

        marked.Add(type);

        foreach (Diagnostic problem in InputActionRules.Check(type, context.Compilation))
            context.ReportDiagnostic(problem);

        static bool HasInputActionsAttribute(INamedTypeSymbol type, INamedTypeSymbol attribute)
            => type.GetAttributes().Any(d => SymbolEqualityComparer.Default.Equals(d.AttributeClass, attribute));
    }

    private static void ReportDuplicateEnums(CompilationAnalysisContext context, ConcurrentBag<INamedTypeSymbol> marked)
    {
        if (marked.Count < 2)
            return;

        INamedTypeSymbol[] ordered = [.. marked.OrderBy(static type => type.Locations[0].SourceTree?.FilePath, StringComparer.Ordinal).ThenBy(static type => type.Locations[0].SourceSpan.Start)];
        INamedTypeSymbol first = ordered[0];

        for (int i = 1; i < ordered.Length; i++)
            context.ReportDiagnostic(Diagnostic.Create(Descriptors.InputActionsTwice, ordered[i].Locations[0], ordered[i].Name, first.Name));
    }
}
