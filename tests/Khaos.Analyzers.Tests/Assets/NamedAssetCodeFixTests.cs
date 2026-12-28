// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;
using KappaDuck.Khaos.CodeFixes.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class NamedAssetCodeFixTests
{
    private const string PathWithName = "KHAOS024";
    private const string PathWithoutFile = "KHAOS025";

    [Test]
    public async Task ApplyShouldWriteTheNameInPlaceOfThePath()
    {
        CodeFixResult result = await RunAsync(PathWithName, AssetSources.Names, AssetSources.Using("_ = assets.Load(/* the duck */ Asset.Image(\"assets/duck.png\"));"));
        string changed = await result.ApplyAsync("Source2.cs");

        await changed.Should().BeEqualTo(AssetSources.Using("_ = assets.Load(/* the duck */ Assets.Duck);"));
    }

    [Test]
    public async Task ApplyShouldWriteTheNameInAGame()
    {
        CodeFixResult result = await RunAsync(PathWithName, AssetSources.Names, AssetSources.Game, AssetSources.InGame("Texture duck = Assets.Load(Asset.Image(\"assets/duck.png\"));"));
        string changed = await result.ApplyAsync("Source3.cs");

        await changed.Should().Contain("Texture duck = Assets.Load(Assets.Duck);");
    }

    [Test]
    public async Task ApplyShouldWriteTheNameOfAPlaceholder()
    {
        const string names = """
            using KappaDuck.Khaos.Assets;

            namespace Meadow;

            [AssetFolder("assets")]
            [PlaceholderImage("assets/boss.png", 64, 64)]
            internal static partial class Assets;
            """;

        CodeFixResult result = await RunAsync(PathWithoutFile, names, AssetSources.Using("_ = assets.Load(Asset.Image(\"assets/boss.png\"));"));
        string changed = await result.ApplyAsync("Source2.cs");

        await changed.Should().Contain("_ = assets.Load(Assets.Boss);");
    }

    [Test]
    public async Task ApplyOnAllShouldWriteEveryName()
    {
        string[] sources = Written(AssetSources.Names, AssetSources.Using("_ = Asset.Image(\"assets/duck.png\"); _ = Asset.Image(\"assets/frog.png\"); _ = Asset.Image(\"stickers/cat.png\");"));

        CodeFixResult result = await CodeFixRunner<AssetPathAnalyzer, NamedAssetCodeFix>.RunOnAllAsync(Files(), PathWithName, "Source2.cs", sources);
        string changed = await result.ApplyAsync("Source2.cs");

        await changed.Should().Contain("_ = Assets.Duck; _ = Assets.Frog; _ = Asset.Image(\"stickers/cat.png\");");
    }

    [Test]
    public async Task RunShouldProposeNothingForAPathWithoutAFile()
    {
        CodeFixResult result = await RunAsync(PathWithoutFile, AssetSources.Names, AssetSources.Using("_ = Asset.Image(\"assets/duk.png\");"));

        await result.Actions.Should().BeEmpty();
    }

    private static ListedFiles Files() => new("assets/duck.png", "assets/frog.png");

    private static Task<CodeFixResult> RunAsync(string id, params ReadOnlySpan<string> sources)
        => CodeFixRunner<AssetPathAnalyzer, NamedAssetCodeFix>.RunAsync(Files(), id, Written(sources));

    private static string[] Written(params ReadOnlySpan<string> sources)
    {
        string[] written = [AssetSources.Framework, .. sources];
        GeneratorResult generated = GeneratorRunner<AssetFolderGenerator>.Run(Files(), written);

        return [.. written, .. generated.GeneratedFiles.Values];
    }
}
