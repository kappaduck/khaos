// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Hosting;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ApplicationNeverRunAnalyzer : DiagnosticAnalyzer
{
    private const string BuilderName = "KappaDuck.Khaos.Hosting.KhaosApplicationBuilder";
    private const string BuildName = "Build";

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.ApplicationNeverRun];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            if (start.Compilation.GetTypeByMetadataName(BuilderName) is { } builder)
                start.RegisterOperationAction(context => Analyze(context, builder), OperationKind.Invocation);
        });
    }

    private static void Analyze(OperationAnalysisContext context, INamedTypeSymbol builder)
    {
        IInvocationOperation call = (IInvocationOperation)context.Operation;

        if (call is not { Parent: IExpressionStatementOperation, TargetMethod.Name: BuildName, Syntax: InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax access } })
            return;

        if (SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType, builder))
            context.ReportDiagnostic(Diagnostic.Create(Descriptors.ApplicationNeverRun, access.Name.GetLocation()));
    }
}
