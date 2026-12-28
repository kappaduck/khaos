// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;
using KappaDuck.Khaos.CodeFixes.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class PlaceholderImageCodeFixTests
{
    private const string NamesFile = "Source1.cs";
    private const string Id = "KHAOS013";

    [Test]
    [Arguments("Assets.Boss", "assets/boss.png")]
    [Arguments("Assets.WaterLily", "assets/water-lily.png")]
    [Arguments("Assets.Boss2", "assets/boss2.png")]
    [Arguments("Assets.HUD", "assets/HUD.png")]
    [Arguments("Assets._1up", "assets/1up.png")]
    [Arguments("Assets.Sprites.Boss", "assets/sprites/boss.png")]
    [Arguments("Assets.Enemies.BigCrab", "assets/enemies/big-crab.png")]
    [Arguments("Assets.Enemies.Deep.Crab.Path", "assets/enemies/deep/crab.png")]
    public async Task ApplyShouldNameTheFileSoThatTheCodeCompiles(string name, string path)
    {
        ListedFiles files = new("assets/sprites/duck.png");
        string usage = AssetSources.Using($"_ = {name};");

        CodeFixResult result = await RunAsync(files, AssetSources.Names, usage);
        string names = await result.ApplyAsync(NamesFile);
        GeneratorResult generated = GeneratorRunner<AssetFolderGenerator>.Run(files, AssetSources.Framework, names, usage);

        await result.Titles.Should().BeEqualTo($"Add [PlaceholderImage(\"{path}\", 64, 64)] to 'Assets'");
        await generated.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    [Arguments("Assets.Boss", "assets/boss.png")]
    [Arguments("Assets.Sprites.Boss", "assets/sprites/boss.png")]
    public async Task ApplyShouldNameTheFileThatTheGameReads(string name, string path)
    {
        CodeFixResult result = await RunAsync(new ListedFiles("assets/sprites/duck.png"), AssetSources.Names, AssetSources.Game, AssetSources.InGame($"_ = {name};"));

        await (await result.ApplyAsync(NamesFile)).Should().Contain($"[PlaceholderImage(\"{path}\", 64, 64)]");
    }

    [Test]
    public async Task ApplyShouldWriteTheAttributeUnderTheFolder()
    {
        CodeFixResult result = await RunAsync(new ListedFiles(), AssetSources.Names, AssetSources.Using("_ = Assets.Boss;"));

        string names = await result.ApplyAsync(NamesFile);

        await names.ReplaceLineEndings("\n").Should().EndWith("""
            [AssetFolder("assets")]
            [PlaceholderImage("assets/boss.png", 64, 64)]
            internal static partial class Assets;
            """.ReplaceLineEndings("\n"));
    }

    [Test]
    public async Task ApplyShouldWriteTheAttributeAfterTheOtherPlaceholders()
    {
        const string source = """
            namespace Meadow
            {
                // The pictures.
                [KappaDuck.Khaos.Assets.AssetFolder("assets")]
                [KappaDuck.Khaos.Assets.PlaceholderImage("assets/crab.png", 32, 32)]
                internal static partial class Assets;
            }
            """;

        CodeFixResult result = await RunAsync(new ListedFiles(), source, AssetSources.Using("_ = Assets.Boss;"));

        string names = await result.ApplyAsync(NamesFile);

        await names.ReplaceLineEndings("\n").Should().BeEqualTo("""
            namespace Meadow
            {
                // The pictures.
                [KappaDuck.Khaos.Assets.AssetFolder("assets")]
                [KappaDuck.Khaos.Assets.PlaceholderImage("assets/crab.png", 32, 32)]
                [KappaDuck.Khaos.Assets.PlaceholderImage("assets/boss.png", 64, 64)]
                internal static partial class Assets;
            }
            """.ReplaceLineEndings("\n"));
    }

    [Test]
    public async Task ApplyShouldLeaveACommentAfterTheFolderAlone()
    {
        const string source = """
            using KappaDuck.Khaos.Assets;

            namespace Meadow;

            [AssetFolder("assets")] // The pictures.
            internal static partial class Assets;
            """;

        CodeFixResult result = await RunAsync(new ListedFiles(), source, AssetSources.Using("_ = Assets.Boss;"));

        string names = await result.ApplyAsync(NamesFile);

        await names.ReplaceLineEndings("\n").Should().EndWith("""
            [AssetFolder("assets")] // The pictures.
            [PlaceholderImage("assets/boss.png", 64, 64)]
            internal static partial class Assets;
            """.ReplaceLineEndings("\n"));
    }

    [Test]
    [Arguments("Assets.boss")]
    [Arguments("Assets.Boss_2")]
    [Arguments("Assets.enemies.Crab")]
    [Arguments("Assets.Enemies.crab")]
    public async Task RunShouldProposeNothingForANameThatNoFileGives(string name)
    {
        CodeFixResult result = await RunAsync(new ListedFiles(), AssetSources.Names, AssetSources.Using($"_ = {name};"));

        await result.Actions.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldProposeNothingWhenTheFileIsThereWithoutALoader()
    {
        CodeFixResult result = await RunAsync(new ListedFiles("assets/quack.ogg"), AssetSources.Names, AssetSources.Using("_ = Assets.Quack;"));

        await result.Actions.Should().BeEmpty();
    }

    private static Task<CodeFixResult> RunAsync(ListedFiles files, params ReadOnlySpan<string> sources)
    {
        string[] written = [AssetSources.Framework, .. sources];
        GeneratorResult generated = GeneratorRunner<AssetFolderGenerator>.Run(files, written);

        return CodeFixRunner<AssetFolderAnalyzer, PlaceholderImageCodeFix>.RunAsync(files, Id, [.. written, .. generated.GeneratedFiles.Values]);
    }
}
