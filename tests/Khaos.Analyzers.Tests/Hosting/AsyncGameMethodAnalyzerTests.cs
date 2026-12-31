// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting;

namespace KappaDuck.Khaos.Analyzers.Tests.Hosting;

internal sealed class AsyncGameMethodAnalyzerTests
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
    public async Task AsyncVoidMethodOfTheGameShouldWarnKHAOS104()
    {
        AnalyzerResult result = await RunAsync(GameWith("protected override async void Initialize() => await Task.Yield();"));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source0.cs(17,35): warning KHAOS104: 'Initialize' is async void, so what follows its first await leaves the thread of the game; do the work in a method that returns a Task, and send what it gives with EventQueue.TryPush");
    }

    [Test]
    [Arguments("protected override async void Update(GameTime time) => await Task.Yield();")]
    [Arguments("protected override async void OnEvent(Event e) => await Task.Yield();")]
    public async Task EveryAsyncMethodOfTheGameShouldWarnKHAOS104(string member)
    {
        AnalyzerResult result = await RunAsync(GameWith(member));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEqualTo("KHAOS104");
    }

    [Test]
    [Arguments("protected override void Initialize() => _ = LoadAsync(); private async Task LoadAsync() => await Task.Yield();")]
    [Arguments("private async void Blink() => await Task.Yield();")]
    public async Task OtherMethodsShouldReportNothing(string members)
    {
        AnalyzerResult result = await RunAsync(GameWith(members));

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

    private static Task<AnalyzerResult> RunAsync(string source) => AnalyzerRunner<AsyncGameMethodAnalyzer>.RunAsync(KhaosFramework.Compile(source));
}
