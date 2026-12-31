// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Analyzers.Hosting;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Benchmarks.Rules;

public class RuleBenchmarks
{
    private const string CompilerAnalyzer = "Microsoft.CodeAnalysis.Diagnostics.CSharp.CSharpCompilerDiagnosticAnalyzer";

    private static readonly DiagnosticAnalyzer _compiler = Create(typeof(CSharpCompilation).Assembly.GetType(CompilerAnalyzer, true)!);

    private static readonly DiagnosticAnalyzer[] _rules =
    [
        .. typeof(InitializedMemberSuppressor).Assembly.GetTypes()
            .Where(static type => type is { IsAbstract: false } && type.IsSubclassOf(typeof(DiagnosticAnalyzer)))
            .Select(Create)
    ];

    private RuleGame _game = null!;

    [Params(200, 2_000)]
    public int Lines { get; set; }

    public static IEnumerable<string> Rules => _rules.Select(NameOf).Order(StringComparer.Ordinal);

    [GlobalSetup]
    public void Setup() => _game = new RuleGame(Lines);

    [Benchmark(Baseline = true)]
    public Task<ImmutableArray<Diagnostic>> WithoutKhaos() => _game.TypeKeyAsync([_compiler]);

    [Benchmark]
    public Task<ImmutableArray<Diagnostic>> WithEveryRule() => _game.TypeKeyAsync([_compiler, .. _rules]);

    [Benchmark]
    [ArgumentsSource(nameof(Rules))]
    public Task<ImmutableArray<Diagnostic>> WithOneRule(string rule) => _game.TypeKeyAsync([_compiler, .. _rules.Where(other => string.Equals(NameOf(other), rule, StringComparison.Ordinal))]);

    private static DiagnosticAnalyzer Create(Type type) => (DiagnosticAnalyzer)Activator.CreateInstance(type, true)!;

    private static string NameOf(DiagnosticAnalyzer rule)
        => rule.GetType().Name.Replace("Analyzer", string.Empty, StringComparison.Ordinal).Replace("Suppressor", string.Empty, StringComparison.Ordinal);
}
