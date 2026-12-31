// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;
using System.Collections.Immutable;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class AssetFolderAnalyzerTests
{
    private const string Usings = """
        using KappaDuck.Khaos.Assets;

        namespace Meadow;


        """;

    [Test]
    public async Task ClassWithItsFilesShouldReportNothing()
    {
        ListedFiles files = new("assets/ball.png", "assets/sprites/duck.png", "assets/cat.gif", "assets/license", "assets/story.txt");

        AnalyzerResult result = await RunAsync(files, AssetSources.Names, AssetSources.Using("_ = assets.Load(Assets.Sprites.Duck).ToString() + Assets.Ball.Path;"));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEmpty();
    }

    [Test]
    [Arguments("internal static class Assets;", "is not a static partial class; declare it as one")]
    [Arguments("internal partial class Assets;", "is not a static partial class; declare it as one")]
    [Arguments("internal static partial class Assets<T>;", "is generic; remove its type parameters")]
    [Arguments("file static partial class Assets;", "is a file class, which Khaos cannot complete from another file; make it internal or public")]
    public async Task ClassThatCannotBeCompletedShouldReportKHAOS401(string declaration, string problem)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles(), $"{Usings}[AssetFolder(\"assets\")]\n{declaration}");

        await result.Reported.Should().EndWith($"error KHAOS401: 'Assets' {problem}");
    }

    [Test]
    public async Task ClassInsideAnotherShouldReportKHAOS401()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles(), $$"""{{Usings}}internal static partial class Game { [AssetFolder("assets")] internal static partial class Assets; }""");

        await result.Reported.Should().EndWith("error KHAOS401: 'Assets' is inside another type; move it out");
    }

    [Test]
    [Arguments("art")]
    [Arguments("")]
    [Arguments("assets/../secret")]
    [Arguments("/assets")]
    public async Task FolderOutOfTheAssetsShouldReportKHAOS401(string folder)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles(), $"{Usings}[AssetFolder(\"{folder}\")]\ninternal static partial class Assets;");

        await result.Reported.Should().EndWith($"error KHAOS401: 'Assets' names '{folder}'; name 'assets' or a folder in it, such as 'assets/sprites'");
    }

    [Test]
    public async Task TwoClassesForOneFolderShouldReportKHAOS401OnTheSecond()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles(), AssetSources.Names, $"{Usings}[AssetFolder(\"assets/\")]\ninternal static partial class Pictures;");

        await result.Reported.Should().BeEqualTo("Source2.cs(6,31): error KHAOS401: 'Pictures' names 'assets', as 'Assets' does; give each class its own folder");
    }

    [Test]
    [Arguments("Assets.Sprites.Boss", "Assets.Sprites.Boss", "add it in 'assets/sprites', or put [PlaceholderImage] on 'Assets' until it is drawn")]
    [Arguments("Assets.Boss", "Assets.Boss", "add it in 'assets', or put [PlaceholderImage] on 'Assets' until it is drawn")]
    [Arguments("Assets.Sounds.Quack", "Assets.Sounds", "'assets/sounds/quack.ogg' is there, but no loader reads '.ogg'; write one with [AssetLoader]")]
    public async Task NameWithoutAFileShouldReportKHAOS402(string name, string missing, string advice)
    {
        ListedFiles files = new("assets/sounds/quack.ogg", "assets/sprites/duck.png");

        AnalyzerResult result = await RunAsync(files, AssetSources.Names, AssetSources.Using($"_ = {name};"));

        await result.Reported.Should().EndWith($"error KHAOS402: no file gives '{missing}'; {advice}");
    }

    [Test]
    public async Task NameThatAnotherClassHasShouldReportKHAOS402WithThatClass()
    {
        ListedFiles files = new("assets/sprites/duck.png");

        AnalyzerResult result = await RunAsync(files, AssetSources.Names, $"{Usings}[AssetFolder(\"assets/sprites\")]\ninternal static partial class Sprites;", AssetSources.Using("_ = Assets.Sprites.Duck;"));

        await result.Reported.Should().EndWith("error KHAOS402: no file gives 'Assets.Sprites'; 'assets/sprites' is in 'Sprites'");
    }

    [Test]
    public async Task NameOfAnotherClassShouldReportNothing()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles(), AssetSources.Names, AssetSources.Using("_ = string.Boss;"));

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task TwoFilesWithOneNameShouldReportKHAOS403()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/ball.jpg", "assets/ball.png"), AssetSources.Names);

        await result.Reported.Should().EndWith("error KHAOS403: 'assets/ball.png' gives the name 'Ball', as 'assets/ball.jpg' does; rename it");
    }

    [Test]
    public async Task FileBesideAFolderWithItsNameShouldReportKHAOS403Once()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/duck.png", "assets/duck/idle.png", "assets/duck/walk.png"), AssetSources.Names);

        await result.Reported.Should().EndWith("error KHAOS403: 'assets/duck' gives the name 'Duck', as 'assets/duck.png' does; rename it");
        await result.Diagnostics.Length.Should().BeEqualTo(1);
    }

    [Test]
    public async Task FileNamedLikeTheClassShouldReportKHAOS403()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/assets.png"), AssetSources.Names);

        await result.Reported.Should().EndWith("error KHAOS403: 'assets/assets.png' gives the name 'Assets', which is the name of its class; rename it");
    }

    [Test]
    [Arguments("\"boss.png\", 64, 64", "'boss.png' is not in 'assets', the folder of 'Assets'; write its path from there")]
    [Arguments("\"assets/boss.ogg\", 64, 64", "'assets/boss.ogg' is not an image that Khaos names; use a .png")]
    [Arguments("\"assets/★.png\", 64, 64", "'assets/★.png' has no letter and no digit to make a name; rename it")]
    [Arguments("\"assets/boss.png\", 0, 64", "'assets/boss.png' has a size below 1; give the size the image will have")]
    [Arguments("\"assets/boss.png\", 64, 0", "'assets/boss.png' has a size below 1; give the size the image will have")]
    [Arguments("\"assets/boss.png\", 64, -1", "'assets/boss.png' has a size below 1; give the size the image will have")]
    public async Task PlaceholderThatCannotBeShouldReportKHAOS408(string arguments, string message)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles(), $"{Usings}[AssetFolder(\"assets\")]\n[PlaceholderImage({arguments})]\ninternal static partial class Assets;");

        await result.Reported.Should().BeEqualTo($"Source1.cs(6,2): error KHAOS408: {message}");
    }

    [Test]
    public async Task PlaceholderThereTwiceShouldReportKHAOS408()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles(), $$"""
            {{Usings}}[AssetFolder("assets")]
            [PlaceholderImage("assets/boss.png", 64, 64)]
            [PlaceholderImage("assets/boss.png", 32, 32)]
            internal static partial class Assets;
            """);

        await result.Ids.Should().BeEqualTo("KHAOS408, KHAOS409");
    }

    [Test]
    public async Task PlaceholderInTheFolderOfAnotherClassShouldReportKHAOS408()
    {
        const string names = Usings + """
            [AssetFolder("assets")]
            [PlaceholderImage("assets/sprites/boss.png", 64, 64)]
            internal static partial class Assets;

            [AssetFolder("assets/sprites")]
            internal static partial class Sprites;
            """;

        AnalyzerResult result = await RunAsync(new ListedFiles(), names);

        await result.Reported.Should().EndWith("error KHAOS408: 'assets/sprites/boss.png' is in the folder of 'Sprites'; move it to that class");
    }

    [Test]
    public async Task PlaceholderWithoutAnAssetFolderShouldReportKHAOS408()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles(), $"{Usings}[PlaceholderImage(\"assets/boss.png\", 64, 64)]\ninternal static partial class Assets;");

        await result.Reported.Should().EndWith("error KHAOS408: 'assets/boss.png' is on 'Assets', which has no [AssetFolder]; add one");
    }

    [Test]
    [Arguments("assets/ball.png", "warning KHAOS409: 'assets/boss.png' is not there yet, so the game shows a magenta checker")]
    [Arguments("assets/boss.png", "warning KHAOS410: 'assets/boss.png' is there now; remove its [PlaceholderImage]")]
    [Arguments("assets/boss.jpg", "warning KHAOS410: 'assets/boss.jpg' is there now; remove its [PlaceholderImage]")]
    [Arguments("assets/boss.webp", "warning KHAOS410: 'assets/boss.webp' is there now; remove its [PlaceholderImage]")]
    [Arguments("assets/Boss.png", "warning KHAOS410: 'assets/Boss.png' is there now; remove its [PlaceholderImage]")]
    public async Task PlaceholderShouldWarnUntilItIsRemoved(string file, string warning)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles(file), $"{Usings}[AssetFolder(\"assets\")]\n[PlaceholderImage(\"assets/boss.png\", 64, 64)]\ninternal static partial class Assets;");

        await result.Reported.Should().BeEqualTo($"Source1.cs(6,2): {warning}");
    }

    [Test]
    public async Task FileWithTheNameOfAPlaceholderThatIsNotAnImageShouldReportKHAOS403()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/boss.txt"), $"{Usings}[AssetFolder(\"assets\")]\n[PlaceholderImage(\"assets/boss.png\", 64, 64)]\ninternal static partial class Assets;");

        await result.Ids.Should().BeEqualTo("KHAOS403, KHAOS409");
    }

    [Test]
    [Arguments("\"assets/sprites/duck.png\"", "Assets.Sprites.Duck")]
    [Arguments("@\"assets\\sprites\\duck.png\"", "Assets.Sprites.Duck")]
    [Arguments("\"stickers/cat.png\"", "Asset.Image(\"stickers/cat.png\")")]
    [Arguments("\"story.txt\"", "Asset.Text(\"story.txt\")")]
    public async Task LoadOfAPathShouldReportKHAOS404WithWhatToWrite(string path, string expected)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/sprites/duck.png"), AssetSources.Names, AssetSources.Using($"_ = assets.Load({path});"));

        await result.Reported.Should().EndWith($"error KHAOS404: Load takes the name of a file, not its path; write '{expected}'");
    }

    [Test]
    public async Task LoadOfAPathInAVariableShouldReportKHAOS404()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles(), AssetSources.Names, AssetSources.Using("string file = assets.ToString()!; _ = assets.Load(file);"));

        await result.Reported.Should().EndWith("error KHAOS404: Load takes the name of a file, not its path; write 'Asset.Image(file)'");
    }

    [Test]
    public async Task FilesWithoutALoaderShouldWarnKHAOS413OnceForEachExtension()
    {
        ListedFiles files = new("assets/ball.png", "assets/duck.psd", "assets/sounds/quack.OGG", "assets/sounds/rain.ogg");

        AnalyzerResult result = await RunAsync(files, AssetSources.Names);

        await result.Reported.Should().BeEqualTo(string.Join(
            Environment.NewLine,
            "Source1.cs(6,31): warning KHAOS413: 'assets/duck.psd' has no name, since no loader reads '.psd'; write one with [AssetLoader], or move it out of the assets",
            "Source1.cs(6,31): warning KHAOS413: 'assets/sounds/quack.OGG' and 1 more have no name, since no loader reads '.ogg'; write one with [AssetLoader], or move it out of the assets"));
    }

    [Test]
    public async Task FilesWithoutALoaderShouldWarnKHAOS413OnTheirOwnClassOnly()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/sprites/duck.psd"), AssetSources.Names, $"{Usings}[AssetFolder(\"assets/sprites\")]\ninternal static partial class Sprites;");

        await result.Reported.Should().StartWith("Source2.cs(6,31): warning KHAOS413");
        await result.Diagnostics.Length.Should().BeEqualTo(1);
    }

    [Test]
    public async Task FileOfALoaderShouldNotWarnKHAOS413()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/harbor.pond"), AssetSources.Names, AssetSources.LevelLoader);

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    [Arguments("load.png", "'assets/load.png' gives the name 'Load'")]
    [Arguments("equals/duck.png", "'assets/equals' gives the name 'Equals'")]
    public async Task NameThatTheAssetsOfTheGameHaveShouldReportKHAOS403(string file, string problem)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles($"assets/{file}"), AssetSources.Names);

        await result.Reported.Should().EndWith($"error KHAOS403: {problem}, which the property 'Assets' of the game already has; rename it");
    }

    [Test]
    public async Task NameThatTheAssetsOfTheGameHaveShouldReportNothingInAnotherClass()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/load.png"), $"{Usings}[AssetFolder(\"assets\")]\ninternal static partial class Pictures;");

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    [Arguments("Assets.Sprites.Boss", "Assets.Sprites.Boss", "assets/sprites")]
    [Arguments("Assets.Boss", "Assets.Boss", "assets")]
    [Arguments("Assets.Load(Assets.Boss)", "Assets.Boss", "assets")]
    public async Task NameWithoutAFileInTheGameShouldReportKHAOS402(string code, string missing, string folder)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/sprites/duck.png"), AssetSources.Game, AssetSources.Names, AssetSources.InGame($"_ = {code};"));

        await result.Reported.Should().EndWith($"error KHAOS402: no file gives '{missing}'; add it in '{folder}', or put [PlaceholderImage] on 'Assets' until it is drawn");
        await result.Diagnostics.Length.Should().BeEqualTo(1);
    }

    [Test]
    [Arguments("_ = Assets.Duck;", "Assets.Duck")]
    [Arguments("_ = Assets.Sprites.Duck;", "Assets.Sprites")]
    [Arguments("_ = Assets.Load(Assets.Duck);", "Assets.Duck")]
    public async Task NameInAGameWithoutAClassShouldReportKHAOS402WithTheClassToAdd(string code, string missing)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/duck.png"), AssetSources.Game, AssetSources.InGame(code));

        await result.Reported.Should().EndWith($"error KHAOS402: no file gives '{missing}'; no class names the files of 'assets' yet, so add '[AssetFolder(\"assets\")] internal static partial class Assets;'");
        await result.Diagnostics.Length.Should().BeEqualTo(1);
    }

    [Test]
    public async Task MethodInAGameWithoutAClassShouldReportNothing()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/duck.png"), AssetSources.Game, AssetSources.InGame("Assets.LoadTexture(\"assets/duck.png\");"));

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    [Arguments("[AssetFolder(\"assets\")]\ninternal static class Assets;", "KHAOS401")]
    [Arguments("[AssetFolder(\"assets\")]\ninternal static partial class Pictures;", "")]
    public async Task NameInAGameWithAnotherClassShouldNotAskForAClass(string declaration, string expected)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/duck.png"), AssetSources.Game, $"{Usings}{declaration}", AssetSources.InGame("_ = Assets.Duck;"));

        await result.Ids.Should().BeEqualTo(expected);
    }

    [Test]
    public async Task MethodThatTheAssetsOfTheGameDoNotHaveShouldReportNothing()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles(), AssetSources.Game, AssetSources.Names, AssetSources.InGame("Assets.LoadTexture(\"assets/duck.png\");"));

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task NameReadInTheGameShouldReportNothing()
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/sprites/duck.png"), AssetSources.Game, AssetSources.Names, AssetSources.InGame("_ = Assets.Load(Assets.Sprites.Duck);", "private static readonly object Duck = Meadow.Assets.Sprites.Duck;"));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEmpty();
    }

    [Test]
    [Arguments("private readonly object _duck = Assets.Sprites.Duck;")]
    [Arguments("private static readonly object Duck = Assets.Sprites.Duck;")]
    [Arguments("private static object Duck() => Assets.Sprites.Duck;")]
    [Arguments("private readonly System.Func<object> _duck = static () => Assets.Sprites.Duck;")]
    public async Task NameReadWithoutAGameShouldReportKHAOS407(string member)
    {
        AnalyzerResult result = await RunAsync(new ListedFiles("assets/sprites/duck.png"), AssetSources.Game, AssetSources.Names, AssetSources.InGame(string.Empty, member));

        await result.Reported.Should().EndWith("error KHAOS407: 'Assets.Sprites.Duck' has no game to read 'Assets' from here; read it from Initialize on, or write 'Meadow.Assets.Sprites.Duck'");
        await result.Diagnostics.Length.Should().BeEqualTo(1);
    }

    [Test]
    [Arguments("files/", "files/sprites")]
    [Arguments("art\\pictures\\", "art/pictures/sprites")]
    [Arguments("", "assets/sprites")]
    [Arguments("C:/pond/assets/", "assets/sprites")]
    public async Task MissingFileShouldNameTheFolderOfTheProject(string directory, string expected)
    {
        ImmutableDictionary<string, string> options = ImmutableDictionary<string, string>.Empty.Add("build_property.KhaosAssetsDirectory", directory);

        AnalyzerResult result = await AnalyzerRunner<AssetFolderAnalyzer>.RunAsync(options, AssetSources.Framework, """
            using KappaDuck.Khaos.Assets;

            namespace Meadow;

            [AssetFolder("assets/sprites")]
            internal static partial class Sprites;

            internal static class Usage
            {
                internal static object Boss => Sprites.Boss;
            }
            """);

        await result.Reported.Should().Contain($"add it in '{expected}', or put");
    }

    [Test]
    public async Task EditOfTheClassShouldBeSeenWithTheSameFiles()
    {
        const string placeholder = Usings + """
            [AssetFolder("assets")]
            [PlaceholderImage("assets/ball.png", 64, 64)]
            internal static partial class Assets;
            """;

        ListedFiles files = new("assets/ball.png");

        AnalyzerResult before = await RunAsync(files, AssetSources.Names);
        AnalyzerResult after = await RunAsync(files, placeholder);

        await before.Ids.Should().BeEmpty();
        await after.Ids.Should().BeEqualTo("KHAOS410");
    }

    [Test]
    public async Task EditOfAnotherFileShouldNotReadTheListOfTheFiles()
    {
        ListedFiles files = new("assets/ball.png");
        string[] sources = AssetProject.SourcesOf(new ListedFiles("assets/ball.png"), AssetSources.Names, AssetSources.Using("_ = assets.Load(Assets.Ball); _ = \"assets/ball.png\";"));

        await AnalyzerRunner<AssetFolderAnalyzer>.RunOnFileAsync(files, "Source2.cs", TestCompilation.Create(sources));

        await files.WasRead.Should().BeFalse();
    }

    private static Task<AnalyzerResult> RunAsync(ListedFiles files, params ReadOnlySpan<string> sources)
        => AnalyzerRunner<AssetFolderAnalyzer>.RunAsync(files, AssetProject.SourcesOf(files, sources));
}
