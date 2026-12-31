// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;
using KappaDuck.Khaos.CodeFixes.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class KeepAssetCodeFixTests
{
    [Test]
    [Arguments("assets/levels/harbor.png", "[KeepAsset(\"assets/levels\")]")]
    [Arguments("assets/ball.png", "[KeepAsset(\"assets\")]")]
    public async Task ApplyShouldKeepTheFolderOfTheFiles(string file, string expected)
    {
        const string before = "using KappaDuck.Khaos.Assets;\n\nnamespace Meadow;\n\n[AssetFolder(\"assets\")]\n";
        const string declaration = "internal static partial class Assets;";

        ListedFiles files = new(file);

        CodeFixResult result = await CodeFixRunner<UnusedAssetAnalyzer, KeepAssetCodeFix>.RunAsync(files, "KHAOS414", AssetProject.SourcesOf(files, $"{before}{declaration}"));

        await (await result.ApplyAsync("Source1.cs")).Should().BeEqualTo($"{before}{expected}\n{declaration}");
    }
}
