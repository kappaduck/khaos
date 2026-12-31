// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting;

namespace KappaDuck.Khaos.Analyzers.Tests.Hosting;

internal sealed class InitializedMemberSuppressorTests
{
    private const string NotNull = "CS8618";

    [Test]
    [Arguments("_duck = Name();")]
    [Arguments("this._duck = Name();")]
    [Arguments("if (Window.Fullscreen) _duck = Name(); else _duck = Name();")]
    [Arguments("_duck = Window.Fullscreen ? Name() : Name();")]
    [Arguments("switch (Window.Fullscreen) { case true: _duck = Name(); break; default: _duck = Name(); break; }")]
    [Arguments("if (Window.Fullscreen) _duck = Name(); else throw new InvalidOperationException();")]
    [Arguments("Find(out _duck);")]
    [Arguments("(_duck, int size) = (Name(), 1); _ = size;")]
    [Arguments("_duck = Name(); try { Find(out string other); _ = other; } catch (InvalidOperationException) { }")]
    [Arguments("try { _ = Name(); } finally { _duck = Name(); }")]
    [Arguments("do { _duck = Name(); } while (Window.Fullscreen);")]
    [Arguments("_duck = Name(); _ = _duck.Length;")]
    [Arguments("_ = nameof(_duck); _duck = Name();")]
    [Arguments("NewGame();")]
    public async Task MemberGivenOnEveryPathShouldNotWarnCS8618(string body)
    {
        AnalyzerResult result = await RunAsync(GameWith(body));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    [Test]
    [Arguments("")]
    [Arguments("if (Window.Fullscreen) _duck = Name();")]
    [Arguments("if (Window.Fullscreen) return; _duck = Name();")]
    [Arguments("while (Window.Fullscreen) _duck = Name();")]
    [Arguments("foreach (int _ in new int[3]) _duck = Name();")]
    [Arguments("Action later = () => _duck = Name(); _ = later;")]
    [Arguments("try { _duck = Name(); } catch (InvalidOperationException) { }")]
    [Arguments("new Pond()._duck = Name();")]
    [Arguments("_ = LoadAsync();")]
    public async Task MemberMissedByOnePathShouldStillWarnCS8618(string body)
    {
        AnalyzerResult result = await RunAsync(GameWith(body));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEqualTo(NotNull);
    }

    [Test]
    [Arguments("_ = _duck.Length; _duck = Name();")]
    [Arguments("_duck = _duck + Name();")]
    [Arguments("Show(); _duck = Name();")]
    [Arguments("if (Window.Fullscreen) _ = _duck.Length; _duck = Name();")]
    public async Task MemberReadBeforeItIsGivenShouldStillWarnCS8618(string body)
    {
        AnalyzerResult result = await RunAsync(GameWith(body));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEqualTo(NotNull);
    }

    [Test]
    [Arguments("Update(GameTime time)")]
    [Arguments("OnEvent(KappaDuck.Khaos.Events.Event e)")]
    [Arguments("Shutdown()")]
    public async Task MemberGivenInAnotherMethodOfTheGameShouldStillWarnCS8618(string method)
    {
        string game = $$"""
            using KappaDuck.Khaos;
            using KappaDuck.Khaos.Graphics;

            namespace Meadow;

            public sealed class Pond() : Game2D(320, 180)
            {
                private string _duck;

                protected override void {{method}} => _duck = "Kosmos";

                protected override void Draw(Canvas canvas, Frame frame) => _ = _duck.Length;
            }
            """;

        AnalyzerResult result = await RunAsync(game);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEqualTo(NotNull);
    }

    [Test]
    public async Task EachMemberShouldBeFollowedApart()
    {
        const string game = """
            using KappaDuck.Khaos;
            using KappaDuck.Khaos.Graphics;

            namespace Meadow;

            public sealed class Pond : Game2D
            {
                private string _duck;
                private string _forgotten;

                public Pond() : base(320, 180)
                {
                }

                public string Name { get; private set; }

                protected override void Initialize()
                {
                    _duck = "Kosmos";
                    Name = _duck;
                }

                protected override void Draw(Canvas canvas, Frame frame) => _ = _duck + _forgotten;
            }
            """;

        AnalyzerResult result = await RunAsync(game);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().Contain("'_forgotten'");
        await result.Ids.Should().BeEqualTo(NotNull);
    }

    [Test]
    public async Task ClassThatIsNotAGameShouldStillWarnCS8618()
    {
        const string service = """
            namespace Meadow;

            public abstract class Service
            {
                protected abstract void Initialize();
            }

            public sealed class HighScores : Service
            {
                private string _best;

                public int Length => _best.Length;

                protected override void Initialize() => _best = "Kosmos";
            }
            """;

        AnalyzerResult result = await RunAsync(service);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEqualTo(NotNull);
    }

    [Test]
    public async Task InitializeThatIsNotTheOneOfTheGameShouldStillWarnCS8618()
    {
        const string game = """
            using KappaDuck.Khaos;
            using KappaDuck.Khaos.Graphics;

            namespace Meadow;

            public sealed class Pond() : Game2D(320, 180)
            {
                private string _duck;

                private new void Initialize() => _duck = "Kosmos";

                protected override void Draw(Canvas canvas, Frame frame) => _ = _duck.Length;
            }
            """;

        AnalyzerResult result = await RunAsync(game);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEqualTo(NotNull);
    }

    private static string GameWith(string body) => $$"""
        using KappaDuck.Khaos;
        using KappaDuck.Khaos.Graphics;
        using System;
        using System.Threading.Tasks;

        namespace Meadow;

        public sealed class Pond() : Game2D(320, 180)
        {
            private string _duck;

            protected override void Initialize()
            {
                {{body}}
            }

            protected override void Draw(Canvas canvas, Frame frame) => Show();

            private static void Find(out string name) => name = Name();

            private static string Name() => "Kosmos";

            private void Deal() => _duck = Name();

            private async Task LoadAsync()
            {
                await Task.Yield();
                _duck = Name();
            }

            private void NewGame() => Deal();

            private void Show() => _ = _duck.Length;
        }
        """;

    private static Task<AnalyzerResult> RunAsync(string source) => SuppressorRunner<InitializedMemberSuppressor>.RunAsync(NotNull, KhaosFramework.Compile(source));
}
