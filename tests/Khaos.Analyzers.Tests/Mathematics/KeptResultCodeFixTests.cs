// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Mathematics;
using KappaDuck.Khaos.CodeFixes.Mathematics;

namespace KappaDuck.Khaos.Analyzers.Tests.Mathematics;

internal sealed class KeptResultCodeFixTests
{
    [Test]
    [Arguments("_area.Offset(new Vector2(5f, 0f));", "_area = _area.Offset(new Vector2(5f, 0f));")]
    [Arguments("_box.Position.MoveTowards(Goal, 3f);", "_box.Position = _box.Position.MoveTowards(Goal, 3f);")]
    [Arguments("_speed.ClampLength(3f);", "_speed = _speed.ClampLength(3f);")]
    [Arguments("Rect area = _home; area.Grow(3f); canvas.Fill(area, Color.Red);", "Rect area = _home; area = area.Grow(3f); canvas.Fill(area, Color.Red);")]
    public async Task ApplyShouldKeepTheResultWhereTheValueWas(string body, string expected)
    {
        CodeFixResult result = await RunAsync(body);

        await (await result.ApplyAsync("Source0.cs")).Should().BeEqualTo(GameSources.Draw(expected));
    }

    [Test]
    [Arguments("_home.Offset(new Vector2(5f, 0f));")]
    [Arguments("Goal.MoveTowards(_box.Position, 3f);")]
    [Arguments("Color.Red.WithOpacity(0.5f);")]
    [Arguments("_area.Contains(Goal);")]
    [Arguments("Point.Lerp(Goal, _box.Position, 0.5f);")]
    public async Task RunShouldProposeNothingWhenNothingCanKeepTheResult(string body)
    {
        CodeFixResult result = await RunAsync(body);

        await result.Actions.Should().BeEmpty();
    }

    private static Task<CodeFixResult> RunAsync(string body) => CodeFixRunner<DroppedResultAnalyzer, KeptResultCodeFix>.RunOnGameAsync("KHAOS502", GameSources.Draw(body));
}
