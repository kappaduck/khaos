// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting;

namespace KappaDuck.Khaos.Analyzers.Tests.Hosting;

internal sealed class ServiceTooEarlyAnalyzerTests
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
    public async Task PropertyReadInTheConstructorShouldWarnKHAOS102()
    {
        AnalyzerResult result = await RunAsync("Window.Title = \"Pond\";");

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source0.cs(19,9): warning KHAOS102: 'Window' is not ready in the constructor of 'Pond'; use it from Initialize on");
    }

    [Test]
    public async Task EveryPropertyThatTheRealGameGivesLaterShouldWarnKHAOS102()
    {
        AnalyzerResult result = await RunAsync("_ = (Actions, Assets, Clock, Gamepads, Keyboard, Mouse, Window); _ = Players.Length;");

        await result.CompilationErrors.Should().BeEmpty();
        await result.Diagnostics.Length.Should().BeEqualTo(8);
    }

    [Test]
    [Arguments("Background = Color.Red; _ = Bounds; Exit();")]
    [Arguments("Action later = () => Window.Title = \"Pond\"; _ = later;")]
    [Arguments("void Later() => Window.Title = \"Pond\"; Action later = Later; _ = later;")]
    [Arguments("_ = nameof(Window);")]
    public async Task WhatIsReadyOrReadLaterShouldReportNothing(string body)
    {
        AnalyzerResult result = await RunAsync(body);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    [Test]
    public async Task PropertyReadInInitializeShouldReportNothing()
    {
        AnalyzerResult result = await AnalyzerRunner<ServiceTooEarlyAnalyzer>.RunAsync(KhaosFramework.Compile(GameWith("protected override void Initialize() => Window.Title = \"Pond\";")));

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

    private static Task<AnalyzerResult> RunAsync(string body) => AnalyzerRunner<ServiceTooEarlyAnalyzer>.RunAsync(KhaosFramework.Compile($$"""
        {{Usings}}public class Pond : Game2D
        {
            public Pond() : base(320, 180)
            {
                {{body}}
            }

            protected override void Draw(Canvas canvas, Frame frame)
            {
            }
        }
        """));
}
