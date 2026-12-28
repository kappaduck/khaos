// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;
using KappaDuck.Khaos.CodeFixes.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class AssetLoadedByPathCodeFixTests
{
    private const string Id = "KHAOS018";

    [Test]
    [Arguments("\"assets/sprites/duck.png\"", "Assets.Sprites.Duck")]
    [Arguments("@\"assets\\sprites\\duck.png\"", "Assets.Sprites.Duck")]
    [Arguments("asset: \"assets/sprites/duck.png\"", "asset: Assets.Sprites.Duck")]
    [Arguments("\"stickers/cat.png\"", "Asset.Image(\"stickers/cat.png\")")]
    [Arguments("\"story.txt\"", "Asset.Text(\"story.txt\")")]
    [Arguments("/* the duck */ \"assets/sprites/duck.png\"", "/* the duck */ Assets.Sprites.Duck")]
    public async Task ApplyShouldWriteTheNameInPlaceOfThePath(string path, string expected)
    {
        ListedFiles files = new("assets/sprites/duck.png");

        CodeFixResult result = await RunAsync(files, AssetSources.Names, AssetSources.Using($"_ = assets.Load({path});"));

        await (await result.ApplyAsync("Source2.cs")).Should().BeEqualTo(AssetSources.Using($"_ = assets.Load({expected});"));
    }

    [Test]
    public async Task ApplyShouldWriteTheNameInAGame()
    {
        ListedFiles files = new("assets/ball.png");

        CodeFixResult result = await RunAsync(files, AssetSources.Names, AssetSources.Game, AssetSources.InGame("_ = Assets.Load(\"assets/ball.png\");"));

        await (await result.ApplyAsync("Source3.cs")).Should().Contain("_ = Assets.Load(Assets.Ball);");
    }

    [Test]
    [Arguments("assets/ball.png", "Meadow.Assets.Ball")]
    [Arguments("stickers/cat.png", "KappaDuck.Khaos.Assets.Asset.Image(\"stickers/cat.png\")")]
    public async Task ApplyShouldWriteTheWholeNameWhereTheShortOneIsOutOfReach(string path, string expected)
    {
        string usage = $$"""
            namespace Harbor;

            internal static class Usage
            {
                internal static object Use(KappaDuck.Khaos.Assets.AssetLibrary assets) => assets.Load("{{path}}");
            }
            """;

        CodeFixResult result = await RunAsync(new ListedFiles("assets/ball.png"), AssetSources.Names, usage);

        await (await result.ApplyAsync("Source2.cs")).Should().Contain($"assets.Load({expected});");
    }

    [Test]
    public async Task RunShouldProposeNothingForAFileOfALoader()
    {
        CodeFixResult result = await RunAsync(new ListedFiles(), AssetSources.Names, AssetSources.LevelLoader, AssetSources.Using("_ = assets.Load(\"saves/harbor.pond\");"));

        await result.Actions.Should().BeEmpty();
    }

    private static Task<CodeFixResult> RunAsync(ListedFiles files, params ReadOnlySpan<string> sources)
    {
        string[] written = [AssetSources.Framework, .. sources];
        GeneratorResult generated = GeneratorRunner<AssetFolderGenerator>.Run(files, written);

        return CodeFixRunner<AssetFolderAnalyzer, AssetLoadedByPathCodeFix>.RunAsync(files, Id, [.. written, .. generated.GeneratedFiles.Values]);
    }
}
