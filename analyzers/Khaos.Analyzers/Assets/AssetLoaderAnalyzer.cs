// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Assets;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AssetLoaderAnalyzer : DiagnosticAnalyzer
{
    private const string WrittenProperty = "Written";

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
    [
        Descriptors.AssetLoaderShape,
        Descriptors.AssetLoadersShareExtension
    ];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            if (start.Compilation.GetTypeByMetadataName(AssetLoaderRules.AttributeName) is null)
                return;

            Lazy<AssetPlan> plan = new(() => AssetPlan.Create(start.Compilation, start.Options, start.CancellationToken));

            start.RegisterSymbolAction(context => Analyze(context, plan), SymbolKind.NamedType);
        });
    }

    private static void Analyze(SymbolAnalysisContext context, Lazy<AssetPlan> plan)
    {
        INamedTypeSymbol type = (INamedTypeSymbol)context.Symbol;

        if (type.TypeKind != TypeKind.Class)
            return;

        AttributeData[] attributes = [.. AssetFolderRules.AttributesOf(type, AssetLoaderRules.AttributeName)];

        if (attributes.Length == 0)
            return;

        if (AssetLoaderRules.ProblemOf(type) is { } problem)
        {
            context.ReportDiagnostic(Diagnostic.Create(Descriptors.AssetLoaderShape, type.Locations[0], type.Name, problem));
            return;
        }

        foreach (AttributeData attribute in attributes)
        {
            Location location = attribute.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken).GetLocation() ?? type.Locations[0];

            string? extension = AssetLoaderRules.ExtensionOf(attribute);

            if (extension is null)
            {
                context.ReportDiagnostic(Diagnostic.Create(Descriptors.AssetLoaderShape, location, PropertiesOf(attribute), type.Name, $"reads '{AssetFolderRules.TextOf(attribute, 0)}'; write an extension with its dot, such as '.pond'"));
                continue;
            }

            INamedTypeSymbol first = plan.Value.Loaders.First(loader => string.Equals(loader.Value.Extension, extension, StringComparison.Ordinal)).Key;

            if (!SymbolEqualityComparer.Default.Equals(first, type))
                context.ReportDiagnostic(Diagnostic.Create(Descriptors.AssetLoadersShareExtension, location, type.Name, extension, first.Name));
        }
    }

    private static ImmutableDictionary<string, string?> PropertiesOf(AttributeData attribute)
    {
        string written = $".{AssetFolderRules.TextOf(attribute, 0)}";

        return AssetLoaderRules.IsExtension(written) ? ImmutableDictionary<string, string?>.Empty.Add(WrittenProperty, written) : [];
    }
}
