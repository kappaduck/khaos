// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Tests.Helpers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;

namespace KappaDuck.Khaos.Analyzers.Benchmarks.Rules;

internal sealed class RuleGame
{
    private const int LinesPerField = 20;
    private const int LinesPerMethod = 20;
    private const int SourceFiles = 200;

    private readonly CSharpCompilation _compilation;

    internal RuleGame(int lines)
    {
        string[] sources = [GameOf(lines), .. Enumerable.Range(0, SourceFiles).Select(SourceOf)];
        _compilation = KhaosFramework.Compile(sources);

        if (_compilation.GetDiagnostics().FirstOrDefault(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error) is { } error)
            throw new InvalidOperationException($"The game does not compile: {error}");
    }

    internal async Task<ImmutableArray<Diagnostic>> TypeKeyAsync(ImmutableArray<DiagnosticAnalyzer> analyzers)
    {
        SyntaxTree game = _compilation.SyntaxTrees[0];
        SyntaxTree edited = game.WithRootAndOptions(await game.GetRootAsync(), game.Options);
        Compilation compilation = _compilation.ReplaceSyntaxTree(game, edited);

        return await compilation.WithAnalyzers(analyzers, new AnalyzerOptions([]))
            .GetAnalyzerSemanticDiagnosticsAsync(compilation.GetSemanticModel(edited), null, CancellationToken.None);
    }

    private static string GameOf(int lines)
    {
        int fields = Math.Max(lines / LinesPerField, 1);
        int methods = Math.Max(lines / LinesPerMethod, 1);

        StringBuilder game = new("""
            using KappaDuck.Khaos;
            using KappaDuck.Khaos.Graphics;
            using KappaDuck.Khaos.Input;
            using KappaDuck.Khaos.Mathematics;
            using System.Numerics;

            namespace Meadow;

            internal sealed class PondGame() : Game2D(640, 360)
            {
                private Rect _area = new(0f, 0f, 32f, 32f);

            """);

        for (int i = 0; i < fields; i++)
            game.AppendLine(CultureInfo.InvariantCulture, $"    private RectangleShape _shape{i};");

        game.AppendLine("    protected override void Initialize()\n    {");

        for (int i = 0; i < fields; i++)
            game.AppendLine(GiverOf(i));

        game.AppendLine("        if (Window.Fullscreen)\n            Background = Color.Black;\n    }");

        for (int i = 0; i < fields; i += 4)
            game.AppendLine(CultureInfo.InvariantCulture, $"    private void Make{i}() => _shape{i} = Window.Fullscreen ? new RectangleShape(new Size(1f, 1f)) : new RectangleShape(new Size(2f, 2f));");

        for (int i = 0; i < methods; i++)
            game.AppendLine(MethodOf(i, i % fields));

        game.AppendLine("    protected override void Draw(Canvas canvas, Frame frame)\n    {");

        for (int i = 0; i < methods; i++)
            game.AppendLine(CultureInfo.InvariantCulture, $"        Draw{i}(canvas);");

        return game.AppendLine("    }\n}").ToString();
    }

    private static string GiverOf(int field) => field % 4 == 0 ? $"        Make{field}();" : $"        _shape{field} = new RectangleShape(new Size({field}f, 5f));";

    private static string MethodOf(int method, int field) => $$"""
            private void Draw{{method}}(Canvas canvas)
            {
                using RenderScope scope = canvas.Push(Transform.Identity);
                Color tint = Color.FromHex(0x6495EDFF);

                if (Keyboard.IsDown(Scancode.Space))
                    _shape{{field}}.Position += new Vector2(5f, 0f);

                _area = _area.Offset(new Vector2(1f, 0f));
                _shape{{field}}.FillColor = tint.WithOpacity(0.5f);
                _shape{{field}}.Position = _shape{{field}}.Position with { X = _area.X };

                if (_area.Contains(_shape{{field}}.Position))
                    canvas.Fill(_area, Color.Gold);

                canvas.Draw(_shape{{field}});
            }
        """;

    private static string SourceOf(int file) => $$"""
        using KappaDuck.Khaos.Mathematics;
        using System.Numerics;

        namespace Meadow;

        internal sealed class Duck{{file}}
        {
            private Point _position;

            internal void Swim() => _position += new Vector2({{file}}f, 0f);

            internal bool IsIn(Rect pond) => pond.Contains(_position);
        }
        """;
}
