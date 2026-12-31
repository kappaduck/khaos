// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Graphics;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ColorWithoutAlphaAnalyzer : DiagnosticAnalyzer
{
    private const string ColorName = "KappaDuck.Khaos.Graphics.Color";
    private const string FactoryName = "FromHex";
    private const string Opaque = "FF";
    private const string Prefix = "0x";
    private const string WrittenProperty = "Written";
    private const int Digits = 6;
    private const char Separator = '_';

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.ColorWithoutAlpha];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            if (start.Compilation.GetTypeByMetadataName(ColorName) is { } color)
                start.RegisterOperationAction(context => Analyze(context, color), OperationKind.Invocation);
        });
    }

    private static void Analyze(OperationAnalysisContext context, INamedTypeSymbol color)
    {
        IInvocationOperation call = (IInvocationOperation)context.Operation;

        if (!TryGetHexLiteral(call, color, out LiteralExpressionSyntax? literal))
            return;

        if (WithAlpha(literal.Token.Text) is { } written)
        {
            ImmutableDictionary<string, string?> properties = ImmutableDictionary<string, string?>.Empty.Add(WrittenProperty, written);
            context.ReportDiagnostic(Diagnostic.Create(Descriptors.ColorWithoutAlpha, literal.GetLocation(), properties, literal.Token.Text, written));
        }
    }

    private static bool TryGetHexLiteral(IInvocationOperation call, INamedTypeSymbol color, [NotNullWhen(true)] out LiteralExpressionSyntax? literal)
    {
        literal = null;

        if (call.TargetMethod is not { Name: FactoryName, Parameters: [{ Type.SpecialType: SpecialType.System_UInt32 }] })
            return false;

        if (!SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType, color))
            return false;

        literal = call.Arguments[0].Value.Syntax as LiteralExpressionSyntax;
        return literal is not null;
    }

    private static string? WithAlpha(string text)
    {
        ReadOnlySpan<char> number = text;

        if (!number.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
            return null;

        ReadOnlySpan<char> digits = number[Prefix.Length..].TrimEnd("uU");
        int separators = CountOf(Separator, digits);

        if (digits.Length - separators != Digits)
            return null;

        return text.Insert(Prefix.Length + digits.Length, separators == 0 ? Opaque : $"{Separator}{Opaque}");
    }

    private static int CountOf(char searched, ReadOnlySpan<char> text)
    {
        int count = 0;

        foreach (char character in text)
        {
            if (character == searched)
                count++;
        }

        return count;
    }
}
