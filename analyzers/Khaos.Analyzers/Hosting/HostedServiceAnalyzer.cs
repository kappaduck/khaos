// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Hosting;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class HostedServiceAnalyzer : DiagnosticAnalyzer
{
    private const string AddName = "AddHostedService";
    private const string BuilderName = "KappaDuck.Khaos.Hosting.KhaosApplicationBuilder";

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.HostedServiceNeverRun];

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

        if (call.TargetMethod.Name != AddName || !AreServicesOf(call, builder) || call.Syntax is not InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax access })
            return;

        context.ReportDiagnostic(Diagnostic.Create(Descriptors.HostedServiceNeverRun, access.Name.GetLocation()));
    }

    private static bool AreServicesOf(IInvocationOperation call, INamedTypeSymbol builder)
    {
        IOperation? services = call;

        while (services is IInvocationOperation or IConversionOperation)
            services = services is IInvocationOperation chained ? chained.Instance ?? chained.Arguments.FirstOrDefault()?.Value : ((IConversionOperation)services).Operand;

        return services is IPropertyReferenceOperation reference && SymbolEqualityComparer.Default.Equals(reference.Property.ContainingType, builder);
    }
}
