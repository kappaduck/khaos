// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting;
using KappaDuck.Khaos.CodeFixes.Hosting;
using Microsoft.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Tests.Hosting;

internal sealed class RedundantServiceCodeFixTests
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

    private const string DrawNothing = """
            protected override void Draw(Canvas canvas, Frame frame)
            {
            }
        }
        """;

    [Test]
    public async Task ApplyShouldUseThePropertyInPlaceOfTheParameter()
    {
        const string Game = """
            public sealed class Pond(string player, Window window) : Game2D(320, 180)
            {
                protected override void Initialize() => window.Title = player;


            """;

        const string Expected = """
            public sealed class Pond(string player) : Game2D(320, 180)
            {
                protected override void Initialize() => Window.Title = player;


            """;

        CodeFixResult result = await RunAsync(Game);
        string changed = await result.ApplyAsync("Source0.cs");

        await changed.Should().BeEqualTo($"{Usings}{Expected}{DrawNothing}");
        await ErrorsOf(changed).Should().BeEmpty();
    }

    [Test]
    public async Task ApplyShouldRemoveTheFieldThatOnlyKeptTheParameter()
    {
        const string Game = """
            public sealed class Pond(Window window, string player) : Game2D(320, 180)
            {
                private readonly Window _window = window;

                private readonly string _player = player;

                protected override void Initialize() => _window.Title = _player + this._window.Title;


            """;

        const string Expected = """
            public sealed class Pond(string player) : Game2D(320, 180)
            {
                private readonly string _player = player;

                protected override void Initialize() => Window.Title = _player + this.Window.Title;


            """;

        CodeFixResult result = await RunAsync(Game);
        string changed = await result.ApplyAsync("Source0.cs");

        await changed.Should().BeEqualTo($"{Usings}{Expected}{DrawNothing}");
        await ErrorsOf(changed).Should().BeEmpty();
    }

    [Test]
    public async Task ApplyShouldRemoveTheLineOfAConstructorThatKeptTheParameter()
    {
        const string Game = """
            public sealed class Pond : Game2D
            {
                private readonly Window _window;
                private readonly string _player;

                public Pond(Window window, string player) : base(320, 180)
                {
                    _window = window;
                    _player = player;
                }

                protected override void Initialize() => _window.Title = _player;


            """;

        const string Expected = """
            public sealed class Pond : Game2D
            {
                private readonly string _player;

                public Pond(string player) : base(320, 180)
                {
                    _player = player;
                }

                protected override void Initialize() => Window.Title = _player;


            """;

        CodeFixResult result = await RunAsync(Game);
        string changed = await result.ApplyAsync("Source0.cs");

        await changed.Should().BeEqualTo($"{Usings}{Expected}{DrawNothing}");
        await ErrorsOf(changed).Should().BeEmpty();
    }

    [Test]
    public async Task ApplyShouldLeaveAnEmptyListForTheOnlyParameter()
    {
        const string Game = "public sealed class Pond(Window window) : Game2D(320, 180)\n{\n";
        const string Expected = "public sealed class Pond() : Game2D(320, 180)\n{\n";

        CodeFixResult result = await RunAsync(Game);
        string changed = await result.ApplyAsync("Source0.cs");

        await changed.Should().BeEqualTo($"{Usings}{Expected}{DrawNothing}");
        await ErrorsOf(changed).Should().BeEmpty();
    }

    [Test]
    [Arguments("public class Pond(Window window) : Game2D(window.Size.Width, 180)\n{\n")]
    [Arguments("public class Pond(Window window) : Game2D(320, 180)\n{\n    private readonly string _title = window.Title;\n\n")]
    [Arguments("public class Pond(Window window) : Game2D(320, 180)\n{\n    public Window Screen { get; } = window;\n\n")]
    [Arguments("public class Pond(Window window) : Game2D(320, 180)\n{\n    internal readonly Window Screen = window;\n\n")]
    [Arguments("public class Pond(Window window) : Game2D(320, 180)\n{\n    private Window? _window = window;\n\n    protected override void Shutdown() => _window = null;\n\n")]
    public async Task RunShouldProposeNothingWhenTheParameterIsNeeded(string game)
    {
        CodeFixResult result = await RunAsync(game);

        await result.Actions.Should().BeEmpty();
    }

    private static string ErrorsOf(string source)
        => DiagnosticText.Join(KhaosFramework.Compile(source).GetDiagnostics().Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));

    private static Task<CodeFixResult> RunAsync(string game) => CodeFixRunner<RedundantServiceAnalyzer, RedundantServiceCodeFix>.RunOnGameAsync("KHAOS101", $"{Usings}{game}{DrawNothing}");
}
