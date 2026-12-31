// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Graphics;

namespace KappaDuck.Khaos.Analyzers.Tests.Graphics;

internal sealed class ColorWithoutAlphaAnalyzerTests
{
    [Test]
    public async Task SixDigitsShouldWarnKHAOS501()
    {
        AnalyzerResult result = await RunAsync("canvas.Clear(Color.FromHex(0xFF0000));");

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source0.cs(20,36): warning KHAOS501: '0xFF0000' has no alpha, so each channel takes the place of the next one; write '0xFF0000FF' for an opaque color");
    }

    [Test]
    [Arguments("0XFF0000", "0XFF0000FF")]
    [Arguments("0xff_00_00", "0xff_00_00_FF")]
    [Arguments("0x6495EDu", "0x6495EDFFu")]
    public async Task SixDigitsOfAnyFormShouldGiveTheSameFormInTheMessage(string number, string expected)
    {
        AnalyzerResult result = await RunAsync($"canvas.Clear(Color.FromHex({number}));");

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().Contain($"write '{expected}'");
    }

    [Test]
    [Arguments("Color.FromHex(0xFF0000FF)")]
    [Arguments("Color.FromHex(0x00FF00FF)")]
    [Arguments("Color.FromHex(\"#FF0000\")")]
    [Arguments("Color.FromHex(\"0xFF0000\"[2..])")]
    [Arguments("Color.FromHex(255)")]
    [Arguments("Color.FromHex(0xFF)")]
    [Arguments("Color.FromHex((uint)Environment.TickCount)")]
    public async Task ColorWithItsAlphaOrThatIsNotWrittenShouldReportNothing(string color)
    {
        AnalyzerResult result = await RunAsync($"canvas.Clear({color});");

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    private static Task<AnalyzerResult> RunAsync(string body) => AnalyzerRunner<ColorWithoutAlphaAnalyzer>.RunAsync(KhaosFramework.Compile(GameSources.Draw(body)));
}
