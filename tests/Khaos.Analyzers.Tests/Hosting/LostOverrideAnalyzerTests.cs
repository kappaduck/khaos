// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting;

namespace KappaDuck.Khaos.Analyzers.Tests.Hosting;

internal sealed class LostOverrideAnalyzerTests
{
    private const string Usings = """
        using KappaDuck.Khaos;
        using KappaDuck.Khaos.Events;
        using KappaDuck.Khaos.Graphics;
        using KappaDuck.Khaos.Hosting;
        using KappaDuck.Khaos.Input;
        using KappaDuck.Khaos.Windowing;
        using Microsoft.Extensions.DependencyInjection;
        using Microsoft.Extensions.Hosting;
        using System;
        using System.Threading;
        using System.Threading.Tasks;

        namespace Meadow;


        """;

    [Test]
    public async Task UpdateWithoutItsParameterShouldWarnKHAOS103()
    {
        AnalyzerResult result = await RunAsync(GameWith("private void Update() { }"));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source0.cs(17,18): warning KHAOS103: nothing calls 'Update', since it is not the one of Game2D; write 'protected override void Update(GameTime time)'");
    }

    [Test]
    [Arguments("void {|KHAOS103:FixedUpdate|}() { }")]
    [Arguments("private void {|KHAOS103:Update|}(float delta) { }")]
    [Arguments("private void {|KHAOS103:update|}() { }")]
    [Arguments("private void {|KHAOS103:OnEvent|}(KeyPressed e) { }")]
    [Arguments("private async void {|KHAOS103:Update|}() => await Task.Yield();")]
    [Arguments("private int {|KHAOS103:Draw|}(int layer) => layer;")]
    public async Task MethodNamedLikeTheOneOfTheGameShouldWarnKHAOS103(string member)
    {
        Markup source = Markup.Parse(GameWith(member));

        AnalyzerResult result = await RunAsync(source.Sources[0]);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Located.Should().BeEqualTo(source.Expected);
    }

    [Test]
    [Arguments("protected override void Update(GameTime time) { }")]
    [Arguments("protected override void Update(GameTime time) => Update(1f); private void Update(float delta) { }")]
    [Arguments("protected override void Initialize() => Array.ForEach(new[] { 1 }, Draw); private void Draw(int layer) { }")]
    [Arguments("public void Update() { }")]
    [Arguments("protected void Update() { }")]
    [Arguments("private static void Update() { }")]
    [Arguments("private void NewGame() { }")]
    [Arguments("private new void Initialize() { }")]
    public async Task MethodThatIsCalledOrSeenElsewhereShouldReportNothing(string members)
    {
        AnalyzerResult result = await RunAsync(GameWith(members));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    [Test]
    public async Task ClassThatIsNotAGameShouldReportNothing()
    {
        AnalyzerResult result = await RunAsync($$"""{{Usings}}public sealed class Duck { private void Update() { } }""");

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    private static string GameWith(string members) => $$"""
        {{Usings}}public class Pond() : Game2D(320, 180)
        {
            {{members}}

            protected override void Draw(Canvas canvas, Frame frame)
            {
            }
        }
        """;

    private static Task<AnalyzerResult> RunAsync(string source) => AnalyzerRunner<LostOverrideAnalyzer>.RunAsync(KhaosFramework.Compile(source));
}
