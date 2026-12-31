// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Events;
using KappaDuck.Khaos.CodeFixes.Events;

namespace KappaDuck.Khaos.Analyzers.Tests.Events;

internal sealed class DuplicateEventCodeFixTests
{
    private const string Usings = """
        using KappaDuck.Khaos.Events;

        namespace Meadow;


        """;

    private const string Declarations = "public readonly record struct Won(int Level);\n\npublic readonly record struct Lost(int Level);\n\n";
    private const string Group = "\npublic readonly partial struct LevelEvents;";

    [Test]
    [Arguments("[CustomEvents(typeof(Won), typeof(Won))]", "[CustomEvents(typeof(Won))]")]
    [Arguments("[CustomEvents(typeof(Won), typeof(Won), typeof(Lost))]", "[CustomEvents(typeof(Won), typeof(Lost))]")]
    [Arguments("[CustomEvents(typeof(Won), typeof(Lost), typeof(Won))]", "[CustomEvents(typeof(Won), typeof(Lost))]")]
    public async Task ApplyShouldRemoveTheSecondOne(string attribute, string expected)
    {
        CodeFixResult result = await RunAsync($"{Usings}{Declarations}{attribute}{Group}");

        await (await result.ApplyAsync("Source0.cs")).Should().BeEqualTo($"{Usings}{Declarations}{expected}{Group}");
    }

    [Test]
    public async Task RunShouldProposeNothingForTwoEventsOfOneName()
    {
        CodeFixResult result = await RunAsync("""
            using KappaDuck.Khaos.Events;

            namespace Meadow.Menu { public readonly record struct Started; }

            namespace Meadow.Play { public readonly record struct Started; }

            namespace Meadow
            {
                [CustomEvents(typeof(Menu.Started), typeof(Play.Started))]
                public readonly partial struct MeadowEvents;
            }
            """);

        await result.Actions.Should().BeEmpty();
    }

    private static Task<CodeFixResult> RunAsync(string source) => CodeFixRunner<CustomEventsAnalyzer, DuplicateEventCodeFix>.RunOnGameAsync("KHAOS204", source);
}
