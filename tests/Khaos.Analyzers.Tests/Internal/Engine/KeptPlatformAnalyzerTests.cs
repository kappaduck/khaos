// Copyright (c) KappaDuck.
// Licensed under the MIT license.

extern alias InternalAnalyzers;

using InternalAnalyzers::KappaDuck.Khaos.Internal.Analyzers.Engine;

namespace KappaDuck.Khaos.Analyzers.Tests.Internal.Engine;

internal sealed class KeptPlatformAnalyzerTests
{
    [Test]
    public async Task AnswerInAFieldShouldReportKHI202()
    {
        AnalyzerResult result = await RunAsync("private static readonly bool _browser = System.OperatingSystem.IsBrowser();");

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source0.cs(5,45): error KHI202: '_browser' keeps the answer of OperatingSystem.IsBrowser; ask in place, or in an expression-bodied property");
    }

    [Test]
    [Arguments("internal static bool Desktop { get; } = !System.OperatingSystem.IsBrowser();")]
    [Arguments("private static readonly bool _desktop = System.Environment.HasShutdownStarted || System.OperatingSystem.IsWindows();")]
    [Arguments("private bool _browser; internal void Start() => _browser = System.OperatingSystem.IsBrowser();")]
    public async Task AnswerKeptInAnyFormShouldReportKHI202(string member)
    {
        AnalyzerResult result = await RunAsync(member);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEqualTo("KHI202");
    }

    [Test]
    [Arguments("internal static bool Browser => System.OperatingSystem.IsBrowser();")]
    [Arguments("internal static string Name { get; } = System.OperatingSystem.IsBrowser() ? \"page\" : \"window\";")]
    [Arguments("internal static int Read() { bool browser = System.OperatingSystem.IsBrowser(); return browser ? 1 : 2; }")]
    [Arguments("private static readonly bool _console = System.Console.IsInputRedirected;")]
    public async Task QuestionAskedInPlaceShouldReportNothing(string member)
    {
        AnalyzerResult result = await RunAsync(member);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    private static Task<AnalyzerResult> RunAsync(string member) => AnalyzerRunner<KeptPlatformAnalyzer>.RunAsync($"namespace KappaDuck.Khaos;\n\ninternal sealed class Page\n{{\n    {member}\n}}");
}
