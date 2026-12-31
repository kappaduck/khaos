// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting;
using KappaDuck.Khaos.CodeFixes.Hosting;

namespace KappaDuck.Khaos.Analyzers.Tests.Hosting;

internal sealed class UselessNullCodeFixTests
{
    [Test]
    [Arguments("private string _duck = null!;", "private string _duck;")]
    [Arguments("private string _duck = null!; // Kosmos", "private string _duck; // Kosmos")]
    [Arguments("private string _duck =\n        null!;", "private string _duck;")]
    [Arguments("private string _duck { get; set; } = null!;", "private string _duck { get; set; }")]
    [Arguments("private string _pond = \"Pond\", _duck = default!;", "private string _pond = \"Pond\", _duck;")]
    public async Task ApplyShouldRemoveTheNull(string member, string expected)
    {
        CodeFixResult result = await CodeFixRunner<UselessNullAnalyzer, UselessNullCodeFix>.RunOnGameAsync("KHAOS107", GameWith(member));

        await (await result.ApplyAsync("Source0.cs")).Should().BeEqualTo(GameWith(expected));
    }

    private static string GameWith(string member) => $$"""
        using KappaDuck.Khaos;
        using KappaDuck.Khaos.Graphics;

        namespace Meadow;

        public sealed class Pond() : Game2D(320, 180)
        {
            {{member}}

            protected override void Initialize() => _duck = "Kosmos";

            protected override void Draw(Canvas canvas, Frame frame) => _ = _duck.Length;
        }
        """;
}
