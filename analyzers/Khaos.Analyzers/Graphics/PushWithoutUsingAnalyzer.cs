// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Graphics;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class PushWithoutUsingAnalyzer : DiagnosticAnalyzer
{
    private const string CanvasName = "KappaDuck.Khaos.Graphics.Canvas";
    private const string PushName = "Push";

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.PushWithoutUsing];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            if (start.Compilation.GetTypeByMetadataName(CanvasName) is { } canvas)
                start.RegisterOperationAction(context => Analyze(context, canvas), OperationKind.Invocation);
        });
    }

    private static void Analyze(OperationAnalysisContext context, INamedTypeSymbol canvas)
    {
        IInvocationOperation call = (IInvocationOperation)context.Operation;

        if (call.TargetMethod.Name != PushName || !SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType, canvas))
            return;

        if (call.Parent is IExpressionStatementOperation)
            context.ReportDiagnostic(Diagnostic.Create(Descriptors.PushWithoutUsing, call.Syntax.GetLocation()));
    }
}
