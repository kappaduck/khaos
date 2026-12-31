// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Concurrent;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Hosting;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UselessNullAnalyzer : DiagnosticAnalyzer
{
    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.UselessNull];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            if (GameTypes.TryFind(start.Compilation, out INamedTypeSymbol? game))
                start.RegisterSymbolStartAction(context => AnalyzeType(context, game), SymbolKind.NamedType);
        });
    }

    private static void AnalyzeType(SymbolStartAnalysisContext context, INamedTypeSymbol game)
    {
        INamedTypeSymbol type = (INamedTypeSymbol)context.Symbol;

        if (!GameTypes.IsGame(type, game) || !GameTypes.TryGetStart(type, out IMethodSymbol? start))
            return;

        Dictionary<ISymbol, EqualsValueClauseSyntax> nulls = NullsOf(type, context.CancellationToken);

        if (nulls.Count == 0)
            return;

        ConcurrentDictionary<IMethodSymbol, IMethodBodyOperation> bodies = new(SymbolEqualityComparer.Default);

        context.RegisterOperationBlockAction(context =>
        {
            IMethodBodyOperation? body = context.OperationBlocks.Select(static block => block.Parent).OfType<IMethodBodyOperation>().FirstOrDefault();

            if (body is not null)
                bodies[(IMethodSymbol)context.OwningSymbol] = body;
        });

        context.RegisterSymbolEndAction(context =>
        {
            foreach (ISymbol member in StartFlow.MembersGivenBy(start, [.. nulls.Keys], method => bodies.TryGetValue(method, out IMethodBodyOperation? body) ? body : null, context.CancellationToken))
                context.ReportDiagnostic(Diagnostic.Create(Descriptors.UselessNull, nulls[member].GetLocation(), member.Name));
        });
    }

    private static Dictionary<ISymbol, EqualsValueClauseSyntax> NullsOf(INamedTypeSymbol type, CancellationToken cancellationToken)
    {
        Dictionary<ISymbol, EqualsValueClauseSyntax> nulls = [with(SymbolEqualityComparer.Default)];

        foreach (ISymbol member in type.GetMembers().Where(IsNeverNull))
        {
            EqualsValueClauseSyntax? initializer = member.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken) switch
            {
                VariableDeclaratorSyntax field => field.Initializer,
                PropertyDeclarationSyntax property => property.Initializer,
                _ => null
            };

            if (initializer is not null && IsForgivenNull(initializer.Value))
                nulls.Add(member, initializer);
        }

        return nulls;
    }

    private static bool IsNeverNull(ISymbol member) => member switch
    {
        IFieldSymbol { IsStatic: false, Type: { IsReferenceType: true, NullableAnnotation: NullableAnnotation.NotAnnotated } } => true,
        IPropertySymbol { IsStatic: false, Type: { IsReferenceType: true, NullableAnnotation: NullableAnnotation.NotAnnotated } } => true,
        _ => false
    };

    private static bool IsForgivenNull(ExpressionSyntax value) => value is PostfixUnaryExpressionSyntax
    {
        RawKind: (int)SyntaxKind.SuppressNullableWarningExpression,
        Operand: DefaultExpressionSyntax or LiteralExpressionSyntax
        {
            RawKind: (int)SyntaxKind.NullLiteralExpression or (int)SyntaxKind.DefaultLiteralExpression
        }
    };
}
