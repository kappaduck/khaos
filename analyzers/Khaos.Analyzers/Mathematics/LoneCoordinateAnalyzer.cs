// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Mathematics.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Mathematics;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class LoneCoordinateAnalyzer : DiagnosticAnalyzer
{
    private const string FrameworkName = "KappaDuck.Khaos.Mathematics.Point";
    private const string VectorName = "System.Numerics.Vector2";

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.LoneCoordinate];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            if (start.Compilation.GetTypeByMetadataName(FrameworkName) is null)
                return;

            INamedTypeSymbol? vector = start.Compilation.GetTypeByMetadataName(VectorName);

            start.RegisterSyntaxNodeAction(
                context => Analyze(context, vector),
                SyntaxKind.SimpleAssignmentExpression,
                SyntaxKind.AddAssignmentExpression,
                SyntaxKind.SubtractAssignmentExpression,
                SyntaxKind.MultiplyAssignmentExpression,
                SyntaxKind.DivideAssignmentExpression);
        });
    }

    private static void Analyze(SyntaxNodeAnalysisContext context, INamedTypeSymbol? vector)
    {
        AssignmentExpressionSyntax assignment = (AssignmentExpressionSyntax)context.Node;

        if (assignment.Left is not MemberAccessExpressionSyntax access || !IsRefused(context, access, vector))
            return;

        context.ReportDiagnostic(Diagnostic.Create(Descriptors.LoneCoordinate, access.GetLocation(), access.ToString(), access.Expression.ToString()));
    }

    private static bool IsRefused(SyntaxNodeAnalysisContext context, MemberAccessExpressionSyntax access, INamedTypeSymbol? vector)
    {
        SymbolInfo info = context.SemanticModel.GetSymbolInfo(access, context.CancellationToken);

        return (info.Symbol ?? info.CandidateSymbols.FirstOrDefault()) switch
        {
            IPropertySymbol { SetMethod.IsInitOnly: true } property => Values.NeverChanges(property.ContainingType),
            IFieldSymbol field when SymbolEqualityComparer.Default.Equals(field.ContainingType, vector) => IsCopy(context, access.Expression),
            _ => false
        };
    }

    private static bool IsCopy(SyntaxNodeAnalysisContext context, ExpressionSyntax value)
        => context.SemanticModel.GetSymbolInfo(value, context.CancellationToken).Symbol is IPropertySymbol { ReturnsByRef: false, ReturnsByRefReadonly: false };
}
