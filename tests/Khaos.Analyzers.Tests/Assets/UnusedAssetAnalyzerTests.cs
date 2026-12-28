// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class UnusedAssetAnalyzerTests
{
    private const string Usings = """
        using KappaDuck.Khaos.Assets;

        namespace Meadow;


        """;

    [Test]
    [Arguments("_ = assets.Load(Assets.Sprites.Duck);")]
    [Arguments("_ = Assets.Sprites.Duck.Path;")]
    [Arguments("_ = nameof(Assets.Sprites.Duck);")]
    [Arguments("var sprites = Assets.Sprites; _ = sprites.Duck;")]
    [Arguments("_ = assets.Load(Asset.Image(\"assets/sprites/duck.png\"));")]
    [Arguments("_ = assets.Load(Asset.Image(@\"assets\\sprites\\duck.png\"));")]
    public async Task FileThatTheCodeUsesShouldReportNothing(string body)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/sprites/duck.png"), AssetSources.Names, AssetSources.Using(body));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task FolderUsedWholeShouldUseItsFilesEvenWhenOneOfThemIsReadToo()
    {
        ListedFiles files = new("assets/sprites/duck.png", "assets/sprites/frog.png");

        AnalyzerResult result = await RunAsync(files, AssetSources.Names, AssetSources.Using("var sprites = Assets.Sprites; _ = Assets.Sprites.Duck;"));

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    [Arguments("int n = 3; _ = assets.Load(Asset.Image($\"assets/cards/card{n}.png\"));")]
    [Arguments("int n = 3; _ = assets.Load(Asset.Image($@\"assets\\cards\\card{n}.png\"));")]
    [Arguments("int n = 3; _ = assets.Load(Asset.Image(\"assets/cards/card\" + n + \".png\"));")]
    [Arguments("int n = 3; string path = $\"assets/cards/card{n}.png\"; _ = assets.Load(Asset.Image(path));")]
    [Arguments("int n = 3; _ = assets.Load(Asset.Image(string.Format(\"assets/cards/card{0}.png\", n)));")]
    [Arguments("const string folder = \"assets/cards\"; int n = 3; _ = assets.Load(Asset.Image($\"{folder}/card{n}.png\"));")]
    [Arguments("foreach (string file in System.IO.Directory.EnumerateFiles(\"assets/cards\")) _ = assets.Load(Asset.Image(file));")]
    public async Task PathThatTheCodePutsTogetherShouldUseItsFolder(string body)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/cards/card3.png"), AssetSources.Names, AssetSources.Using(body));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task PathInAnAttributeOfTheGameShouldUseItsFile()
    {
        const string level = """
            namespace Meadow;

            internal sealed class LevelAttribute(string path) : System.Attribute
            {
                internal string Path { get; } = path;
            }

            [Level("assets/harbor.png")]
            internal sealed class Harbor;
            """;

        AnalyzerResult result = await RunAsync(new ListedFiles("assets/harbor.png"), AssetSources.Names, level);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEmpty();
    }

    [Test]
    [Arguments("_ = assets.Load(Asset.Image(\"assets/cards/king.png\"));")]
    [Arguments("int n = 3; _ = assets.Load(Asset.Image($\"assets/tiles/tile{n}.png\"));")]
    public async Task PathOfAnotherFileShouldStillWarnKHAOS023(string body)
    {
        ListedFiles files = new("assets/cards/king.png", "assets/cards/queen.png", "assets/tiles/tile3.png");

        AnalyzerResult result = await RunAsync(files, AssetSources.Names, AssetSources.Using(body));

        await result.Reported.Should().Contain("'queen.png'");
    }

    [Test]
    [Arguments("_ = Assets.Load(Assets.Sprites.Duck); _ = Assets.Load(Assets.Ball);")]
    [Arguments("object sprites = Assets.Sprites; _ = Assets.Ball;")]
    public async Task FileThatTheGameUsesShouldReportNothing(string body)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/ball.png", "assets/sprites/duck.png"), AssetSources.Game, AssetSources.Names, AssetSources.InGame(body));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task FolderGivenWholeShouldUseAllItsFiles()
    {
        ListedFiles files = new("assets/harbor/boat.png", "assets/harbor/deep/crab.png");

        AnalyzerResult result = await RunAsync(files, AssetSources.Names, AssetSources.Using("object harbor = Assets.Harbor;"));

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task FilesThatNothingUsesShouldWarnKHAOS023OnceForEachFolder()
    {
        ListedFiles files = new("assets/ball.png", "assets/sprites/crab.png", "assets/sprites/duck.png", "assets/sprites/story.txt");

        AnalyzerResult result = await RunAsync(files, AssetSources.Names, AssetSources.Using("_ = Assets.Sprites.Duck;"));

        await result.Reported.Should().BeEqualTo(string.Join(
            Environment.NewLine,
            "Source1.cs(6,31): warning KHAOS023: nothing uses these files of 'assets': 'ball.png'; remove them, or keep them with [KeepAsset]",
            "Source1.cs(6,31): warning KHAOS023: nothing uses these files of 'assets/sprites': 'crab.png', 'story.txt'; remove them, or keep them with [KeepAsset]"));
    }

    [Test]
    public async Task ManyFilesShouldBeCountedPastTheFifth()
    {
        ListedFiles files = new([.. Enumerable.Range(1, 9).Select(static number => $"assets/tile{number}.png")]);

        AnalyzerResult result = await RunAsync(files, AssetSources.Names);

        await result.Reported.Should().Contain("'tile1.png', 'tile2.png', 'tile3.png', 'tile4.png', 'tile5.png' and 4 more;");
    }

    [Test]
    [Arguments("assets/pack")]
    [Arguments("assets/pack/")]
    [Arguments("assets/pack/tree.png")]
    [Arguments("assets")]
    public async Task KeptFileShouldReportNothing(string path)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/pack/tree.png"), $"{Usings}[AssetFolder(\"assets\")]\n[KeepAsset(\"{path}\")]\ninternal static partial class Assets;");

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task PublicClassShouldReportNothingSinceAnotherProjectCanUseIt()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/ball.png"), $"{Usings}[AssetFolder(\"assets\")]\npublic static partial class Assets;");

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task PlaceholderAndFileWithoutANameShouldReportNothing()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/quack.ogg"), $"{Usings}[AssetFolder(\"assets\")]\n[PlaceholderImage(\"assets/boss.png\", 64, 64)]\ninternal static partial class Assets;");

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task EditOfAnotherFileShouldNotReadTheListOfTheFiles()
    {
        ListedFiles files = new("assets/ball.png");
        string[] sources = [AssetSources.Framework, AssetSources.Names, AssetSources.Using("_ = assets.Load(Assets.Ball); _ = \"assets/ball.png\";")];
        GeneratorResult generated = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles("assets/ball.png"), sources);

        await AnalyzerRunner<UnusedAssetAnalyzer>.RunOnFileAsync(files, "Source2.cs", TestCompilation.Create([.. sources, .. generated.GeneratedFiles.Values]));

        await files.WasRead.Should().BeFalse();
    }

    private static Task<AnalyzerResult> RunAsync(ListedFiles files, params ReadOnlySpan<string> sources)
    {
        GeneratorResult generated = GeneratorRunner<AssetFolderGenerator>.Run(files, [AssetSources.Framework, .. sources]);

        return AnalyzerRunner<UnusedAssetAnalyzer>.RunAsync(files, [AssetSources.Framework, .. sources, .. generated.GeneratedFiles.Values]);
    }
}
