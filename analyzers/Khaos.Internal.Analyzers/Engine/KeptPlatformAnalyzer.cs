// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.Internal.Analyzers.Engine;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class KeptPlatformAnalyzer : DiagnosticAnalyzer
{
    private const string PlatformName = "System.OperatingSystem";
    private const string QuestionPrefix = "Is";

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.KeptPlatform];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            if (start.Compilation.GetTypeByMetadataName(PlatformName) is { } platform)
                start.RegisterOperationAction(context => Analyze(context, platform), OperationKind.Invocation);
        });
    }

    private static void Analyze(OperationAnalysisContext context, INamedTypeSymbol platform)
    {
        IInvocationOperation question = (IInvocationOperation)context.Operation;
        IMethodSymbol method = question.TargetMethod;

        if (!method.IsStatic || !method.Name.StartsWith(QuestionPrefix, StringComparison.Ordinal) || !SymbolEqualityComparer.Default.Equals(method.ContainingType, platform))
            return;

        if (TryGetKeeper(question, out ISymbol? keeper))
            context.ReportDiagnostic(Diagnostic.Create(Descriptors.KeptPlatform, question.Syntax.GetLocation(), keeper.Name, method.Name));
    }

    private static bool TryGetKeeper(IOperation answer, [NotNullWhen(true)] out ISymbol? keeper)
    {
        IOperation? parent = answer.Parent;

        while (parent is IUnaryOperation or IBinaryOperation or IParenthesizedOperation or IConversionOperation)
            parent = parent.Parent;

        keeper = parent switch
        {
            IFieldInitializerOperation field => field.InitializedFields.FirstOrDefault(),
            IPropertyInitializerOperation property => property.InitializedProperties.FirstOrDefault(),
            ISimpleAssignmentOperation { Target: IMemberReferenceOperation target } => target.Member,
            _ => null
        };

        return keeper is not null;
    }
}
