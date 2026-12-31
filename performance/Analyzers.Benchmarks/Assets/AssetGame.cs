// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;
using KappaDuck.Khaos.Analyzers.Tests.Fixtures;
using KappaDuck.Khaos.Analyzers.Tests.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Benchmarks.Assets;

internal sealed class AssetGame
{
    private const int ImagesPerFolder = 100;
    private const int LoadsPerFile = 20;
    private const int SourceFiles = 200;

    private readonly int _images;

    internal AssetGame(int images)
    {
        _images = images;

        string[] paths = [.. Enumerable.Range(0, images).Select(static image => $"assets/folder{image / ImagesPerFolder}/image-{image}.png")];
        string[] sources = [AssetSources.Framework, AssetSources.Names, .. Enumerable.Range(0, SourceFiles).Select(SourceOf)];

        Files = new ListedFiles(paths);
        FilesWithNewImage = new ListedFiles([.. paths, "assets/new.png"]);
        Written = TestCompilation.Create(sources);

        Driver = CSharpGeneratorDriver
            .Create([new AssetFolderGenerator().AsSourceGenerator()], [Files], Parsing.Preview, new AnalyzerOptionsProvider(ListedFiles.Options))
            .RunGeneratorsAndUpdateCompilation(Written, out Compilation compiled, out _);

        Compiled = compiled;

        if (compiled.GetDiagnostics().FirstOrDefault(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error) is { } error)
            throw new InvalidOperationException($"The game does not compile: {error}");
    }

    internal Compilation Compiled { get; }

    internal GeneratorDriver Driver { get; }

    internal ListedFiles Files { get; }

    internal ListedFiles FilesWithNewImage { get; }

    internal SyntaxTree Names => Written.SyntaxTrees[1];

    internal SyntaxTree Usage => Written.SyntaxTrees[2];

    internal CSharpCompilation Written { get; }

    internal static SyntaxTree Edit(SyntaxTree tree, string text, string edited)
        => tree.WithChangedText(SourceText.From(tree.ToString().Replace(text, edited, StringComparison.Ordinal)));

    internal async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(DiagnosticAnalyzer analyzer, SyntaxTree tree, SyntaxTree edited)
    {
        SyntaxTree copy = edited.WithRootAndOptions(await edited.GetRootAsync(), edited.Options);
        Compilation compilation = Compiled.ReplaceSyntaxTree(tree, copy);
        AnalyzerOptions options = new([Files], new AnalyzerOptionsProvider(ListedFiles.Options));

        return await compilation.WithAnalyzers([analyzer], options)
            .GetAnalyzerSemanticDiagnosticsAsync(compilation.GetSemanticModel(copy), null, CancellationToken.None);
    }

    internal async Task<(Document Document, Diagnostic Missing)> OpenWithMissingNameAsync(Workspace workspace)
    {
        const string friend = "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"Meadow\")]";

        Project names = Add(workspace.CurrentSolution, "Meadow.Names", [AssetSources.Framework, AssetSources.Names, Compiled.SyntaxTrees.Last().ToString(), friend]);
        Project game = Add(names.Solution, "Meadow", Written.SyntaxTrees.Skip(2).Select(static tree => tree.ToString())).AddProjectReference(new ProjectReference(names.Id));

        Document document = game.AddDocument("Missing.cs", AssetSources.Using("_ = assets.Load(Assets.Folder0.Imagee0);"), filePath: "Missing.cs");
        SyntaxNode root = (await document.GetSyntaxRootAsync())!;
        MemberAccessExpressionSyntax access = root.DescendantNodes().OfType<MemberAccessExpressionSyntax>().Single(static access => string.Equals(access.Name.Identifier.ValueText, "Imagee0", StringComparison.Ordinal));
        DiagnosticDescriptor rule = new AssetFolderAnalyzer().SupportedDiagnostics.Single(static rule => string.Equals(rule.Id, "KHAOS402", StringComparison.Ordinal));

        _ = await document.Project.GetCompilationAsync();

        return (document, Diagnostic.Create(rule, access.Name.GetLocation(), access.ToString(), string.Empty));
    }

    private Project Add(Solution solution, string name, IEnumerable<string> sources)
    {
        Project project = solution.AddProject(name, name, LanguageNames.CSharp)
            .WithParseOptions(Parsing.Preview)
            .WithCompilationOptions(Written.Options)
            .WithMetadataReferences(Written.References);

        foreach ((int index, string source) in sources.Index())
            project = project.AddDocument($"Source{index}.cs", source, filePath: $"{name}/Source{index}.cs").Project;

        return project;
    }

    private string SourceOf(int file)
    {
        IEnumerable<int> images = Enumerable.Range(file * LoadsPerFile, LoadsPerFile).Select(image => image % _images);
        return AssetSources.Using(string.Join('\n', images.Select(static image => $"_ = assets.Load(Assets.Folder{image / ImagesPerFolder}.Image{image});"))).Replace("class Usage", $"class Usage{file}", StringComparison.Ordinal);
    }
}
