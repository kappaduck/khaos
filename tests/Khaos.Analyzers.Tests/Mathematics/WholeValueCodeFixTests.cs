// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Mathematics;
using KappaDuck.Khaos.CodeFixes.Mathematics;
using Microsoft.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Tests.Mathematics;

internal sealed class WholeValueCodeFixTests
{
    [Test]
    [Arguments("_box.Position.X += 5f;", "_box.Position += new Vector2(5f, 0f);")]
    [Arguments("_box.Position.Y -= 2f * 3f;", "_box.Position -= new Vector2(0f, 2f * 3f);")]
    [Arguments("_box.Position.X = 5f;", "_box.Position = _box.Position with { X = 5f };")]
    [Arguments("_box.Scale.X += 2f;", "_box.Scale += new Vector2(2f, 0f);")]
    [Arguments("_box.Scale.X *= 2f;", "_box.Scale = _box.Scale with { X = _box.Scale.X * 2f };")]
    [Arguments("_area.Width -= 1f + 2f;", "_area = _area with { Width = _area.Width - (1f + 2f) };")]
    [Arguments("Color tint = Color.Red; tint.R = 5; canvas.Clear(tint);", "Color tint = Color.Red; tint = tint with { R = 5 }; canvas.Clear(tint);")]
    public async Task ApplyShouldGiveAWholeValueThatCompiles(string body, string expected)
    {
        CodeFixResult result = await RunAsync(body);
        string changed = await result.ApplyAsync("Source0.cs");

        await changed.Should().BeEqualTo(GameSources.Draw(expected));
        await DiagnosticText.Join(KhaosFramework.Compile(changed).GetDiagnostics().Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)).Should().BeEmpty();
    }

    [Test]
    [Arguments("_home.X = 5f;")]
    [Arguments("Goal.X = 5f;")]
    [Arguments("float x = _box.Position.X = 5f; _ = x;")]
    public async Task RunShouldProposeNothingWhenTheValueCannotBeGiven(string body)
    {
        CodeFixResult result = await RunAsync(body);

        await result.Actions.Should().BeEmpty();
    }

    private static Task<CodeFixResult> RunAsync(string body) => CodeFixRunner<LoneCoordinateAnalyzer, WholeValueCodeFix>.RunOnGameAsync("KHAOS503", GameSources.Draw(body));
}
