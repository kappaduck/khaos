// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Input;
using KappaDuck.Khaos.CodeFixes.Input;

namespace KappaDuck.Khaos.Analyzers.Tests.Input;

internal sealed class ActionKindCodeFixTests
{
    [Test]
    public async Task RunShouldProposeTheThreeKindsForAnActionWithoutOne()
    {
        CodeFixResult result = await RunAsync(ControlsWith("    Jump,"));

        await result.Titles.Should().BeEqualTo("""
            Mark 'Jump' as a [Button]
            Mark 'Jump' as a [Axis]
            Mark 'Jump' as a [Stick]
            """.ReplaceLineEndings());
    }

    [Test]
    [Arguments("    Jump,", "    [Button]\n    Jump,")]
    [Arguments("    [System.Obsolete]\n    Jump,", "    [Button]\n    [System.Obsolete]\n    Jump,")]
    [Arguments("    [Axis] Turn, Jump,", "    [Axis] Turn, [Button] Jump,")]
    public async Task ApplyShouldWriteTheKindAboveTheAction(string actions, string expected)
    {
        CodeFixResult result = await RunAsync(ControlsWith(actions));

        await (await result.ApplyAsync("Source0.cs")).Should().BeEqualTo(ControlsWith(expected));
    }

    [Test]
    [Arguments("    [Button(Scancode.Space)]\n    [Stick(GamepadStick.Left)]\n    Jump,", "    [Button(Scancode.Space)]\n    Jump,")]
    [Arguments("    [Stick, Button(Scancode.Space)]\n    Jump,", "    [Button(Scancode.Space)]\n    Jump,")]
    public async Task ApplyShouldKeepOneKindOfAnActionThatHasTwo(string action, string expected)
    {
        CodeFixResult result = await RunAsync(ControlsWith(action));

        await (await result.ApplyAsync("Source0.cs")).Should().BeEqualTo(ControlsWith(expected));
        await result.Titles.Should().BeEqualTo("""
            Keep 'Jump' as a [Button]
            Keep 'Jump' as a [Stick]
            """.ReplaceLineEndings());
    }

    private static string ControlsWith(string actions) => $"using KappaDuck.Khaos.Input;\n\nnamespace Meadow;\n\n[InputActions]\npublic enum Controls\n{{\n{actions}\n}}\n";

    private static Task<CodeFixResult> RunAsync(string source) => CodeFixRunner<InputActionsAnalyzer, ActionKindCodeFix>.RunOnGameAsync("KHAOS303", source);
}
