// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting;
using KappaDuck.Khaos.CodeFixes.Hosting;

namespace KappaDuck.Khaos.Analyzers.Tests.Hosting;

internal sealed class OverrideCodeFixTests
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
    [Arguments("private void Update() { }", "protected override void Update(GameTime time) { }")]
    [Arguments("void update() { }", "protected override void Update(GameTime time) { }")]
    [Arguments("private void OnEvent() => Exit();", "protected override void OnEvent(Event e) => Exit();")]
    [Arguments("private async void Update() => await Task.Yield();", "protected override async void Update(GameTime time) => await Task.Yield();")]
    public async Task ApplyShouldWriteTheOneOfTheGame(string member, string expected)
    {
        CodeFixResult result = await RunAsync(member);

        await (await result.ApplyAsync("Source0.cs")).Should().BeEqualTo(GameWith(expected));
    }

    [Test]
    [Arguments("private void Update(float delta) { }")]
    [Arguments("private int Update() => 1;")]
    [Arguments("protected override void Update(GameTime time) { } private void Update() { }")]
    public async Task RunShouldProposeNothingWhenTheCodeInsideWouldBreak(string members)
    {
        CodeFixResult result = await RunAsync(members);

        await result.Actions.Should().BeEmpty();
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

    private static Task<CodeFixResult> RunAsync(string members) => CodeFixRunner<LostOverrideAnalyzer, OverrideCodeFix>.RunOnGameAsync("KHAOS103", GameWith(members));
}
