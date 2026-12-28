// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class AssetFolderGeneratorTests
{
    private const string ClassesTracking = "AssetClasses";
    private const string FilesTracking = "AssetFiles";
    private const string LoadersTracking = "AssetLoaders";
    private const string HintName = "Meadow.Assets.Assets.g.cs";
    private const string SourcesTracking = "AssetSources";

    [Test]
    public async Task RunShouldNameEachFileFromItsPlaceInTheFolder()
    {
        ListedFiles files = new("assets/ball.png", "assets/sprites/duck.png", "assets/sprites/bosses/crab.png");
        string usage = AssetSources.Using("Texture[] all = [assets.Load(Assets.Ball), assets.Load(Assets.Sprites.Duck), assets.Load(Assets.Sprites.Bosses.Crab)];");

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(files, AssetSources.Framework, AssetSources.Names, usage);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    [Arguments("water-lily.png", "WaterLily")]
    [Arguments("water_lily.png", "WaterLily")]
    [Arguments("water lily.png", "WaterLily")]
    [Arguments("water.lily.png", "WaterLily")]
    [Arguments("waterLily.png", "WaterLily")]
    [Arguments("HUD.png", "HUD")]
    [Arguments("boss_2.png", "Boss2")]
    [Arguments("1up.png", "_1up")]
    [Arguments("class.png", "Class")]
    [Arguments("été.png", "Été")]
    [Arguments("e\u0301te\u0301.png", "Été")]
    [Arguments("BALL.PNG", "BALL")]
    public async Task RunShouldMakeANameFromTheLettersAndTheDigits(string file, string name)
    {
        ListedFiles files = new($"assets/{file}");
        string usage = AssetSources.Using($"_ = assets.Load(Assets.{name});");

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(files, AssetSources.Framework, AssetSources.Names, usage);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    [Arguments("assets/★.png")]
    [Arguments("assets/★/ball.png")]
    [Arguments("assets/quack.ogg")]
    [Arguments("assets/cat.gif")]
    [Arguments("assets/readme")]
    [Arguments("other/ball.png")]
    [Arguments("assets2/ball.png")]
    public async Task RunShouldGiveNoNameToTheOtherFiles(string file)
    {
        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles(file), AssetSources.Framework, AssetSources.Names);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Source(HintName).Should().NotContain("public");
    }

    [Test]
    [Arguments("jpg")]
    [Arguments("jpeg")]
    [Arguments("webp")]
    [Arguments("qoi")]
    [Arguments("bmp")]
    [Arguments("tga")]
    [Arguments("svg")]
    public async Task RunShouldNameEveryKindOfImage(string extension)
    {
        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles($"assets/ball.{extension}"), AssetSources.Framework, AssetSources.Names);

        await result.Source(HintName).Should().Contain($"Ball => global::KappaDuck.Khaos.Assets.Asset.Image(\"assets/ball.{extension}\");");
    }

    [Test]
    [Arguments("txt")]
    [Arguments("csv")]
    public async Task RunShouldNameATextFile(string extension)
    {
        string usage = AssetSources.Using("string text = assets.Load(Assets.Story);");

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles($"assets/story.{extension}"), AssetSources.Framework, AssetSources.Names, usage);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldGiveTheTypeOfTheLoaderToItsFiles()
    {
        ListedFiles files = new("assets/levels/harbor.pond", "assets/levels/deep-cave.LEVEL.json");
        string usage = AssetSources.Using("Level[] levels = [assets.Load(Assets.Levels.Harbor), assets.Load(Assets.Levels.DeepCave)];");

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(files, AssetSources.Framework, AssetSources.Names, AssetSources.LevelLoader, usage);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldGiveTheTypeOfALoaderWrittenAsARecord()
    {
        const string loader = """
            using KappaDuck.Khaos.Assets;
            using System.IO;

            namespace Meadow;

            internal sealed class Pond;

            [AssetLoader(".pond")]
            internal sealed record PondLoader : IAssetLoader<Pond>
            {
                public Pond Load(Stream file) => new();
            }
            """;

        string usage = AssetSources.Using("Pond pond = assets.Load(Assets.Harbor);");

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles("assets/harbor.pond"), AssetSources.Framework, AssetSources.Names, loader, usage);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldGiveAFileToTheLongestExtension()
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

        ListedFiles files = new("assets/ball.png", "assets/hills.height.png");
        string usage = AssetSources.Using("Texture ball = assets.Load(Assets.Ball); Heights hills = assets.Load(Assets.Hills);");

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(files, AssetSources.Framework, AssetSources.Names, loader, usage);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldLetALoaderTakeAnExtensionOfKhaos()
    {
        const string loader = """
            using KappaDuck.Khaos.Assets;
            using System.IO;

            namespace Meadow;

            [AssetLoader(".png")]
            internal sealed class PixelsLoader : IAssetLoader<byte[]>
            {
                public byte[] Load(Stream file) => [];
            }
            """;

        string usage = AssetSources.Using("byte[] pixels = assets.Load(Assets.Ball);");

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles("assets/ball.png"), AssetSources.Framework, AssetSources.Names, loader, usage);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldCompileForAPublicClassAndAnInternalType()
    {
        const string names = """
            using KappaDuck.Khaos.Assets;

            namespace Meadow;

            [AssetFolder("assets")]
            public static partial class Assets;
            """;

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles("assets/ball.png", "assets/levels/harbor.pond"), AssetSources.Framework, names, AssetSources.LevelLoader);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Source(HintName).Should().Contain("internal global::KappaDuck.Khaos.Assets.Asset<global::Meadow.Level> Harbor");
    }

    [Test]
    public async Task NewLoaderExtensionShouldRecomputeTheLoaders()
    {
        string[] sources = [AssetSources.Framework, AssetSources.Names, AssetSources.LevelLoader];
        string[] edited = [AssetSources.Framework, AssetSources.Names, AssetSources.LevelLoader.Replace(".pond", ".lake", StringComparison.Ordinal)];

        string failures = IncrementalChecks.Edit<AssetFolderGenerator>(sources, edited, [ClassesTracking], [LoadersTracking]);

        await failures.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldNameAFileLikeItsFolder()
    {
        ListedFiles files = new("assets/duck/duck.png", "assets/sprites/sprites/ball.png");
        string usage = AssetSources.Using("Texture[] all = [assets.Load(Assets.Duck.Duck), assets.Load(Assets.Sprites.Sprites.Ball)];");

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(files, AssetSources.Framework, AssetSources.Names, usage);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    [Arguments("Assets")]
    [Arguments("Pictures")]
    public async Task RunShouldNameAFileLikeAMemberOfEveryObjectWithoutAWarning(string name)
    {
        string[] members = ["equals", "getHashCode", "getType", "memberwiseClone", "referenceEquals", "toString", "finalize"];
        ListedFiles files = new([.. members.SelectMany(static member => (string[])[$"assets/{member}.png", $"assets/sprites/{member}.png"])]);

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(files, AssetSources.Framework, AssetSources.Names.Replace("class Assets", $"class {name}", StringComparison.Ordinal));

        await string.Join(Environment.NewLine, result.CompilationDiagnostics).Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldGiveTheNamesToTheAssetsOfTheGame()
    {
        ListedFiles files = new("assets/ball.png", "assets/sprites/duck.png", "assets/sprites/bosses/crab.png");
        string game = AssetSources.InGame("Texture[] all = [Assets.Load(Assets.Ball), Assets.Load(Assets.Sprites.Duck), Assets.Load(Assets.Sprites.Bosses.Crab)];");

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(files, AssetSources.Framework, AssetSources.Game, AssetSources.Names, game);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldGiveTheNamesToAnyAssetLibrary()
    {
        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles("assets/ball.png"), AssetSources.Framework, AssetSources.Names, AssetSources.Using("_ = assets.Load(assets.Ball);"));

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldGiveTheNamesOfAnotherClassToItselfOnly()
    {
        const string pictures = """
            using KappaDuck.Khaos.Assets;

            namespace Meadow;

            [AssetFolder("assets")]
            internal static partial class Pictures;
            """;

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles("assets/ball.png"), AssetSources.Framework, AssetSources.Game, pictures, AssetSources.InGame("_ = Assets.Load(Pictures.Ball);"));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Source("Meadow.Pictures.Assets.g.cs").Should().NotContain("extension");
    }

    [Test]
    [Arguments("load.png")]
    [Arguments("loadAsync/ball.png")]
    [Arguments("equals.png")]
    [Arguments("to-string.png")]
    public async Task RunShouldGiveNoNameThatTheAssetsOfTheGameAlreadyHave(string file)
    {
        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles($"assets/{file}"), AssetSources.Framework, AssetSources.Names);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Source(HintName).Should().NotContain("public");
    }

    [Test]
    public async Task RunShouldGiveAFileToTheClassWithTheClosestFolder()
    {
        const string sounds = """
            using KappaDuck.Khaos.Assets;

            namespace Meadow;

            [AssetFolder("assets/sprites")]
            internal static partial class Sprites;
            """;

        ListedFiles files = new("assets/ball.png", "assets/sprites/duck.png");

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(files, AssetSources.Framework, AssetSources.Names, sounds);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Source(HintName).Should().Contain("assets/ball.png");
        await result.Source(HintName).Should().NotContain("duck");
        await result.Source("Meadow.Sprites.Assets.g.cs").Should().Contain("assets/sprites/duck.png");
    }

    [Test]
    public async Task RunShouldNameAPlaceholderWithItsSize()
    {
        const string names = """
            using KappaDuck.Khaos.Assets;

            namespace Meadow;

            [AssetFolder("assets")]
            [PlaceholderImage("assets/sprites/boss.png", 64, 48)]
            internal static partial class Assets;
            """;

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles(), AssetSources.Framework, names, AssetSources.Using("_ = assets.Load(Assets.Sprites.Boss);"));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Source(HintName).Should().Contain("Asset.PlaceholderImage(\"assets/sprites/boss.png\", 64, 48);");
    }

    [Test]
    public async Task RunShouldNameTheImageOnceThePlaceholderHasItsFile()
    {
        const string names = """
            using KappaDuck.Khaos.Assets;

            namespace Meadow;

            [AssetFolder("assets")]
            [PlaceholderImage("assets/boss.png", 64, 64)]
            internal static partial class Assets;
            """;

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles("assets/boss.png"), AssetSources.Framework, names);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Source(HintName).Should().Contain("Asset.Image(\"assets/boss.png\");");
    }

    [Test]
    [Arguments("assets/sprites/big-crab.jpg")]
    [Arguments("assets/sprites/big-crab.webp")]
    [Arguments("assets/sprites/big_crab.png")]
    public async Task RunShouldNameTheImageThatTakesTheNameOfThePlaceholder(string file)
    {
        const string names = """
            using KappaDuck.Khaos.Assets;

            namespace Meadow;

            [AssetFolder("assets")]
            [PlaceholderImage("assets/sprites/big-crab.png", 64, 64)]
            internal static partial class Assets;
            """;

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles(file), AssetSources.Framework, names, AssetSources.Using("_ = assets.Load(Assets.Sprites.BigCrab);"));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Source(HintName).Should().Contain($"Asset.Image(\"{file}\");");
    }

    [Test]
    public async Task RunShouldKeepTheFirstOfTwoFilesWithOneName()
    {
        ListedFiles files = new("assets/ball.jpg", "assets/ball.png");

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(files, AssetSources.Framework, AssetSources.Names);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Source(HintName).Should().Contain("assets/ball.jpg");
    }

    [Test]
    public async Task RunShouldCompleteAClassWithoutANamespace()
    {
        const string names = """
            using KappaDuck.Khaos.Assets;

            [AssetFolder("assets")]
            public static partial class Assets;
            """;

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles("assets/ball.png"), AssetSources.Framework, names, AssetSources.Using("_ = assets.Load(Assets.Ball);"));

        await result.CompilationErrors.Should().BeEmpty();
        await result.GeneratedFiles.Keys.Should().Contain("Assets.Assets.g.cs");
    }

    [Test]
    public async Task RunShouldEscapeAPathInTheCodeAndInItsDocs()
    {
        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles("assets/salt & <pepper>\".png"), AssetSources.Framework, AssetSources.Names);

        await string.Join(Environment.NewLine, result.CompilationDiagnostics).Should().BeEmpty();
        await result.Source(HintName).Should().Contain("salt &amp; &lt;pepper&gt;");
    }

    [Test]
    public async Task RunShouldSkipAClassItCannotComplete()
    {
        const string names = """
            using KappaDuck.Khaos.Assets;

            [AssetFolder("assets")]
            internal static class Assets;
            """;

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(new ListedFiles("assets/ball.png"), AssetSources.Framework, names);

        await result.Ids.Should().BeEmpty();
        await result.GeneratedFiles.Count.Should().BeZero();
    }

    [Test]
    public async Task EditOfAnUnrelatedFileShouldReuseTheNames()
    {
        string[] sources = [AssetSources.Framework, AssetSources.Names, "public static class Score;"];
        string[] edited = [AssetSources.Framework, AssetSources.Names, "public static class Score { public const int Best = 3; }"];

        string failures = IncrementalChecks.Edit<AssetFolderGenerator>(sources, edited, [ClassesTracking, SourcesTracking], []);

        await failures.Should().BeEmpty();
    }

    [Test]
    public async Task NewImageShouldRecomputeTheNames()
    {
        ListedFiles files = new("assets/ball.png");
        ListedFiles edited = new("assets/ball.png", "assets/duck.png");

        string failures = IncrementalChecks.EditFiles<AssetFolderGenerator>([AssetSources.Framework, AssetSources.Names], files, edited, [ClassesTracking], [FilesTracking, SourcesTracking]);

        await failures.Should().BeEmpty();
    }

    [Test]
    public async Task NewFileWithoutANameShouldReuseTheNames()
    {
        ListedFiles files = new("assets/ball.png");
        ListedFiles edited = new("assets/ball.png", "assets/notes.docx");

        string failures = IncrementalChecks.EditFiles<AssetFolderGenerator>([AssetSources.Framework, AssetSources.Names], files, edited, [ClassesTracking, SourcesTracking], [FilesTracking]);

        await failures.Should().BeEmpty();
    }

    [Test]
    public async Task RerunShouldReuseTheNames()
    {
        string failures = IncrementalChecks.Rerun<AssetFolderGenerator>([AssetSources.Framework, AssetSources.Names, AssetSources.LevelLoader], ClassesTracking, LoadersTracking, SourcesTracking);

        await failures.Should().BeEmpty();
    }

    [Test]
    public Task VerifyAsyncShouldSnapshotTheNames()
    {
        const string names = """
            using KappaDuck.Khaos.Assets;

            namespace Meadow;

            [AssetFolder("assets")]
            [PlaceholderImage("assets/sprites/boss.png", 64, 64)]
            internal static partial class Assets;
            """;

        string[] sources = [AssetSources.Framework, names, AssetSources.LevelLoader];
        ListedFiles files = new("assets/ball.png", "assets/duck/duck.png", "assets/levels/harbor.pond", "assets/levels/story.txt", "assets/sprites/bosses/crab.png", "assets/sprites/water-lily.png");

        return GeneratorRunner<AssetFolderGenerator>.VerifyAsync(sources, files);
    }
}
