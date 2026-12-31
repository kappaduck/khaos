// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Hosting;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ServiceTooEarlyAnalyzer : DiagnosticAnalyzer
{
    private const string PlayersName = "Players";

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.ServiceTooEarly];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            if (GameTypes.TryFind(start.Compilation, out INamedTypeSymbol? game))
                start.RegisterOperationAction(context => Analyze(context, game), OperationKind.PropertyReference);
        });
    }

    private static void Analyze(OperationAnalysisContext context, INamedTypeSymbol game)
    {
        IPropertyReferenceOperation reference = (IPropertyReferenceOperation)context.Operation;

        if (context.ContainingSymbol is not IMethodSymbol { MethodKind: MethodKind.Constructor } constructor || reference.Instance is not IInstanceReferenceOperation)
            return;

        if (!SymbolEqualityComparer.Default.Equals(reference.Property.ContainingType, game) || !IsGivenLater(reference.Property) || IsCalledLater(reference))
            return;

        context.ReportDiagnostic(Diagnostic.Create(Descriptors.ServiceTooEarly, reference.Syntax.GetLocation(), reference.Property.Name, constructor.ContainingType.Name));
    }

    private static bool IsCalledLater(IOperation operation)
    {
        for (IOperation? parent = operation.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation or INameOfOperation)
                return true;
        }

        return false;
    }

    private static bool IsGivenLater(IPropertySymbol property) => GameTypes.IsService(property) || property.Name == PlayersName;
}
