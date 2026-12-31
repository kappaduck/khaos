// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Analyzers.Assets;
using KappaDuck.Khaos.CodeFixes.Assets;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Benchmarks.Assets;

public class AssetBenchmarks
{
    private Compilation _edited = null!;
    private SyntaxTree _editedUsage = null!;
    private AssetGame _game = null!;
    private Diagnostic _missing = null!;
    private Document _missingDocument = null!;
    private SyntaxTree _missingUsage = null!;

    [BenchmarkCancellation]
    public CancellationToken Cancellation { get; set; }

    [Params(1_000, 10_000)]
    public int Images { get; set; }

    [GlobalSetup]
    public async Task Setup()
    {
        _game = new AssetGame(Images);

        _editedUsage = AssetGame.Edit(_game.Usage, "void Use(", "void Used(");
        _missingUsage = AssetGame.Edit(_game.Usage, ".Image0)", ".Im)");

        _edited = _game.Written.ReplaceSyntaxTree(_game.Usage, _editedUsage);
        (_missingDocument, _missing) = await _game.OpenWithMissingNameAsync(new AdhocWorkspace());
    }

    [Benchmark]
    public object GenerateAfterKey() => _game.Driver.RunGenerators(_edited);

    [Benchmark]
    public object GenerateAfterNewImage() => _game.Driver.ReplaceAdditionalText(_game.Files, _game.FilesWithNewImage).RunGenerators(_game.Written);

    [Benchmark]
    public Task<ImmutableArray<Diagnostic>> TypeCodeWithoutKhaos() => TypeCode(new BindingAnalyzer());

    [Benchmark]
    public Task<ImmutableArray<Diagnostic>> TypeCodeWithAssetFolder() => TypeCode(new AssetFolderAnalyzer());

    [Benchmark]
    public Task<ImmutableArray<Diagnostic>> TypeCodeWithAssetLoader() => TypeCode(new AssetLoaderAnalyzer());

    [Benchmark]
    public Task<ImmutableArray<Diagnostic>> TypeCodeWithAssetPath() => TypeCode(new AssetPathAnalyzer());

    [Benchmark]
    public Task<ImmutableArray<Diagnostic>> TypeCodeWithUnusedAsset() => TypeCode(new UnusedAssetAnalyzer());

    [Benchmark]
    public Task<ImmutableArray<Diagnostic>> TypeNameWithoutKhaos() => _game.AnalyzeAsync(new BindingAnalyzer(), _game.Usage, _missingUsage);

    [Benchmark]
    public Task<ImmutableArray<Diagnostic>> TypeNameWithAssetFolder() => _game.AnalyzeAsync(new AssetFolderAnalyzer(), _game.Usage, _missingUsage);

    [Benchmark]
    public Task<ImmutableArray<Diagnostic>> OpenClassWithoutKhaos() => _game.AnalyzeAsync(new BindingAnalyzer(), _game.Names, _game.Names);

    [Benchmark]
    public Task<ImmutableArray<Diagnostic>> OpenClassWithAssetFolder() => _game.AnalyzeAsync(new AssetFolderAnalyzer(), _game.Names, _game.Names);

    [Benchmark]
    public async Task<object> ProposeRenamedFile()
    {
        List<CodeAction> actions = [];
        CodeFixContext context = new(_missingDocument, _missing, (action, _) => actions.Add(action), Cancellation);

        await new RenamedAssetCodeFix().RegisterCodeFixesAsync(context);
        return actions;
    }

    private Task<ImmutableArray<Diagnostic>> TypeCode(DiagnosticAnalyzer analyzer) => _game.AnalyzeAsync(analyzer, _game.Usage, _editedUsage);
}
