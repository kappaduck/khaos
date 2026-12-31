// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;
using KappaDuck.Khaos.CodeFixes.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class WrittenAssetCodeFixTests
{
    private const string Usings = """
        using KappaDuck.Khaos.Assets;

        namespace Meadow;


        """;

    [Test]
    [Arguments("\"boss.png\"", "\"assets/boss.png\"")]
    [Arguments("@\"sprites\\boss.png\"", "\"assets/sprites/boss.png\"")]
    public async Task ApplyShouldWriteTheFolderOfAPlaceholder(string path, string expected)
    {
        CodeFixResult result = await RunOnPlaceholderAsync(path);

        await (await result.ApplyAsync("Source1.cs")).Should().BeEqualTo(PlaceholderOf(expected));
    }

    [Test]
    [Arguments("\"boss.wav\"")]
    [Arguments("\"../boss.png\"")]
    [Arguments("\"assets/boss.wav\"")]
    public async Task RunShouldProposeNothingWhenTheFolderIsNotTheProblemOfAPlaceholder(string path)
    {
        CodeFixResult result = await RunOnPlaceholderAsync(path);

        await result.Actions.Should().BeEmpty();
    }

    [Test]
    [Arguments("\"pond\"", "\".pond\"")]
    [Arguments("\"level.json\"", "\".level.json\"")]
    public async Task ApplyShouldWriteTheDotOfAnExtension(string extension, string expected)
    {
        CodeFixResult result = await RunOnLoaderAsync(extension);

        await (await result.ApplyAsync("Source1.cs")).Should().BeEqualTo(LoaderOf(expected));
    }

    [Test]
    [Arguments("\"*.pond\"")]
    [Arguments("\"\"")]
    public async Task RunShouldProposeNothingForAnExtensionThatADotDoesNotMend(string extension)
    {
        CodeFixResult result = await RunOnLoaderAsync(extension);

        await result.Actions.Should().BeEmpty();
    }

    [Test]
    public async Task ApplyShouldWriteTheNamespaceOfANameThatTheGameHides()
    {
        const string member = "private readonly object _duck = {0};";
        ListedFiles files = new("assets/sprites/duck.png");
        string[] sources = AssetProject.SourcesOf(files, AssetSources.Game, AssetSources.Names, AssetSources.InGame(string.Empty, string.Format(null, member, "Assets.Sprites.Duck")));

        CodeFixResult result = await CodeFixRunner<AssetFolderAnalyzer, WrittenAssetCodeFix>.RunAsync(files, "KHAOS407", sources);

        await (await result.ApplyAsync("Source3.cs")).Should().Contain(string.Format(null, member, "Meadow.Assets.Sprites.Duck"));
    }

    private static string LoaderOf(string extension)
        => $"{Usings}public sealed class Pond;\n\n[AssetLoader({extension})]\npublic sealed class PondLoader : IAssetLoader<Pond>\n{{\n    public Pond Load(System.IO.Stream file) => new();\n}}";

    private static string PlaceholderOf(string path) => $"{Usings}[AssetFolder(\"assets\")]\n[PlaceholderImage({path}, 64, 64)]\ninternal static partial class Assets;";

    private static Task<CodeFixResult> RunOnLoaderAsync(string extension)
        => CodeFixRunner<AssetLoaderAnalyzer, WrittenAssetCodeFix>.RunAsync(new ListedFiles(), "KHAOS411", AssetSources.Framework, LoaderOf(extension));

    private static Task<CodeFixResult> RunOnPlaceholderAsync(string path)
        => CodeFixRunner<AssetFolderAnalyzer, WrittenAssetCodeFix>.RunAsync(new ListedFiles(), "KHAOS408", AssetSources.Framework, PlaceholderOf(path));
}
