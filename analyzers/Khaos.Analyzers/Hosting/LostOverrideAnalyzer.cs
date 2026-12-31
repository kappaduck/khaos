// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Concurrent;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Hosting;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class LostOverrideAnalyzer : DiagnosticAnalyzer
{
    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Descriptors.LostOverride];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            if (!GameTypes.TryFind(start.Compilation, out INamedTypeSymbol? game))
                return;

            ImmutableArray<IMethodSymbol> methods = [.. game.GetMembers().OfType<IMethodSymbol>().Where(static method => method.IsVirtual || method.IsAbstract)];
            start.RegisterSymbolStartAction(context => AnalyzeType(context, game, methods), SymbolKind.NamedType);
        });
    }

    private static void AnalyzeType(SymbolStartAnalysisContext context, INamedTypeSymbol game, ImmutableArray<IMethodSymbol> methods)
    {
        INamedTypeSymbol type = (INamedTypeSymbol)context.Symbol;

        if (!GameTypes.IsGame(type, game))
            return;

        ImmutableArray<IMethodSymbol> lookalikes = [.. type.GetMembers().OfType<IMethodSymbol>().Where(method => IsLookalike(method, methods))];

        if (lookalikes.IsEmpty)
            return;

        ConcurrentDictionary<IMethodSymbol, bool> used = new(SymbolEqualityComparer.Default);

        context.RegisterOperationAction(context => used[((IInvocationOperation)context.Operation).TargetMethod.OriginalDefinition] = true, OperationKind.Invocation);
        context.RegisterOperationAction(context => used[((IMethodReferenceOperation)context.Operation).Method.OriginalDefinition] = true, OperationKind.MethodReference);

        context.RegisterSymbolEndAction(context =>
        {
            foreach (IMethodSymbol method in lookalikes.Where(method => !used.ContainsKey(method)))
                Report(context, method, methods.First(real => IsNamedLike(method, real)));
        });
    }

    private static bool IsLookalike(IMethodSymbol method, ImmutableArray<IMethodSymbol> methods)
    {
        if (method is not { IsOverride: false, IsStatic: false, MethodKind: MethodKind.Ordinary })
            return false;

        bool isHidden = method.DeclaredAccessibility == Accessibility.Private || (method.DeclaredAccessibility == Accessibility.Protected && method.ContainingType.IsSealed);

        return isHidden && methods.Any(real => IsNamedLike(method, real) && !HasSameParameters(method, real));
    }

    private static bool HasSameParameters(IMethodSymbol method, IMethodSymbol real)
        => method.Parameters.Select(static parameter => parameter.Type).SequenceEqual(real.Parameters.Select(static parameter => parameter.Type), SymbolEqualityComparer.Default);

    private static bool IsNamedLike(IMethodSymbol method, IMethodSymbol real) => string.Equals(method.Name, real.Name, StringComparison.OrdinalIgnoreCase);

    private static void Report(SymbolAnalysisContext context, IMethodSymbol method, IMethodSymbol real)
    {
        string parameters = string.Join(", ", real.Parameters.Select(static parameter => $"{parameter.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)} {parameter.Name}"));
        context.ReportDiagnostic(Diagnostic.Create(Descriptors.LostOverride, method.Locations[0], method.Name, $"protected override void {real.Name}({parameters})"));
    }
}
