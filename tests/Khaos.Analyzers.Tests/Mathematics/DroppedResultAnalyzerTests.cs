// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Mathematics;

namespace KappaDuck.Khaos.Analyzers.Tests.Mathematics;

internal sealed class DroppedResultAnalyzerTests
{
    [Test]
    public async Task ResultThatIsDroppedShouldWarnKHAOS502()
    {
        AnalyzerResult result = await RunAsync(GameSources.Draw("_area.Offset(new Vector2(5f, 0f));"));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source0.cs(20,15): warning KHAOS502: 'Offset' changes nothing by itself, it gives a new Rect; keep what it gives");
    }

    [Test]
    [Arguments("_box.Position.{|KHAOS502:MoveTowards|}(Goal, 3f);")]
    [Arguments("Color.Red.{|KHAOS502:WithOpacity|}(0.5f);")]
    [Arguments("Point.{|KHAOS502:Lerp|}(Goal, _box.Position, 0.5f);")]
    [Arguments("_speed.{|KHAOS502:ClampLength|}(3f);")]
    [Arguments("_area.{|KHAOS502:Contains|}(Goal);")]
    public async Task ResultOfEveryValueThatIsDroppedShouldWarnKHAOS502(string body)
    {
        Markup source = Markup.Parse(GameSources.Draw(body));

        AnalyzerResult result = await RunAsync(source.Sources[0]);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Located.Should().BeEqualTo(source.Expected);
    }

    [Test]
    [Arguments("_area = _area.Offset(new Vector2(5f, 0f));")]
    [Arguments("canvas.Fill(_area.Offset(new Vector2(5f, 0f)), Color.Red);")]
    [Arguments("_ = _area.Offset(new Vector2(5f, 0f));")]
    [Arguments("Color.TryFromHex(\"#FF0000\", out Color red); canvas.Clear(red);")]
    [Arguments("canvas.Clear(Color.Red);")]
    [Arguments("Math.Max(1, 2);")]
    [Arguments("CellEnumerator cells = new RectI(0, 0, 2, 2).Cells; cells.MoveNext();")]
    public async Task ResultThatIsKeptOrOfAnotherKindShouldReportNothing(string body)
    {
        AnalyzerResult result = await RunAsync(GameSources.Draw(body));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    private static Task<AnalyzerResult> RunAsync(string source) => AnalyzerRunner<DroppedResultAnalyzer>.RunAsync(KhaosFramework.Compile(source));
}
