// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;
using KappaDuck.Khaos.CodeFixes.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class DrawnPlaceholderCodeFixTests
{
    private const string Usings = """
        using KappaDuck.Khaos.Assets;

        namespace Meadow;


        """;

    [Test]
    [Arguments("[AssetFolder(\"assets\")]\n[PlaceholderImage(\"assets/boss.png\", 64, 64)]\n", "[AssetFolder(\"assets\")]\n")]
    [Arguments("// The pictures.\n[PlaceholderImage(\"assets/boss.png\", 64, 64)]\n[AssetFolder(\"assets\")]\n", "// The pictures.\n[AssetFolder(\"assets\")]\n")]
    [Arguments("[AssetFolder(\"assets\")] [PlaceholderImage(\"assets/boss.png\", 64, 64)] ", "[AssetFolder(\"assets\")] ")]
    [Arguments("[AssetFolder(\"assets\"), PlaceholderImage(\"assets/boss.png\", 64, 64)]\n", "[AssetFolder(\"assets\")]\n")]
    [Arguments("[PlaceholderImage(\"assets/boss.png\", 64, 64), AssetFolder(\"assets\")]\n", "[AssetFolder(\"assets\")]\n")]
    public async Task ApplyShouldRemoveOnlyThePlaceholder(string attributes, string expected)
    {
        const string declaration = "internal static partial class Assets;";

        CodeFixResult result = await CodeFixRunner<AssetFolderAnalyzer, DrawnPlaceholderCodeFix>.RunAsync(new ListedFiles("assets/boss.png"), "KHAOS017", AssetSources.Framework, $"{Usings}{attributes}{declaration}");

        await (await result.ApplyAsync("Source1.cs")).Should().BeEqualTo($"{Usings}{expected}{declaration}");
    }

    [Test]
    public async Task ApplyShouldRemoveTheWholeLineOfAnIndentedPlaceholder()
    {
        const string names = """
            namespace Meadow
            {
                [KappaDuck.Khaos.Assets.AssetFolder("assets")]
                [KappaDuck.Khaos.Assets.PlaceholderImage("assets/boss.png", 64, 64)]
                internal static partial class Assets;
            }
            """;

        CodeFixResult result = await CodeFixRunner<AssetFolderAnalyzer, DrawnPlaceholderCodeFix>.RunAsync(new ListedFiles("assets/boss.png"), "KHAOS017", AssetSources.Framework, names);
        string changed = await result.ApplyAsync("Source1.cs");

        await changed.Should().BeEqualTo("""
            namespace Meadow
            {
                [KappaDuck.Khaos.Assets.AssetFolder("assets")]
                internal static partial class Assets;
            }
            """);
    }

    [Test]
    [Arguments("[PlaceholderImage(\"assets/boss.png\", 64, 64), PlaceholderImage(\"assets/frog.png\", 16, 16)]\n[AssetFolder(\"assets\")]\n", "[AssetFolder(\"assets\")]\n")]
    [Arguments("[PlaceholderImage(\"assets/boss.png\", 64, 64), PlaceholderImage(\"assets/frog.png\", 16, 16), AssetFolder(\"assets\")]\n", "[AssetFolder(\"assets\")]\n")]
    [Arguments("[AssetFolder(\"assets\"), PlaceholderImage(\"assets/boss.png\", 64, 64), PlaceholderImage(\"assets/frog.png\", 16, 16)]\n", "[AssetFolder(\"assets\")]\n")]
    [Arguments("[PlaceholderImage(\"assets/boss.png\", 64, 64), AssetFolder(\"assets\"), PlaceholderImage(\"assets/frog.png\", 16, 16)]\n", "[AssetFolder(\"assets\")]\n")]
    public async Task ApplyOnAllShouldRemoveThePlaceholdersOfOneList(string attributes, string expected)
    {
        const string declaration = "internal static partial class Assets;";
        ListedFiles files = new("assets/boss.png", "assets/frog.png");

        CodeFixResult result = await CodeFixRunner<AssetFolderAnalyzer, DrawnPlaceholderCodeFix>.RunOnAllAsync(files, "KHAOS017", "Source1.cs", AssetSources.Framework, $"{Usings}{attributes}{declaration}");

        await (await result.ApplyAsync("Source1.cs")).Should().BeEqualTo($"{Usings}{expected}{declaration}");
    }

    [Test]
    public async Task ApplyOnAllShouldRemoveEveryPlaceholderThatIsDrawn()
    {
        const string names = Usings + """
            [AssetFolder("assets")]
            [PlaceholderImage("assets/boss.png", 64, 64)]
            [PlaceholderImage("assets/crab.png", 32, 32)]
            [PlaceholderImage("assets/frog.png", 16, 16)]
            internal static partial class Assets;
            """;

        ListedFiles files = new("assets/boss.png", "assets/frog.png");

        CodeFixResult result = await CodeFixRunner<AssetFolderAnalyzer, DrawnPlaceholderCodeFix>.RunOnAllAsync(files, "KHAOS017", "Source1.cs", AssetSources.Framework, names);

        await (await result.ApplyAsync("Source1.cs")).Should().BeEqualTo(Usings + """
            [AssetFolder("assets")]
            [PlaceholderImage("assets/crab.png", 32, 32)]
            internal static partial class Assets;
            """);
    }
}
