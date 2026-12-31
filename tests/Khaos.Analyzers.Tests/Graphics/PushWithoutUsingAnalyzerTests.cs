// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Graphics;

namespace KappaDuck.Khaos.Analyzers.Tests.Graphics;

internal sealed class PushWithoutUsingAnalyzerTests
{
    [Test]
    public async Task PushAloneShouldWarnKHAOS504()
    {
        AnalyzerResult result = await RunAsync("canvas.Push(Transform.Identity);");

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source0.cs(20,9): warning KHAOS504: what 'Push' gives is not disposed, so what it pushed never ends; write it in a 'using'");
    }

    [Test]
    [Arguments("{|KHAOS504:canvas.Push(new Camera2D(new SizeI(320, 180)))|};")]
    [Arguments("if (frame.Alpha > 0f) {|KHAOS504:canvas.Push(Transform.Identity)|};")]
    public async Task PushThatIsDroppedShouldWarnKHAOS504(string body)
    {
        Markup source = Markup.Parse(GameSources.Draw(body));

        AnalyzerResult result = await AnalyzerRunner<PushWithoutUsingAnalyzer>.RunAsync(KhaosFramework.Compile(source.Sources[0]));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Located.Should().BeEqualTo(source.Expected);
    }

    [Test]
    [Arguments("using (canvas.Push(Transform.Identity)) canvas.Draw(_box);")]
    [Arguments("using RenderScope scope = canvas.Push(Transform.Identity);")]
    [Arguments("RenderScope scope = canvas.Push(Transform.Identity); scope.Dispose();")]
    [Arguments("_ = canvas.Push(Transform.Identity);")]
    [Arguments("new System.Collections.Generic.Stack<int>().Push(1);")]
    public async Task PushThatIsKeptShouldReportNothing(string body)
    {
        AnalyzerResult result = await RunAsync(body);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    private static Task<AnalyzerResult> RunAsync(string body) => AnalyzerRunner<PushWithoutUsingAnalyzer>.RunAsync(KhaosFramework.Compile(GameSources.Draw(body)));
}
