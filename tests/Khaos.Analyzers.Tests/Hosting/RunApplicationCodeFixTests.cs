// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Hosting;
using KappaDuck.Khaos.CodeFixes.Hosting;

namespace KappaDuck.Khaos.Analyzers.Tests.Hosting;

internal sealed class RunApplicationCodeFixTests
{
    private const string Game = """


        internal sealed class Pond() : KappaDuck.Khaos.Game2D(320, 180)
        {
            protected override void Draw(KappaDuck.Khaos.Graphics.Canvas canvas, KappaDuck.Khaos.Frame frame)
            {
            }
        }
        """;

    [Test]
    [Arguments("KhaosApplication.CreateBuilder(args).Build<Pond>();", "return KhaosApplication.CreateBuilder(args).Build<Pond>().Run();")]
    [Arguments("KhaosApplication.CreateBuilder(args)\n    .Build<Pond>();", "return KhaosApplication.CreateBuilder(args)\n    .Build<Pond>().Run();")]
    [Arguments("KhaosApplication.CreateBuilder(args).Build<Pond>();\nSystem.Console.WriteLine();", "KhaosApplication.CreateBuilder(args).Build<Pond>().Run();\nSystem.Console.WriteLine();")]
    [Arguments("if (args.Length > 0) return;\nKhaosApplication.CreateBuilder(args).Build<Pond>();", "if (args.Length > 0) return;\nKhaosApplication.CreateBuilder(args).Build<Pond>().Run();")]
    [Arguments("if (args.Length > 0) { KhaosApplication.CreateBuilder(args).Build<Pond>(); }", "if (args.Length > 0) { KhaosApplication.CreateBuilder(args).Build<Pond>().Run(); }")]
    public async Task ApplyShouldRunTheGame(string program, string expected)
    {
        const string usings = "using KappaDuck.Khaos.Hosting;\n\n";

        CodeFixResult result = await CodeFixRunner<ApplicationNeverRunAnalyzer, RunApplicationCodeFix>.RunOnGameAsync("KHAOS105", $"{usings}{program}{Game}");

        await (await result.ApplyAsync("Source0.cs")).Should().BeEqualTo($"{usings}{expected}{Game}");
    }
}
