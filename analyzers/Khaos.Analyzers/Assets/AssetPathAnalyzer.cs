// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Assets;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AssetPathAnalyzer : DiagnosticAnalyzer
{
    private const string AssetName = "KappaDuck.Khaos.Assets.Asset";
    private const string NameProperty = "Name";
    private const string PathParameter = "path";

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
    [
        Descriptors.AssetPathWithName,
        Descriptors.AssetPathWithoutFile
    ];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            INamedTypeSymbol? asset = start.Compilation.GetTypeByMetadataName(AssetName);

            if (asset is null)
                return;

            Lazy<AssetPlan> plan = new(() => AssetPlan.Create(start.Compilation, start.Options, start.CancellationToken));

            start.RegisterOperationAction(context => Analyze(context, plan, asset), OperationKind.Invocation);
        });
    }

    private static void Analyze(OperationAnalysisContext context, Lazy<AssetPlan> plan, INamedTypeSymbol asset)
    {
        IInvocationOperation call = (IInvocationOperation)context.Operation;

        if (!SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType, asset) || !TryGetFactory(call.TargetMethod, out string? factory))
            return;

        IArgumentOperation? argument = call.Arguments.FirstOrDefault(static argument => string.Equals(argument.Parameter?.Name, PathParameter, StringComparison.Ordinal));

        if (argument is null)
            return;

        string? path = AssetPaths.Normalize(argument.Value.ConstantValue.Value as string);

        if (path is null || plan.Value.Files.Length == 0)
            return;

        string? name = NameOf(call, plan.Value, factory, path, context.CancellationToken);

        if (Array.BinarySearch(plan.Value.Files, path, StringComparer.Ordinal) < 0)
        {
            ReportMissingFile(context, plan.Value, argument, path, name);
            return;
        }

        if (name is not null)
            context.ReportDiagnostic(Diagnostic.Create(Descriptors.AssetPathWithName, call.Syntax.GetLocation(), PropertiesOf(name), path, name));
    }

    private static void ReportMissingFile(OperationAnalysisContext context, AssetPlan plan, IArgumentOperation argument, string path, string? name)
    {
        string? other = Array.Find(plan.Files, file => string.Equals(file, path, StringComparison.OrdinalIgnoreCase));

        string advice = (name, other) switch
        {
            (not null, _) => $"use '{name}', which shows a magenta checker until it is drawn",
            (_, not null) => $"'{other}' is there, with other upper and lower case",
            _ => "add it, or correct its path"
        };

        context.ReportDiagnostic(Diagnostic.Create(Descriptors.AssetPathWithoutFile, argument.Value.Syntax.GetLocation(), PropertiesOf(name), path, advice));
    }

    private static ImmutableDictionary<string, string?> PropertiesOf(string? name)
        => name is null ? [] : ImmutableDictionary<string, string?>.Empty.Add(NameProperty, name);

    private static bool TryGetFactory(IMethodSymbol method, [NotNullWhen(true)] out string? factory)
    {
        factory = method switch
        {
            { Name: "Image" } => AssetKind.Image(string.Empty).Create,
            { Name: "Text" } => AssetKind.Text(string.Empty).Create,
            { Name: "Custom", TypeArguments: [var type, var loader] } => AssetKind.Custom(string.Empty, FullNameOf(type), FullNameOf(loader), true).Create,
            _ => null
        };

        return factory is not null;
    }

    private static string FullNameOf(ITypeSymbol type) => type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

    private static string? NameOf(IInvocationOperation call, AssetPlan plan, string factory, string path, CancellationToken cancellationToken)
    {
        if (!NameGivesSameType(plan, factory, path))
            return null;

        (string? name, string? qualifier) = plan.FullNameOf(path);

        if (name is null || call.SemanticModel is null)
            return null;

        return AssetScope.Contains(call.SemanticModel, call.Syntax.SpanStart, name, cancellationToken) ? name : $"{qualifier}{name}";
    }

    private static bool NameGivesSameType(AssetPlan plan, string factory, string path)
        => plan.Kinds.Of(path) is { } kind && string.Equals(kind.Create, factory, StringComparison.Ordinal);
}
