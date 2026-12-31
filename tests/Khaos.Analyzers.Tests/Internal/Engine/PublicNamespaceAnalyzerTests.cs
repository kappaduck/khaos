// Copyright (c) KappaDuck.
// Licensed under the MIT license.

extern alias InternalAnalyzers;

using InternalAnalyzers::KappaDuck.Khaos.Internal.Analyzers.Engine;

namespace KappaDuck.Khaos.Analyzers.Tests.Internal.Engine;

internal sealed class PublicNamespaceAnalyzerTests
{
    [Test]
    public async Task PublicTypeOfAnInternalNamespaceShouldReportKHI201()
    {
        AnalyzerResult result = await AnalyzerRunner<PublicNamespaceAnalyzer>.RunAsync("""
            namespace KappaDuck.Khaos.Graphics.Rendering;

            public sealed class Texture;
            """);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source0.cs(3,21): error KHI201: 'Texture' is public in 'KappaDuck.Khaos.Graphics.Rendering', which is not a public namespace; make it internal, or move it to one that docs/api/index.md lists");
    }

    [Test]
    [Arguments("KappaDuck.Khaos", "public sealed class Texture;")]
    [Arguments("KappaDuck.Khaos.Graphics", "public sealed class Texture;")]
    [Arguments("KappaDuck.Khaos.Graphics.Rendering", "internal sealed class Renderer { public sealed class Frame; }")]
    public async Task PublicTypeOfAPublicNamespaceOrInternalOneShouldReportNothing(string name, string type)
    {
        AnalyzerResult result = await AnalyzerRunner<PublicNamespaceAnalyzer>.RunAsync($"namespace {name};\n\n{type}");

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }
}
