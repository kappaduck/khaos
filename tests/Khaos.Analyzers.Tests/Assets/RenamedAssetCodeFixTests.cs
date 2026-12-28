// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;
using KappaDuck.Khaos.CodeFixes.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class RenamedAssetCodeFixTests
{
    private const string Id = "KHAOS013";

    [Test]
    public async Task RunShouldProposeTheNameThatNothingUses()
    {
        ListedFiles files = new("assets/sprites/canard.png", "assets/sprites/crab.png");

        CodeFixResult result = await RunAsync(files, AssetSources.Using("_ = Assets.Sprites.Duck; _ = Assets.Sprites.Crab;"));

        await result.Titles.Should().BeEqualTo("Use 'Canard' in place of 'Duck'");
    }

    [Test]
    public async Task RunShouldProposeANameThatOnlyAnotherFolderUses()
    {
        ListedFiles files = new("assets/sprites/canard.png", "assets/toys/canard.png");

        CodeFixResult result = await RunAsync(files, AssetSources.Using("_ = Assets.Sprites.Duck; _ = Assets.Toys.Canard;"));

        await result.Titles.Should().BeEqualTo("Use 'Canard' in place of 'Duck'");
    }

    [Test]
    [Arguments("var sprites = Assets.Sprites; _ = sprites.Canard;")]
    [Arguments("_ = Meadow.Assets.Sprites.Canard;")]
    [Arguments("_ = Assets . Sprites /* here */ .Canard;")]
    public async Task RunShouldNotProposeANameUsedInAnotherWay(string use)
    {
        CodeFixResult result = await RunAsync(new ListedFiles("assets/sprites/canard.png"), AssetSources.Using($"_ = Assets.Sprites.Duck; {use}"));

        await result.Actions.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldProposeAUsedNameWhenItIsClose()
    {
        ListedFiles files = new("assets/sprites/duck.png", "assets/sprites/crab.png");

        CodeFixResult result = await RunAsync(files, AssetSources.Using("_ = Assets.Sprites.Duk; _ = Assets.Sprites.Duck; _ = Assets.Sprites.Crab;"));

        await result.Titles.Should().BeEqualTo("Use 'Duck' in place of 'Duk'");
    }

    [Test]
    public async Task RunShouldForgiveMoreMistakesInALongName()
    {
        ListedFiles files = new("assets/butterfly.png");

        CodeFixResult result = await RunAsync(files, AssetSources.Using("_ = Assets.Buterfli; _ = Assets.Butterfly;"));

        await result.Titles.Should().BeEqualTo("Use 'Butterfly' in place of 'Buterfli'");
    }

    [Test]
    public async Task RunShouldProposeTheClosestNamesFirstAndThreeAtMost()
    {
        ListedFiles files = new("assets/ant.png", "assets/bee.png", "assets/duck-idle.png", "assets/zebra-crossing.png");

        CodeFixResult result = await RunAsync(files, AssetSources.Using("_ = Assets.DuckIdl;"));

        await result.Actions.Length.Should().BeEqualTo(3);
        await result.Actions[0].Title.Should().BeEqualTo("Use 'DuckIdle' in place of 'DuckIdl'");
    }

    [Test]
    public async Task RunShouldProposeTheNewNameOfAFolder()
    {
        CodeFixResult result = await RunAsync(new ListedFiles("assets/pictures/duck.png"), AssetSources.Using("_ = Assets.Sprites.Duck;"));

        await result.Titles.Should().BeEqualTo("Use 'Pictures' in place of 'Sprites'");
        await (await result.ApplyAsync("Source2.cs")).Should().Contain("Assets.Pictures.Duck");
    }

    [Test]
    public async Task ApplyShouldReplaceTheNameInTheGameToo()
    {
        ListedFiles files = new("assets/canard.png");

        CodeFixResult result = await RunAsync(files, AssetSources.Using("_ = Assets.Duck;"), AssetSources.Game, AssetSources.InGame("_ = Assets.Load(Assets.Duck);"));

        await (await result.ApplyAsync("Source2.cs")).Should().Contain("_ = Assets.Canard;");
        await (await result.ApplyAsync("Source4.cs")).Should().Contain("_ = Assets.Load(Assets.Canard);");
    }

    [Test]
    public async Task RunShouldProposeNothingInAnEmptyFolder()
    {
        CodeFixResult result = await RunAsync(new ListedFiles(), AssetSources.Using("_ = Assets.Duck;"));

        await result.Actions.Should().BeEmpty();
    }

    [Test]
    public async Task ApplyShouldReplaceEveryUseInTheProject()
    {
        const string elsewhere = """
            namespace Meadow;

            internal static class Elsewhere
            {
                internal static string Path => /* the duck */ Assets.Sprites.Duck /* here */ .Path;
            }
            """;

        CodeFixResult result = await RunAsync(new ListedFiles("assets/sprites/canard.png"), AssetSources.Using("_ = Assets.Sprites.Duck; _ = Assets.Sprites.Duck.Path;"), elsewhere);

        await (await result.ApplyAsync("Source2.cs")).Should().Contain("_ = Assets.Sprites.Canard; _ = Assets.Sprites.Canard.Path;");
        await (await result.ApplyAsync("Source3.cs")).Should().Contain("/* the duck */ Assets.Sprites.Canard /* here */ .Path;");
    }

    [Test]
    public async Task ApplyShouldLeaveTheSameNameOfAnotherFolder()
    {
        ListedFiles files = new("assets/sprites/canard.png", "assets/toys/duck.png");

        CodeFixResult result = await RunAsync(files, AssetSources.Using("_ = Assets.Sprites.Duck; _ = Assets.Toys.Duck;"));

        await (await result.ApplyAsync("Source2.cs")).Should().Contain("_ = Assets.Sprites.Canard; _ = Assets.Toys.Duck;");
    }

    private static Task<CodeFixResult> RunAsync(ListedFiles files, params ReadOnlySpan<string> sources)
    {
        string[] written = [AssetSources.Framework, AssetSources.Names, .. sources];
        GeneratorResult generated = GeneratorRunner<AssetFolderGenerator>.Run(files, written);

        return CodeFixRunner<AssetFolderAnalyzer, RenamedAssetCodeFix>.RunAsync(files, Id, [.. written, .. generated.GeneratedFiles.Values]);
    }
}
