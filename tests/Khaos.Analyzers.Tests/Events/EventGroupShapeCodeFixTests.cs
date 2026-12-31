// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Events;
using KappaDuck.Khaos.CodeFixes.Events;

namespace KappaDuck.Khaos.Analyzers.Tests.Events;

internal sealed class EventGroupShapeCodeFixTests
{
    private const string Usings = """
        using KappaDuck.Khaos.Events;

        namespace Meadow;


        """;

    private const string Won = "public readonly record struct Won(int Level);\n\n[CustomEvents(typeof(Won))]\n";

    [Test]
    [Arguments("public struct LevelEvents;", "public readonly partial struct LevelEvents;")]
    [Arguments("public partial struct LevelEvents;", "public readonly partial struct LevelEvents;")]
    [Arguments("public readonly struct LevelEvents;", "public readonly partial struct LevelEvents;")]
    [Arguments("struct LevelEvents;", "readonly partial struct LevelEvents;")]
    [Arguments("file readonly partial struct LevelEvents;", "internal readonly partial struct LevelEvents;")]
    public async Task ApplyShouldWriteTheWordsThatAreMissing(string group, string expected)
    {
        CodeFixResult result = await RunAsync($"{Won}{group}");

        await (await result.ApplyAsync("Source0.cs")).Should().BeEqualTo($"{Usings}{Won}{expected}");
    }

    [Test]
    [Arguments("public readonly partial struct LevelEvents<T>;")]
    [Arguments("public readonly partial record struct LevelEvents;")]
    public async Task RunShouldProposeNothingWhenTheWordsAreNotTheProblem(string group)
    {
        CodeFixResult result = await RunAsync($"{Won}{group}");

        await result.Actions.Should().BeEmpty();
    }

    private static Task<CodeFixResult> RunAsync(string source) => CodeFixRunner<CustomEventsAnalyzer, EventGroupShapeCodeFix>.RunOnGameAsync("KHAOS201", $"{Usings}{source}");
}
