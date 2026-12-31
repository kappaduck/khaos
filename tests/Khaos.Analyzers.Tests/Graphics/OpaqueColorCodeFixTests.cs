// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Graphics;
using KappaDuck.Khaos.CodeFixes.Graphics;

namespace KappaDuck.Khaos.Analyzers.Tests.Graphics;

internal sealed class OpaqueColorCodeFixTests
{
    [Test]
    [Arguments("0xFF0000", "0xFF0000FF")]
    [Arguments("0xff_00_00", "0xff_00_00_FF")]
    [Arguments("0x6495EDu", "0x6495EDFFu")]
    public async Task ApplyShouldAddTheAlpha(string number, string expected)
    {
        CodeFixResult result = await CodeFixRunner<ColorWithoutAlphaAnalyzer, OpaqueColorCodeFix>.RunOnGameAsync("KHAOS501", GameSources.Draw($"canvas.Clear(Color.FromHex({number}));"));

        await (await result.ApplyAsync("Source0.cs")).Should().BeEqualTo(GameSources.Draw($"canvas.Clear(Color.FromHex({expected}));"));
    }
}
