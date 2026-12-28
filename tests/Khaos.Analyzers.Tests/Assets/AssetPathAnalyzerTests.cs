// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class AssetPathAnalyzerTests
{
    private const string Placeholder = """
        using KappaDuck.Khaos.Assets;

        namespace Meadow;

        [AssetFolder("assets")]
        [PlaceholderImage("assets/boss.png", 64, 64)]
        internal static partial class Assets;
        """;

    [Test]
    [Arguments("Asset.Image(\"assets/sprites/duck.png\")", "assets/sprites/duck.png", "Assets.Sprites.Duck")]
    [Arguments("Asset.Image(@\"assets\\sprites\\duck.png\")", "assets/sprites/duck.png", "Assets.Sprites.Duck")]
    [Arguments("Asset.Image(\"assets/sprites/\" + \"duck.png\")", "assets/sprites/duck.png", "Assets.Sprites.Duck")]
    [Arguments("Asset.Text(path: \"assets/story.txt\")", "assets/story.txt", "Assets.Story")]
    [Arguments("Asset.Custom<Level, LevelLoader>(\"assets/harbor.pond\")", "assets/harbor.pond", "Assets.Harbor")]
    public async Task PathOfAFileWithANameShouldReportKHAOS024(string code, string path, string name)
    {
        ListedFiles files = new("assets/harbor.pond", "assets/sprites/duck.png", "assets/story.txt");

        AnalyzerResult result = await RunAsync(files, AssetSources.Names, AssetSources.LevelLoader, AssetSources.Using($"_ = {code};"));

        await result.Reported.Should().EndWith($"info KHAOS024: '{path}' has a name that the compiler checks; use '{name}'");
        await result.Diagnostics.Length.Should().BeEqualTo(1);
    }

    [Test]
    public async Task PathInAFieldOfAGameShouldReportKHAOS024WithANameInReach()
    {
        ListedFiles files = new("assets/duck.png");

        AnalyzerResult result = await RunAsync(files, AssetSources.Game, AssetSources.Names, AssetSources.InGame(string.Empty, "private static readonly Asset<Texture> Duck = Asset.Image(\"assets/duck.png\");"));

        await result.Reported.Should().EndWith("use 'Meadow.Assets.Duck'");
    }

    [Test]
    [Arguments("Asset.Image(\"assets/duk.png\")", "assets/duk.png", "add it, or correct its path")]
    [Arguments("Asset.Text(\"assets/levels/harbor.txt\")", "assets/levels/harbor.txt", "add it, or correct its path")]
    [Arguments("Asset.Image(\"assets/Duck.png\")", "assets/Duck.png", "'assets/duck.png' is there, with other upper and lower case")]
    public async Task PathWithoutAFileShouldWarnKHAOS025(string code, string path, string advice)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/duck.png"), AssetSources.Names, AssetSources.Using($"_ = {code};"));

        await result.Reported.Should().EndWith($"warning KHAOS025: there is no file '{path}'; {advice}");
        await result.Diagnostics.Length.Should().BeEqualTo(1);
    }

    [Test]
    public async Task PathOfAPlaceholderShouldWarnKHAOS025WithItsName()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/duck.png"), Placeholder, AssetSources.Using("_ = Asset.Image(\"assets/boss.png\");"));

        await result.Reported.Should().EndWith("warning KHAOS025: there is no file 'assets/boss.png'; use 'Assets.Boss', which shows a magenta checker until it is drawn");
    }

    [Test]
    public async Task PathWithoutAFileShouldWarnKHAOS025WithoutAClassToo()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/duck.png"), AssetSources.Using("_ = Asset.Image(\"assets/duk.png\");"));

        await result.Ids.Should().BeEqualTo("KHAOS025");
    }

    [Test]
    [Arguments("int n = 3; _ = Asset.Image($\"assets/duck{n}.png\");")]
    [Arguments("string file = assets.ToString()!; _ = Asset.Image(file);")]
    [Arguments("_ = Asset.Image(\"stickers/cat.png\");")]
    [Arguments("_ = Asset.Image(\"assets/../duck.png\");")]
    [Arguments("_ = Asset.Image(\"assets/cat.gif\");")]
    [Arguments("_ = Asset.Image(\"assets/★.png\");")]
    [Arguments("_ = Asset.Image(\"assets/harbor.pond\");")]
    [Arguments("_ = Asset.PlaceholderImage(\"assets/boss.png\", 64, 64);")]
    [Arguments("_ = assets.Load(Assets.Duck);")]
    public async Task OtherPathShouldReportNothing(string body)
    {
        ListedFiles files = new("assets/cat.gif", "assets/duck.png", "assets/harbor.pond", "assets/★.png");

        AnalyzerResult result = await RunAsync(files, AssetSources.Names, AssetSources.LevelLoader, AssetSources.Using(body));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task PathOfAFileWithoutAClassShouldReportNothing()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/duck.png"), AssetSources.Using("_ = Asset.Image(\"assets/duck.png\");"));

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task PathInAProjectWithoutAssetsShouldReportNothing()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles(), AssetSources.Using("_ = Asset.Image(\"assets/duck.png\");"));

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task PathThatALoaderOfTheGameTookShouldReportNothing()
    {
        const string loader = """
            using KappaDuck.Khaos.Assets;
            using System.IO;

            namespace Meadow;

            internal sealed class Heights;

            [AssetLoader(".height.png")]
            internal sealed class HeightsLoader : IAssetLoader<Heights>
            {
                public Heights Load(Stream file) => new();
            }
            """;

        AnalyzerResult result = await RunAsync(new ListedFiles("assets/hills.height.png"), AssetSources.Names, loader, AssetSources.Using("_ = Asset.Image(\"assets/hills.height.png\");"));

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task EditOfAFileWithoutAPathShouldNotReadTheListOfTheFiles()
    {
        ListedFiles files = new("assets/ball.png");
        string[] sources = [AssetSources.Framework, AssetSources.Names, AssetSources.Using("_ = assets.Load(Assets.Ball);")];
        GeneratorResult generated = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles("assets/ball.png"), sources);

        await AnalyzerRunner<AssetPathAnalyzer>.RunOnFileAsync(files, "Source2.cs", TestCompilation.Create([.. sources, .. generated.GeneratedFiles.Values]));

        await files.WasRead.Should().BeFalse();
    }

    private static Task<AnalyzerResult> RunAsync(ListedFiles files, params ReadOnlySpan<string> sources)
    {
        GeneratorResult generated = GeneratorRunner<AssetFolderGenerator>.Run(files, [AssetSources.Framework, .. sources]);

        return AnalyzerRunner<AssetPathAnalyzer>.RunAsync(files, [AssetSources.Framework, .. sources, .. generated.GeneratedFiles.Values]);
    }
}
