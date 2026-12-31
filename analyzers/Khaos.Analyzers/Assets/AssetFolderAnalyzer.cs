// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;
using System.Globalization;

namespace KappaDuck.Khaos.Analyzers.Assets;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AssetFolderAnalyzer : DiagnosticAnalyzer
{
    private const string AssetQualifier = "KappaDuck.Khaos.Assets.";
    private const string CustomFactory = "Custom<T, TLoader>";
    private const string DirectoryOption = "build_property.KhaosAssetsDirectory";
    private const string FolderProperty = "Folder";
    private const string LibraryName = "KappaDuck.Khaos.Assets.AssetLibrary";
    private const string LoadName = "Load";
    private const string MissingClassProperty = "MissingClass";
    private const string NameProperty = "Name";
    private const string QualifierProperty = "Qualifier";
    private const string WrittenProperty = "Written";

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
    [
        Descriptors.AssetFolderShape,
        Descriptors.AssetWithoutFile,
        Descriptors.AssetNamedTwice,
        Descriptors.PlaceholderShape,
        Descriptors.PlaceholderWithoutFile,
        Descriptors.PlaceholderWithFile,
        Descriptors.AssetLoadedByPath,
        Descriptors.AssetNameHidden,
        Descriptors.AssetWithoutLoader
    ];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(static start =>
        {
            if (start.Compilation.GetTypeByMetadataName(AssetFolderRules.AttributeName) is null)
                return;

            INamedTypeSymbol? library = start.Compilation.GetTypeByMetadataName(LibraryName);
            Lazy<AssetPlan> plan = new(() => AssetPlan.Create(start.Compilation, start.Options, start.CancellationToken));

            start.RegisterSymbolAction(context => AnalyzeClass(context, plan), SymbolKind.NamedType);
            start.RegisterSyntaxNodeAction(context => AnalyzeName(context, plan, library), SyntaxKind.SimpleMemberAccessExpression);
            start.RegisterSyntaxNodeAction(context => AnalyzeHiddenName(context, plan, library), SyntaxKind.SimpleMemberAccessExpression);
            start.RegisterSyntaxNodeAction(context => AnalyzeLoad(context, plan, library), SyntaxKind.InvocationExpression);
        });
    }

    private static void AnalyzeClass(SymbolAnalysisContext context, Lazy<AssetPlan> plan)
    {
        INamedTypeSymbol type = (INamedTypeSymbol)context.Symbol;

        if (type.TypeKind != TypeKind.Class)
            return;

        AttributeData[] placeholders = [.. AssetFolderRules.AttributesOf(type, AssetFolderRules.PlaceholderName)];

        if (!AssetFolderRules.AttributesOf(type, AssetFolderRules.AttributeName).Any())
        {
            foreach (AttributeData placeholder in placeholders)
                Report(context, placeholder, Descriptors.PlaceholderShape, AssetFolderRules.TextOf(placeholder, 0), $"is on '{type.Name}', which has no [AssetFolder]; add one");

            return;
        }

        foreach (Diagnostic problem in AssetFolderRules.Check(type).Diagnostics)
            context.ReportDiagnostic(problem);

        if (!plan.Value.TryGetTree(type, out AssetTree? tree))
            return;

        ReportSharedFolder(context, plan.Value, type, tree.Root.Path);
        ReportConflicts(context, type, tree);
        ReportUnreadFiles(context, plan.Value, type, tree.Root.Path);
        ReportPlaceholders(context, plan.Value, type, tree, placeholders);
    }

    private static void ReportSharedFolder(SymbolAnalysisContext context, AssetPlan plan, INamedTypeSymbol type, string folder)
    {
        INamedTypeSymbol first = plan.Classes.First(@class => string.Equals(@class.Value.Folder, folder, StringComparison.Ordinal)).Key;

        if (!SymbolEqualityComparer.Default.Equals(first, type))
            context.ReportDiagnostic(Diagnostic.Create(Descriptors.AssetFolderShape, type.Locations[0], type.Name, $"names '{folder}', as '{first.Name}' does; give each class its own folder"));
    }

    private static void ReportConflicts(SymbolAnalysisContext context, INamedTypeSymbol type, AssetTree tree)
    {
        foreach (AssetConflict conflict in tree.Conflicts)
        {
            string reason = conflict.Other is { } other ? $"as '{other}' does" : ReasonOf(type, conflict.Name);
            context.ReportDiagnostic(Diagnostic.Create(Descriptors.AssetNamedTwice, type.Locations[0], conflict.Path, conflict.Name, reason));
        }
    }

    private static string ReasonOf(INamedTypeSymbol type, string name)
        => string.Equals(type.Name, name, StringComparison.Ordinal) ? "which is the name of its class" : "which the property 'Assets' of the game already has";

    private static void ReportUnreadFiles(SymbolAnalysisContext context, AssetPlan plan, INamedTypeSymbol type, string folder)
    {
        string[] folders = [.. plan.Classes.Select(static @class => @class.Value.Folder)];

        IEnumerable<IGrouping<string, string>> unread = plan.Files
            .Where(file => AssetPaths.IsNamedBy(file, folder, folders) && plan.Kinds.IsUnread(file))
            .GroupBy(static file => Path.GetExtension(file), StringComparer.OrdinalIgnoreCase);

        foreach (IGrouping<string, string> files in unread)
        {
            int others = files.Count() - 1;
            string named = others == 0 ? $"'{files.First()}' has" : $"'{files.First()}' and {others.ToString(CultureInfo.InvariantCulture)} more have";

            context.ReportDiagnostic(Diagnostic.Create(Descriptors.AssetWithoutLoader, type.Locations[0], named, files.Key.ToLowerInvariant()));
        }
    }

    private static void ReportPlaceholders(SymbolAnalysisContext context, AssetPlan plan, INamedTypeSymbol type, AssetTree tree, AttributeData[] placeholders)
    {
        HashSet<string> seen = [with(StringComparer.Ordinal)];

        foreach (AttributeData placeholder in placeholders)
        {
            string? path = AssetFolderRules.TextOf(placeholder, 0);
            string? normalized = AssetPaths.Normalize(path);

            string? problem = ProblemOf(placeholder, plan, type.Name, tree.Root.Path, normalized) ?? (seen.Add(normalized!) ? null : "is there twice; remove one");

            if (problem is not null)
            {
                Location location = placeholder.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken).GetLocation() ?? type.Locations[0];
                context.ReportDiagnostic(Diagnostic.Create(Descriptors.PlaceholderShape, location, PropertiesOf(path, plan, tree.Root.Path), path, problem));
                continue;
            }

            string? image = tree.ImageOf(normalized!);
            Report(context, placeholder, image is null ? Descriptors.PlaceholderWithoutFile : Descriptors.PlaceholderWithFile, image ?? path);
        }
    }

    private static ImmutableDictionary<string, string?> PropertiesOf(string? path, AssetPlan plan, string folder)
    {
        string? written = AssetPaths.Normalize(path) is null ? AssetPaths.Normalize($"{folder}/{path?.Replace('\\', '/').Trim('/')}") : null;

        return written is not null && plan.Kinds.Of(written) is { IsImage: true }
            ? ImmutableDictionary<string, string?>.Empty.Add(WrittenProperty, written)
            : [];
    }

    private static string? ProblemOf(AttributeData placeholder, AssetPlan plan, string name, string folder, string? path)
    {
        if (path is null || !AssetPaths.IsIn(path, folder))
            return $"is not in '{folder}', the folder of '{name}'; write its path from there";

        if (plan.OwnerOf(path) is { } owner && !string.Equals(owner, name, StringComparison.Ordinal))
            return $"is in the folder of '{owner}'; move it to that class";

        if (plan.Kinds.Of(path) is not { IsImage: true })
            return "is not an image that Khaos names; use a .png";

        if (plan.Kinds.NameOf(path[(path.LastIndexOf('/') + 1)..]) is null)
            return "has no letter and no digit to make a name; rename it";

        return AssetFolderRules.NumberOf(placeholder, 1) > 0 && AssetFolderRules.NumberOf(placeholder, 2) > 0 ? null : "has a size below 1; give the size the image will have";
    }

    private static void AnalyzeName(SyntaxNodeAnalysisContext context, Lazy<AssetPlan> plan, INamedTypeSymbol? library)
    {
        MemberAccessExpressionSyntax access = (MemberAccessExpressionSyntax)context.Node;
        SymbolInfo info = context.SemanticModel.GetSymbolInfo(access, context.CancellationToken);

        if (info.Symbol is not null || !info.CandidateSymbols.IsEmpty)
            return;

        ISymbol? owner = context.SemanticModel.GetSymbolInfo(access.Expression, context.CancellationToken).Symbol;

        if (owner is null)
            return;

        if (FolderOf(context, plan, library, access, owner) is not var (tree, folder))
        {
            if (IsReadFromLibrary(access, owner, library) && !plan.Value.HasClass)
                ReportMissingClass(context, access);

            return;
        }

        string root = tree.Root.Name;
        string name = access.Name.Identifier.ValueText;
        string? reason = ReasonOf(plan.Value, folder, root, name);
        string advice = reason ?? $"add it in '{DirectoryOf(folder.Path, context.Options)}', or put [PlaceholderImage] on '{root}' until it is drawn";

        ImmutableDictionary<string, string?> properties = reason is null
            ? ImmutableDictionary<string, string?>.Empty.Add(FolderProperty, folder.Path)
            : [];

        context.ReportDiagnostic(Diagnostic.Create(Descriptors.AssetWithoutFile, access.Name.GetLocation(), properties, $"{folder.FullName}.{name}", advice));
    }

    private static string DirectoryOf(string folder, AnalyzerOptions options)
    {
        if (!options.AnalyzerConfigOptionsProvider.GlobalOptions.TryGetValue(DirectoryOption, out string? directory) || Path.IsPathRooted(directory))
            return folder;

        string name = directory.Replace('\\', '/').Trim('/');

        return name.Length == 0 ? folder : $"{name}{folder[AssetPaths.Root.Length..]}";
    }

    private static void ReportMissingClass(SyntaxNodeAnalysisContext context, MemberAccessExpressionSyntax access)
    {
        ImmutableDictionary<string, string?> properties = ImmutableDictionary<string, string?>.Empty.Add(MissingClassProperty, AssetPaths.GameName);

        context.ReportDiagnostic(Diagnostic.Create(
            Descriptors.AssetWithoutFile,
            access.Name.GetLocation(),
            properties,
            $"{AssetPaths.GameName}.{access.Name.Identifier.ValueText}",
            $"no class names the files of '{AssetPaths.Root}' yet, so add '[AssetFolder(\"{AssetPaths.Root}\")] internal static partial class {AssetPaths.GameName};'"));
    }

    private static bool IsReadFromLibrary(MemberAccessExpressionSyntax access, ISymbol owner, INamedTypeSymbol? library)
        => access.Parent is not InvocationExpressionSyntax && TypeOf(owner) is { } type && SymbolEqualityComparer.Default.Equals(type, library);

    private static (AssetTree Tree, AssetFolder Folder)? FolderOf(SyntaxNodeAnalysisContext context, Lazy<AssetPlan> plan, INamedTypeSymbol? library, MemberAccessExpressionSyntax access, ISymbol owner)
    {
        INamedTypeSymbol? type = owner as INamedTypeSymbol ?? TypeOf(owner);

        if (type is null)
            return null;

        if (SymbolEqualityComparer.Default.Equals(type, library))
        {
            bool isCalled = access.Parent is InvocationExpressionSyntax;
            return !isCalled && plan.Value.TryGetGameTree(context.SemanticModel, access.SpanStart, out AssetTree? game) ? (game, game.Root) : null;
        }

        return plan.Value.TryGetTree(type.ContainingType ?? type, out AssetTree? tree) && tree.FolderOf(type) is { } folder ? (tree, folder) : null;
    }

    private static INamedTypeSymbol? TypeOf(ISymbol symbol) => symbol switch
    {
        IFieldSymbol field => field.Type,
        ILocalSymbol local => local.Type,
        IParameterSymbol parameter => parameter.Type,
        IPropertySymbol property => property.Type,
        _ => null
    } as INamedTypeSymbol;

    private static void AnalyzeHiddenName(SyntaxNodeAnalysisContext context, Lazy<AssetPlan> plan, INamedTypeSymbol? library)
    {
        MemberAccessExpressionSyntax access = (MemberAccessExpressionSyntax)context.Node;

        if (access.Expression is not IdentifierNameSyntax { Identifier.ValueText: AssetPaths.GameName } identifier || AssetScope.HasGame(context.SemanticModel, access.SpanStart, context.CancellationToken))
            return;

        SymbolInfo info = context.SemanticModel.GetSymbolInfo(identifier, context.CancellationToken);
        ISymbol? owner = info.Symbol ?? info.CandidateSymbols.FirstOrDefault();

        if (owner is not IPropertySymbol { IsStatic: false } property || !SymbolEqualityComparer.Default.Equals(property.Type, library))
            return;

        if (!plan.Value.TryGetGameTree(context.SemanticModel, access.SpanStart, out AssetTree? tree) || !tree.Root.Has(access.Name.Identifier.ValueText))
            return;

        ExpressionSyntax whole = access;

        while (whole.Parent is MemberAccessExpressionSyntax next && next.Expression == whole)
            whole = next;

        string written = $"{tree.Qualifier}{whole}";
        ImmutableDictionary<string, string?> properties = ImmutableDictionary<string, string?>.Empty.Add(WrittenProperty, written);
        context.ReportDiagnostic(Diagnostic.Create(Descriptors.AssetNameHidden, whole.GetLocation(), properties, whole.ToString(), written));
    }

    private static string? ReasonOf(AssetPlan plan, AssetFolder folder, string root, string name)
    {
        foreach (string path in plan.Files.Concat(plan.Classes.Select(static @class => $"{@class.Value.Folder}/")).Where(path => AssetPaths.IsIn(path, folder.Path)))
        {
            string rest = path[(folder.Path.Length + 1)..];
            int slash = rest.IndexOf('/');
            string part = slash < 0 ? rest : rest[..slash];

            if (!string.Equals(slash < 0 ? plan.Kinds.NameOf(part) : AssetPaths.NameOf(part), name, StringComparison.Ordinal))
                continue;

            string found = $"{folder.Path}/{part}";
            string? owner = plan.OwnerOf(found);

            return owner is null || string.Equals(owner, root, StringComparison.Ordinal)
                ? $"'{path}' is there, but no loader reads '{Path.GetExtension(path)}'; write one with [AssetLoader]"
                : $"'{found}' is in '{owner}'";
        }

        return null;
    }

    private static void AnalyzeLoad(SyntaxNodeAnalysisContext context, Lazy<AssetPlan> plan, INamedTypeSymbol? library)
    {
        InvocationExpressionSyntax call = (InvocationExpressionSyntax)context.Node;

        if (call is not { Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: LoadName }, ArgumentList.Arguments: [ArgumentSyntax argument] })
            return;

        SymbolInfo info = context.SemanticModel.GetSymbolInfo(call, context.CancellationToken);

        if (info.Symbol is not null || !info.CandidateSymbols.Any(candidate => SymbolEqualityComparer.Default.Equals(candidate.ContainingType, library)))
            return;

        if (context.SemanticModel.GetTypeInfo(argument.Expression, context.CancellationToken).Type?.SpecialType != SpecialType.System_String)
            return;

        string? path = context.SemanticModel.GetConstantValue(argument.Expression, context.CancellationToken).Value as string;
        string factory = FactoryOf(plan.Value, path);

        (string? name, string? qualifier) = AssetPaths.Normalize(path) is { } normalized ? plan.Value.FullNameOf(normalized) : default;

        ImmutableDictionary<string, string?> properties = [];
        string written = name ?? $"Asset.{factory}({argument.Expression})";

        if (name is not null || !string.Equals(factory, CustomFactory, StringComparison.Ordinal))
            properties = properties.Add(NameProperty, written).Add(QualifierProperty, qualifier ?? AssetQualifier);

        context.ReportDiagnostic(Diagnostic.Create(Descriptors.AssetLoadedByPath, argument.GetLocation(), properties, written));
    }

    private static string FactoryOf(AssetPlan plan, string? path) => path is null ? "Image" : plan.Kinds.Of(path) switch
    {
        null or { IsImage: true } => "Image",
        { IsText: true } => "Text",
        _ => CustomFactory
    };

    private static void Report(SymbolAnalysisContext context, AttributeData attribute, DiagnosticDescriptor descriptor, params string?[] arguments)
    {
        Location location = attribute.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken).GetLocation() ?? context.Symbol.Locations[0];
        context.ReportDiagnostic(Diagnostic.Create(descriptor, location, [.. arguments]));
    }
}
