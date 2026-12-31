// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace KappaDuck.Khaos.Analyzers.Tests.Helpers;

internal static class CodeFixRunner<TAnalyzer, TCodeFix>
    where TAnalyzer : DiagnosticAnalyzer, new()
    where TCodeFix : CodeFixProvider, new()
{
    internal static async Task<CodeFixResult> RunAsync(ListedFiles files, string id, params string[] sources)
    {
        using AdhocWorkspace workspace = new();
        Project project = CreateProject(workspace, sources);

        CSharpCompilation compilation = (CSharpCompilation)(await project.GetCompilationAsync())!;
        AnalyzerResult analyzed = await AnalyzerRunner<TAnalyzer>.RunAsync(files, compilation);

        return await RegisterAsync(project, analyzed, id);
    }

    internal static async Task<CodeFixResult> RunOnGameAsync(string id, params string[] sources)
    {
        using AdhocWorkspace workspace = new();
        Project project = CreateProject(workspace, KhaosFramework.Compile(sources), sources);

        CSharpCompilation compilation = (CSharpCompilation)(await project.GetCompilationAsync())!;
        AnalyzerResult analyzed = await AnalyzerRunner<TAnalyzer>.RunAsync(compilation);

        return await RegisterAsync(project, analyzed, id);
    }

    internal static async Task<CodeFixResult> RunOnAllAsync(ListedFiles files, string id, string source, params string[] sources)
    {
        using AdhocWorkspace workspace = new();
        Project project = CreateProject(workspace, sources);

        CSharpCompilation compilation = (CSharpCompilation)(await project.GetCompilationAsync())!;
        AnalyzerResult analyzed = await AnalyzerRunner<TAnalyzer>.RunAsync(files, compilation);

        Document document = project.Documents.Single(document => string.Equals(document.Name, source, StringComparison.Ordinal));
        Diagnostic[] diagnostics = [.. analyzed.Diagnostics.Where(diagnostic => string.Equals(diagnostic.Id, id, StringComparison.Ordinal))];
        List<CodeAction> actions = [];

        TCodeFix fix = CreateFixFor(id);
        await fix.RegisterCodeFixesAsync(new CodeFixContext(document, diagnostics[0], (action, _) => actions.Add(action), CancellationToken.None));

        FixAllContext context = new(document, fix, FixAllScope.Document, actions[0].EquivalenceKey, [id], new KnownDiagnostics(diagnostics), CancellationToken.None);
        CodeAction all = (await fix.GetFixAllProvider()!.GetFixAsync(context))!;

        return new CodeFixResult(project, [all]);
    }

    private static async Task<CodeFixResult> RegisterAsync(Project project, AnalyzerResult analyzed, string id)
    {
        Diagnostic diagnostic = analyzed.Diagnostics.First(diagnostic => string.Equals(diagnostic.Id, id, StringComparison.Ordinal));
        Document document = project.GetDocument(diagnostic.Location.SourceTree)!;
        List<CodeAction> actions = [];

        TCodeFix fix = CreateFixFor(id);
        await fix.RegisterCodeFixesAsync(new CodeFixContext(document, diagnostic, (action, _) => actions.Add(action), CancellationToken.None));

        return new CodeFixResult(project, [.. actions]);
    }

    private static TCodeFix CreateFixFor(string id)
    {
        TCodeFix fix = new();

        return fix.FixableDiagnosticIds.Contains(id)
            ? fix
            : throw new InvalidOperationException($"An editor never offers {typeof(TCodeFix).Name} for {id}, since its {nameof(CodeFixProvider.FixableDiagnosticIds)} does not list it.");
    }

    private static Project CreateProject(AdhocWorkspace workspace, string[] sources) => CreateProject(workspace, TestCompilation.Create(sources), sources);

    private static Project CreateProject(AdhocWorkspace workspace, CSharpCompilation compilation, string[] sources)
    {
        Project project = workspace.AddProject("Meadow", LanguageNames.CSharp)
            .WithParseOptions(compilation.SyntaxTrees[0].Options)
            .WithCompilationOptions(compilation.Options)
            .WithMetadataReferences(compilation.References);

        for (int i = 0; i < sources.Length; i++)
            project = project.AddDocument(TestCompilation.FileName(i), sources[i], filePath: TestCompilation.FileName(i)).Project;

        return project;
    }

    private sealed class KnownDiagnostics(IEnumerable<Diagnostic> diagnostics) : FixAllContext.DiagnosticProvider
    {
        public override Task<IEnumerable<Diagnostic>> GetAllDiagnosticsAsync(Project project, CancellationToken cancellationToken) => Task.FromResult(diagnostics);

        public override Task<IEnumerable<Diagnostic>> GetDocumentDiagnosticsAsync(Document document, CancellationToken cancellationToken) => Task.FromResult(diagnostics);

        public override Task<IEnumerable<Diagnostic>> GetProjectDiagnosticsAsync(Project project, CancellationToken cancellationToken) => Task.FromResult<IEnumerable<Diagnostic>>([]);
    }
}
