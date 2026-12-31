// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;
using KappaDuck.Khaos.CodeFixes.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class MissingAssetClassCodeFixTests
{
    private const string GlobalUsings = "global using KappaDuck.Khaos.Assets;";
    private const string Id = "KHAOS402";

    [Test]
    public async Task ApplyShouldAddTheClassInAFileOfItsOwn()
    {
        const string game = """
            namespace Meadow;

            internal sealed class MeadowGame : KappaDuck.Khaos.Game2D
            {
                protected override void Initialize() => _ = Assets.Duck;
            }
            """;

        CodeFixResult result = await RunAsync(GlobalUsings, AssetSources.Game, game);
        string added = await result.ApplyAsync("Assets.cs");

        await result.Titles.Should().BeEqualTo("Add the class 'Assets' that names the files of 'assets'");
        await added.ReplaceLineEndings("\n").Should().BeEqualTo("namespace Meadow;\n\n[AssetFolder(\"assets\")]\ninternal static partial class Assets;\n");
    }

    [Test]
    public async Task ApplyShouldAddTheUsingThatTheNewFileNeeds()
    {
        CodeFixResult result = await RunAsync(AssetSources.Game, AssetSources.InGame("_ = Assets.Duck;"));
        string added = await result.ApplyAsync("Assets.cs");

        await added.ReplaceLineEndings("\n").Should().BeEqualTo("using KappaDuck.Khaos.Assets;\n\nnamespace Meadow;\n\n[AssetFolder(\"assets\")]\ninternal static partial class Assets;\n");
    }

    [Test]
    public async Task ApplyShouldAddTheClassAtTheEndOfAGameInOneFile()
    {
        const string game = """
            System.Console.WriteLine("Quack");

            internal sealed class MeadowGame : KappaDuck.Khaos.Game2D
            {
                protected override void Initialize() => _ = Assets.Duck;
            }
            """;

        CodeFixResult result = await RunAsync(GlobalUsings, AssetSources.Game, game);
        string changed = await result.ApplyAsync("Source3.cs");

        await changed.ReplaceLineEndings("\n").Should().BeEqualTo($"{game.ReplaceLineEndings("\n")}\n\n[AssetFolder(\"assets\")]\ninternal static partial class Assets;\n");
    }

    [Test]
    public async Task ApplyShouldLetTheGameCompile()
    {
        ListedFiles files = new("assets/duck.png");
        string game = AssetSources.InGame("_ = Assets.Load(Assets.Duck);");

        CodeFixResult result = await RunAsync(AssetSources.Game, game);
        string added = await result.ApplyAsync("Assets.cs");
        GeneratorResult generated = GeneratorRunner<AssetFolderGenerator>.Run(files, AssetSources.Framework, AssetSources.Game, game, added);

        await generated.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldProposeNothingWhenAClassHasTheName()
    {
        CodeFixResult result = await RunAsync(AssetSources.Game, "namespace Meadow; internal static class Assets;", AssetSources.InGame("_ = Assets.Duck;"));

        await result.Actions.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldProposeNothingWhenTheClassIsThere()
    {
        CodeFixResult result = await RunAsync(AssetSources.Game, AssetSources.Names, AssetSources.InGame("_ = Assets.Duck;"));

        await result.Actions.Should().BeEmpty();
    }

    private static Task<CodeFixResult> RunAsync(params ReadOnlySpan<string> sources)
        => CodeFixRunner<AssetFolderAnalyzer, MissingAssetClassCodeFix>.RunAsync(new ListedFiles(), Id, [AssetSources.Framework, .. sources]);
}
