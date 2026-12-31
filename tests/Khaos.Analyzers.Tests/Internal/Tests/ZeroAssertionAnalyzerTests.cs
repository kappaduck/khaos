// Copyright (c) KappaDuck.
// Licensed under the MIT license.

extern alias InternalAnalyzers;

using InternalAnalyzers::KappaDuck.Khaos.Internal.Analyzers.Tests;

namespace KappaDuck.Khaos.Analyzers.Tests.Internal.Tests;

internal sealed class ZeroAssertionAnalyzerTests
{
    private const string Framework = """
        namespace TUnit.Assertions.Should;

        public sealed class ShouldSource<T>;

        public static class ShouldExtensions
        {
            public static ShouldSource<T> Should<T>(this T value) => new();

            public static void BeEqualTo<T>(this ShouldSource<T> source, T expected, string? because = null)
            {
            }
        }
        """;

    [Test]
    [Arguments("1.Should().BeEqualTo({|KHI301:0|});")]
    [Arguments("1f.Should().BeEqualTo({|KHI301:0f|});")]
    [Arguments("1L.Should().BeEqualTo({|KHI301:0|});")]
    public async Task ZeroShouldWarnKHI301(string body)
    {
        Markup source = Markup.Parse(TestOf(body));

        AnalyzerResult result = await RunAsync(source.Sources[0]);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Located.Should().EndWith(source.Expected.Replace("Source0", "Source1", StringComparison.Ordinal));
    }

    [Test]
    [Arguments("1.Should().BeEqualTo(2);")]
    [Arguments("((int?)1).Should().BeEqualTo(0);")]
    [Arguments("\"Kosmos\".Should().BeEqualTo(\"0\");")]
    [Arguments("1.Equals(0);")]
    [Arguments("const int silent = 0; 1.Should().BeEqualTo(silent);")]
    public async Task OtherValueOrTypeShouldReportNothing(string body)
    {
        AnalyzerResult result = await RunAsync(TestOf(body));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    private static Task<AnalyzerResult> RunAsync(string source) => AnalyzerRunner<ZeroAssertionAnalyzer>.RunAsync(Framework, source);

    private static string TestOf(string body) => $"using TUnit.Assertions.Should;\n\nnamespace Meadow;\n\npublic static class Tests\n{{\n    public static void Run() {{ {body} }}\n}}";
}
