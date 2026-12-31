// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Events;
using KappaDuck.Khaos.CodeFixes.Events;

namespace KappaDuck.Khaos.Analyzers.Tests.Events;

internal sealed class EventShapeCodeFixTests
{
    private const string Usings = """
        using KappaDuck.Khaos.Events;

        namespace Meadow;


        """;

    private const string Group = "\n\n[CustomEvents(typeof(Won))]\npublic readonly partial struct LevelEvents;";

    [Test]
    [Arguments("public record struct Won(int Level);", "public readonly record struct Won(int Level);")]
    [Arguments("public record Won(int Level);", "public readonly record struct Won(int Level);")]
    [Arguments("public sealed record class Won(int Level);", "public readonly record struct Won(int Level);")]
    [Arguments("public partial record struct Won(int Level);", "public readonly partial record struct Won(int Level);")]
    public async Task ApplyShouldDeclareAReadOnlyRecordStruct(string declaration, string expected)
    {
        CodeFixResult result = await RunAsync(declaration);

        await (await result.ApplyAsync("Source0.cs")).Should().BeEqualTo($"{Usings}{expected}{Group}");
    }

    [Test]
    [Arguments("public class Won;")]
    [Arguments("public struct Won { public int Level; }")]
    [Arguments("internal readonly record struct Won(int Level);")]
    [Arguments("public readonly record struct Won(int[] Levels);")]
    [Arguments("public record Ended; public record Won(int Level) : Ended;")]
    public async Task RunShouldProposeNothingWhenTheShapeIsNotAWordAway(string declaration)
    {
        CodeFixResult result = await RunAsync(declaration);

        await result.Actions.Should().BeEmpty();
    }

    private static Task<CodeFixResult> RunAsync(string declaration) => CodeFixRunner<CustomEventsAnalyzer, EventShapeCodeFix>.RunOnGameAsync("KHAOS203", $"{Usings}{declaration}{Group}");
}
