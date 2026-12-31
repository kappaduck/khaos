// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Mathematics.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Mathematics;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class DroppedResultAnalyzer : DiagnosticAnalyzer
{
    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.DroppedResult];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterOperationAction(Analyze, OperationKind.ExpressionStatement);
    }

    private static void Analyze(OperationAnalysisContext context)
    {
        IExpressionStatementOperation statement = (IExpressionStatementOperation)context.Operation;

        if (statement.Operation is not IInvocationOperation { Syntax: InvocationExpressionSyntax syntax } call)
            return;

        if (!OnlyGivesResult(call.TargetMethod))
            return;

        string result = call.TargetMethod.ReturnType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
        context.ReportDiagnostic(Diagnostic.Create(Descriptors.DroppedResult, LocationOf(syntax), call.TargetMethod.Name, result));
    }

    private static bool OnlyGivesResult(IMethodSymbol method)
    {
        if (method.ReturnsVoid || !Values.NeverChanges(method.ContainingType))
            return false;

        return method.Parameters.All(static parameter => parameter.RefKind is not (RefKind.Out or RefKind.Ref));
    }

    private static Location LocationOf(InvocationExpressionSyntax call)
        => call.Expression is MemberAccessExpressionSyntax access ? access.Name.GetLocation() : call.Expression.GetLocation();
}
