// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Graphics;
using KappaDuck.Khaos.CodeFixes.Graphics;
using Microsoft.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Tests.Graphics;

internal sealed class UsingPushCodeFixTests
{
    [Test]
    [Arguments("canvas.Push(Transform.Identity);", "using RenderScope scope = canvas.Push(Transform.Identity);")]
    [Arguments("canvas.Push(Transform.Identity); int scope = 1; _ = scope;", "using RenderScope scope2 = canvas.Push(Transform.Identity); int scope = 1; _ = scope;")]
    public async Task ApplyShouldKeepThePushInAUsing(string body, string expected)
    {
        CodeFixResult result = await RunAsync(body);
        string changed = await result.ApplyAsync("Source0.cs");

        await changed.Should().BeEqualTo(GameSources.Draw(expected));
        await DiagnosticText.Join(KhaosFramework.Compile(changed).GetDiagnostics().Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)).Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldProposeNothingForAPushThatIsNotInABlock()
    {
        CodeFixResult result = await RunAsync("if (frame.Alpha > 0f) canvas.Push(Transform.Identity);");

        await result.Actions.Should().BeEmpty();
    }

    private static Task<CodeFixResult> RunAsync(string body) => CodeFixRunner<PushWithoutUsingAnalyzer, UsingPushCodeFix>.RunOnGameAsync("KHAOS504", GameSources.Draw(body));
}
