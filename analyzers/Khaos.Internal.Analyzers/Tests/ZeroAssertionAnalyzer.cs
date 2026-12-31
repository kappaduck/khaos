// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Internal.Analyzers.Tests;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ZeroAssertionAnalyzer : DiagnosticAnalyzer
{
    private const string AssertionName = "BeEqualTo";
    private const string AssertionsNamespace = "TUnit.Assertions.Should";

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.ZeroAssertion];

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterOperationAction(Analyze, OperationKind.Invocation);
    }

    private static void Analyze(OperationAnalysisContext context)
    {
        IInvocationOperation call = (IInvocationOperation)context.Operation;

        if (call.TargetMethod.Name != AssertionName || !call.TargetMethod.ContainingNamespace.ToDisplayString().StartsWith(AssertionsNamespace, StringComparison.Ordinal))
            return;

        IOperation? source = call.Instance ?? call.Arguments.FirstOrDefault(static argument => argument.Parameter?.Ordinal == 0)?.Value;
        IArgumentOperation? expected = call.Arguments.FirstOrDefault(argument => argument.Value != source && argument.ArgumentKind == ArgumentKind.Explicit);

        if (expected?.Syntax is not ArgumentSyntax { Expression: LiteralExpressionSyntax } || !IsZero(expected.Value) || source?.Type is not INamedTypeSymbol { TypeArguments: [{ } asserted] } || !IsNumber(asserted))
            return;

        context.ReportDiagnostic(Diagnostic.Create(Descriptors.ZeroAssertion, expected.Syntax.GetLocation(), expected.Syntax.ToString()));
    }

    private static bool IsNumber(ITypeSymbol type) => type.SpecialType is >= SpecialType.System_SByte and <= SpecialType.System_Double;

    private static bool IsZero(IOperation value) => value.ConstantValue is { HasValue: true, Value: 0 or 0L or 0u or 0ul or 0f or 0d or 0m or (byte)0 or (sbyte)0 or (short)0 or (ushort)0 };
}
