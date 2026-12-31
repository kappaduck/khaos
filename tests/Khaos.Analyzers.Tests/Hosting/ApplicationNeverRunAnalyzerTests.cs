// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting;

namespace KappaDuck.Khaos.Analyzers.Tests.Hosting;

internal sealed class ApplicationNeverRunAnalyzerTests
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
    public async Task BuildAloneShouldWarnKHAOS105()
    {
        AnalyzerResult result = await RunAsync("KhaosApplication.CreateBuilder(args).Build<Pond>();");

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source0.cs(19,46): warning KHAOS105: 'Build' only prepares the game, and nothing runs it; add '.Run()'");
    }

    [Test]
    [Arguments("KhaosApplication.CreateBuilder(args).Build<Pond>().Run();")]
    [Arguments("KhaosApplication application = KhaosApplication.CreateBuilder(args).Build<Pond>(); application.Run();")]
    [Arguments("_ = KhaosApplication.CreateBuilder(args).Build<Pond>();")]
    [Arguments("KhaosApplication.CreateBuilder(args);")]
    public async Task ApplicationThatIsKeptShouldReportNothing(string body)
    {
        AnalyzerResult result = await RunAsync(body);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    private static string ProgramWith(string body) => $$"""
        {{Usings}}public static class Program
        {
            public static void Start(string[] args)
            {
                {{body}}
            }
        }

        public sealed class Pond() : Game2D(320, 180)
        {
            protected override void Draw(Canvas canvas, Frame frame)
            {
            }
        }

        public sealed class Presence : BackgroundService
        {
            protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.CompletedTask;
        }
        """;

    private static Task<AnalyzerResult> RunAsync(string body) => AnalyzerRunner<ApplicationNeverRunAnalyzer>.RunAsync(KhaosFramework.Compile(ProgramWith(body)));
}
