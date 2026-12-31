// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Mathematics;

namespace KappaDuck.Khaos.Analyzers.Tests.Mathematics;

internal sealed class LoneCoordinateAnalyzerTests
{
    [Test]
    public async Task CoordinateOfAPositionShouldReportKHAOS503BesideCS8852()
    {
        AnalyzerResult result = await RunAsync(GameSources.Draw("_box.Position.X += 5f;"));

        await result.CompilationErrors.Should().Contain("CS8852");
        await result.Reported.Should().BeEqualTo("Source0.cs(20,9): error KHAOS503: '_box.Position.X' cannot be set alone; give '_box.Position' a whole new value");
    }

    [Test]
    [Arguments("{|KHAOS503:_box.Position.Y|} = 5f;")]
    [Arguments("{|KHAOS503:_box.Scale.X|} *= 2f;")]
    [Arguments("{|KHAOS503:_area.Width|} -= 5f;")]
    [Arguments("Color tint = Color.Red; {|KHAOS503:tint.R|} = 5;")]
    public async Task PartOfEveryValueShouldReportKHAOS503(string body)
    {
        Markup source = Markup.Parse(GameSources.Draw(body));

        AnalyzerResult result = await RunAsync(source.Sources[0]);

        await result.Located.Should().BeEqualTo(source.Expected);
    }

    [Test]
    [Arguments("_speed.X += 5f;")]
    [Arguments("_box.Position += new Vector2(5f, 0f);")]
    [Arguments("_box.Position = _box.Position with { X = 5f };")]
    [Arguments("_box.Rotation = Angle.Zero;")]
    public async Task WholeValueOrVariableShouldReportNothing(string body)
    {
        AnalyzerResult result = await RunAsync(GameSources.Draw(body));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    private static Task<AnalyzerResult> RunAsync(string source) => AnalyzerRunner<LoneCoordinateAnalyzer>.RunAsync(KhaosFramework.Compile(source));
}
