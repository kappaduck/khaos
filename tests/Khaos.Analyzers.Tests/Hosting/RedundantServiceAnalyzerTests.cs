// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting;

namespace KappaDuck.Khaos.Analyzers.Tests.Hosting;

internal sealed class RedundantServiceAnalyzerTests
{
    private const string Usings = """
        using KappaDuck.Khaos;
        using KappaDuck.Khaos.Graphics;
        using KappaDuck.Khaos.Input;
        using KappaDuck.Khaos.Windowing;

        namespace Arcade;


        """;

    private const string DerivedGame = Usings + """
        public abstract class ArcadeGame(int width, int height) : Game2D(width, height);

        public sealed class PinballGame : ArcadeGame
        {
            public PinballGame(Window window) : base(800, 600)
            {
            }
        }
        """;

    private const string GameWithoutRedundancy = Usings + """
        public sealed class HighScores;

        public sealed class PinballGame(HighScores scores, Color table, string player) : Game2D(800, 600)
        {
            public string Player { get; } = player;

            public HighScores Scores { get; } = scores;

            public Color Table { get; } = table;
        }
        """;

    private const string SeveralServices = Usings + """
        public sealed class PinballGame(Keyboard keyboard, string player, Window window) : Game2D(800, 600)
        {
            protected override void Initialize() => window.Title = $"{player} {keyboard}";
        }
        """;

    private const string PrimaryConstructor = Usings + """
        public sealed class PinballGame(Window window) : Game2D(800, 600)
        {
            protected override void Initialize() => window.Title = "Pinball";
        }
        """;

    private const string RegularConstructor = Usings + """
        public sealed class PinballGame : Game2D
        {
            public PinballGame(Window window) : base(800, 600)
            {
            }
        }
        """;

    private const string Service = Usings + """
        public sealed class Camera(Window window)
        {
            public Window Window { get; } = window;
        }
        """;

    [Test]
    public async Task DerivedGameShouldWarnKHAOS007()
    {
        AnalyzerResult result = await AnalyzerRunner<RedundantServiceAnalyzer>.RunAsync(HostingSources.Framework, DerivedGame);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEqualTo("KHAOS007");
    }

    [Test]
    public async Task GameWithoutRedundancyShouldReportNothing()
    {
        AnalyzerResult result = await AnalyzerRunner<RedundantServiceAnalyzer>.RunAsync(HostingSources.Framework, GameWithoutRedundancy);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    [Test]
    public async Task PrimaryConstructorShouldWarnKHAOS007()
    {
        AnalyzerResult result = await AnalyzerRunner<RedundantServiceAnalyzer>.RunAsync(HostingSources.Framework, PrimaryConstructor);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source1.cs(8,40): warning KHAOS007: 'PinballGame' takes 'window' in its constructor, but Game2D already gives it as Window; use Window from Initialize on");
    }

    [Test]
    public async Task RegularConstructorShouldWarnKHAOS007()
    {
        AnalyzerResult result = await AnalyzerRunner<RedundantServiceAnalyzer>.RunAsync(HostingSources.Framework, RegularConstructor);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source1.cs(10,31): warning KHAOS007: 'PinballGame' takes 'window' in its constructor, but Game2D already gives it as Window; use Window from Initialize on");
    }

    [Test]
    public async Task SeveralServicesShouldWarnKHAOS007ForEachOne()
    {
        AnalyzerResult result = await AnalyzerRunner<RedundantServiceAnalyzer>.RunAsync(HostingSources.Framework, SeveralServices);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("""
            Source1.cs(8,42): warning KHAOS007: 'PinballGame' takes 'keyboard' in its constructor, but Game2D already gives it as Keyboard; use Keyboard from Initialize on
            Source1.cs(8,74): warning KHAOS007: 'PinballGame' takes 'window' in its constructor, but Game2D already gives it as Window; use Window from Initialize on
            """.ReplaceLineEndings());
    }

    [Test]
    public async Task ServiceShouldReportNothing()
    {
        AnalyzerResult result = await AnalyzerRunner<RedundantServiceAnalyzer>.RunAsync(HostingSources.Framework, Service);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }
}
