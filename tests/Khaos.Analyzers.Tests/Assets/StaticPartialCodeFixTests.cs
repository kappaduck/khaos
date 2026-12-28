// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;
using KappaDuck.Khaos.CodeFixes.Assets;

namespace KappaDuck.Khaos.Analyzers.Tests.Assets;

internal sealed class StaticPartialCodeFixTests
{
    private const string Usings = """
        using KappaDuck.Khaos.Assets;

        namespace Meadow;


        """;

    [Test]
    [Arguments("internal static class Assets;", "internal static partial class Assets;")]
    [Arguments("internal partial class Assets;", "internal static partial class Assets;")]
    [Arguments("public sealed class Assets;", "public static partial class Assets;")]
    [Arguments("internal abstract partial class Assets;", "internal static partial class Assets;")]
    [Arguments("class Assets;", "static partial class Assets;")]
    [Arguments("file static partial class Assets;", "internal static partial class Assets;")]
    public async Task ApplyShouldWriteTheWordsThatAreMissing(string declaration, string expected)
    {
        CodeFixResult result = await RunAsync($"{Usings}// The pictures.\n[AssetFolder(\"assets\")]\n{declaration}");

        await (await result.ApplyAsync("Source1.cs")).Should().BeEqualTo($"{Usings}// The pictures.\n[AssetFolder(\"assets\")]\n{expected}");
    }

    [Test]
    [Arguments("[AssetFolder(\"assets\")] internal static class Assets<T>;")]
    [Arguments("[AssetFolder(\"art\")] internal static partial class Assets;")]
    [Arguments("internal static class Game { [AssetFolder(\"assets\")] internal static class Assets; }")]
    public async Task RunShouldProposeNothingWhenTheWordsAreNotTheProblem(string declaration)
    {
        CodeFixResult result = await RunAsync($"{Usings}{declaration}");

        await result.Actions.Should().BeEmpty();
    }

    private static Task<CodeFixResult> RunAsync(string source)
        => CodeFixRunner<AssetFolderAnalyzer, StaticPartialCodeFix>.RunAsync(new ListedFiles(), "KHAOS012", AssetSources.Framework, source);
}
