// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class AssetLoaderAnalyzerTests
{
    private const string Usings = """
        using KappaDuck.Khaos.Assets;
        using System.IO;

        namespace Meadow;

        internal sealed class Pond;


        """;

    [Test]
    public async Task ValidLoaderShouldReportNothing()
    {
        AnalyzerResult result = await AnalyzerRunner<AssetLoaderAnalyzer>.RunAsync(AssetSources.Framework, AssetSources.LevelLoader);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEmpty();
    }

    [Test]
    [Arguments("internal abstract class PondLoader : IAssetLoader<Pond> { public abstract Pond Load(Stream file); }", "cannot be created; declare it without static nor abstract")]
    [Arguments("internal static class PondLoader;", "cannot be created; declare it without static nor abstract")]
    [Arguments("internal sealed class PondLoader<T> : IAssetLoader<Pond> { public Pond Load(Stream file) => new(); }", "is generic; remove its type parameters")]
    [Arguments("file sealed class PondLoader : IAssetLoader<Pond> { public Pond Load(Stream file) => new(); }", "cannot be reached by the code that Khaos writes; make it internal or public")]
    [Arguments("internal sealed class PondLoader;", "does not implement one IAssetLoader<T>; implement it for the type that a file gives")]
    [Arguments("internal sealed class PondLoader(int depth) : IAssetLoader<Pond> { public Pond Load(Stream file) => depth > 0 ? new() : null!; }", "has no public constructor without a parameter; add one")]
    [Arguments("internal sealed class PondLoader : IAssetLoader<Pond>, IAssetLoader<string> { Pond IAssetLoader<Pond>.Load(Stream file) => new(); string IAssetLoader<string>.Load(Stream file) => string.Empty; }", "does not implement one IAssetLoader<T>; implement it for the type that a file gives")]
    public async Task LoaderThatCannotBeUsedShouldReportKHAOS020(string declaration, string problem)
    {
        AnalyzerResult result = await AnalyzerRunner<AssetLoaderAnalyzer>.RunAsync(AssetSources.Framework, $"{Usings}[AssetLoader(\".pond\")]\n{declaration}");

        await result.Reported.Should().EndWith($"error KHAOS020: 'PondLoader' {problem}");
    }

    [Test]
    [Arguments("internal struct PondLoader")]
    [Arguments("internal record struct PondLoader")]
    public async Task LoaderThatIsNotAClassShouldBeLeftToTheCompiler(string declaration)
    {
        AnalyzerResult result = await AnalyzerRunner<AssetLoaderAnalyzer>.RunAsync(AssetSources.Framework, $$"""{{Usings}}[AssetLoader(".pond")] {{declaration}} : IAssetLoader<Pond> { public Pond Load(Stream file) => new(); }""");

        await result.CompilationErrors.Should().Contain("CS0592");
        await result.Ids.Should().BeEmpty();
    }

    [Test]
    [Arguments("pond")]
    [Arguments(".")]
    [Arguments("")]
    [Arguments("..pond")]
    [Arguments(".po nd")]
    [Arguments("*.pond")]
    public async Task ExtensionThatCannotBeShouldReportKHAOS020(string extension)
    {
        AnalyzerResult result = await AnalyzerRunner<AssetLoaderAnalyzer>.RunAsync(AssetSources.Framework, $$"""{{Usings}}[AssetLoader("{{extension}}")] internal sealed class PondLoader : IAssetLoader<Pond> { public Pond Load(Stream file) => new(); }""");

        await result.Reported.Should().EndWith($"error KHAOS020: 'PondLoader' reads '{extension}'; write an extension with its dot, such as '.pond'");
    }

    [Test]
    public async Task TwoLoadersForOneExtensionShouldReportKHAOS021OnTheSecond()
    {
        const string second = Usings + """
            [AssetLoader(".Pond")]
            internal sealed class PondLoader : IAssetLoader<Pond>
            {
                public Pond Load(Stream file) => new();
            }
            """;

        AnalyzerResult result = await AnalyzerRunner<AssetLoaderAnalyzer>.RunAsync(AssetSources.Framework, AssetSources.LevelLoader, second);

        await result.Reported.Should().BeEqualTo("Source2.cs(8,2): error KHAOS021: 'PondLoader' reads '.pond', as 'LevelLoader' does; keep one of the two");
    }

    [Test]
    public async Task PlaceholderForAnExtensionThatALoaderTookShouldReportKHAOS015()
    {
        const string source = Usings + """
            [AssetLoader(".png")]
            internal sealed class PondLoader : IAssetLoader<Pond>
            {
                public Pond Load(Stream file) => new();
            }

            [AssetFolder("assets")]
            [PlaceholderImage("assets/boss.png", 64, 64)]
            internal static partial class Assets;
            """;

        AnalyzerResult result = await AnalyzerRunner<AssetFolderAnalyzer>.RunAsync(new ListedFiles(), AssetSources.Framework, source);

        await result.Ids.Should().BeEqualTo("KHAOS015");
    }
}
