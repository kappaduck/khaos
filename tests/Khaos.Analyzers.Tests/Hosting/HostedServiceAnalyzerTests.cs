// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting;

namespace KappaDuck.Khaos.Analyzers.Tests.Hosting;

internal sealed class HostedServiceAnalyzerTests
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
    public async Task HostedServiceOfAGameShouldWarnKHAOS106()
    {
        AnalyzerResult result = await RunAsync("KhaosApplicationBuilder builder = KhaosApplication.CreateBuilder(args); builder.Services.AddHostedService<Presence>();");

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source0.cs(19,98): warning KHAOS106: Khaos does not start the hosted services, so nothing runs this one; start its work from the game");
    }

    [Test]
    [Arguments("KhaosApplication.CreateBuilder(args).Services.AddSingleton<Presence>().AddHostedService<Presence>();")]
    [Arguments("KhaosApplication.CreateBuilder(args).Services.AddHostedService(static _ => new Presence());")]
    public async Task HostedServiceOfAnyFormShouldWarnKHAOS106(string body)
    {
        AnalyzerResult result = await RunAsync(body);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEqualTo("KHAOS106");
    }

    [Test]
    [Arguments("KhaosApplication.CreateBuilder(args).Services.AddSingleton<Presence>();")]
    [Arguments("new ServiceCollection().AddHostedService<Presence>();")]
    public async Task OtherServicesShouldReportNothing(string body)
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

    private static Task<AnalyzerResult> RunAsync(string body) => AnalyzerRunner<HostedServiceAnalyzer>.RunAsync(KhaosFramework.Compile(ProgramWith(body)));
}
