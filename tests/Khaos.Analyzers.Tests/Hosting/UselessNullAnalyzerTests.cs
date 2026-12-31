// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting;

namespace KappaDuck.Khaos.Analyzers.Tests.Hosting;

internal sealed class UselessNullAnalyzerTests
{
    private const string Duck = "private string _duck = null!;";

    [Test]
    public async Task NullOfAMemberThatInitializeGivesShouldWarnKHAOS107()
    {
        AnalyzerResult result = await RunAsync(GameWith(Duck, "_duck = Name();"));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source0.cs(9,26): warning KHAOS107: '_duck' needs no 'null!', since Initialize gives it its value; remove it");
    }

    [Test]
    [Arguments("private string _duck {|KHAOS107:= default!|};")]
    [Arguments("private string _duck {|KHAOS107:= default(string)!|};")]
    [Arguments("private string _duck { get; set; } {|KHAOS107:= null!|};")]
    [Arguments("private string _pond = \"Pond\", _duck {|KHAOS107:= null!|};")]
    public async Task NullOfAnyFormShouldWarnKHAOS107(string member)
    {
        Markup source = Markup.Parse(GameWith(member, "_duck = Name();"));

        AnalyzerResult result = await RunAsync(source.Sources[0]);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Located.Should().BeEqualTo(source.Expected);
    }

    [Test]
    [Arguments("NewGame();")]
    [Arguments("if (Window.Fullscreen) _duck = Name(); else NewGame();")]
    public async Task MemberGivenThroughAMethodOrEachBranchShouldWarnKHAOS107(string body)
    {
        AnalyzerResult result = await RunAsync(GameWith(Duck, body));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEqualTo("KHAOS107");
    }

    [Test]
    [Arguments("")]
    [Arguments("if (Window.Fullscreen) _duck = Name();")]
    [Arguments("Show(); _duck = Name();")]
    [Arguments("Action later = () => _duck = Name(); _ = later;")]
    public async Task MemberThatStillNeedsItsNullShouldNotWarn(string body)
    {
        AnalyzerResult result = await RunAsync(GameWith(Duck, body));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    [Test]
    [Arguments("private string _duck;")]
    [Arguments("private string _duck = \"Kosmos\";")]
    [Arguments("private string? _duck = null!;")]
    [Arguments("private static string _duck = null!;")]
    public async Task MemberWithoutAUselessNullShouldNotWarn(string member)
    {
        AnalyzerResult result = await RunAsync(GameWith(member, "_duck = Name();"));

        await result.Reported.Should().BeEmpty();
    }

    [Test]
    public async Task MemberGivenInAnotherFileOfTheGameShouldWarnKHAOS107()
    {
        const string part = """
            namespace Meadow;

            public sealed partial class Pond
            {
                private void Hatch() => _duck = "Kosmos";
            }
            """;

        AnalyzerResult result = await AnalyzerRunner<UselessNullAnalyzer>.RunAsync(KhaosFramework.Compile(GameWith(Duck, "Hatch();"), part));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEqualTo("KHAOS107");
    }

    [Test]
    public async Task MemberReadInAnotherFileBeforeItIsGivenShouldNotWarn()
    {
        const string part = """
            namespace Meadow;

            public sealed partial class Pond
            {
                private void Look() => _ = _duck.Length;
            }
            """;

        AnalyzerResult result = await AnalyzerRunner<UselessNullAnalyzer>.RunAsync(KhaosFramework.Compile(GameWith(Duck, "Look(); _duck = Name();"), part));

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    [Test]
    public async Task ClassThatIsNotAGameShouldNotWarn()
    {
        const string service = """
            namespace Meadow;

            public abstract class Service
            {
                protected abstract void Initialize();
            }

            public sealed class Pond : Service
            {
                private string _duck = null!;

                protected override void Initialize() => _duck = "Kosmos";

                public int Show() => _duck.Length;
            }
            """;

        AnalyzerResult result = await RunAsync(service);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEmpty();
    }

    private static string GameWith(string member, string body) => $$"""
        using KappaDuck.Khaos;
        using KappaDuck.Khaos.Graphics;
        using System;

        namespace Meadow;

        public sealed partial class Pond() : Game2D(320, 180)
        {
            {{member}}

            protected override void Initialize()
            {
                {{body}}
            }

            protected override void Draw(Canvas canvas, Frame frame) => Show();

            private static string Name() => "Kosmos";

            private void NewGame() => _duck = Name();

            private void Show() => _ = _duck.Length;
        }
        """;

    private static Task<AnalyzerResult> RunAsync(string source) => AnalyzerRunner<UselessNullAnalyzer>.RunAsync(KhaosFramework.Compile(source));
}
