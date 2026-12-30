// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Assets;
using KappaDuck.Khaos.Analyzers.Events;
using KappaDuck.Khaos.Analyzers.Hosting;
using KappaDuck.Khaos.Analyzers.Input;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace KappaDuck.Khaos.Analyzers.Tests.Contracts;

internal sealed class KhaosFrameworkTests
{
    private const string Names = """
        using KappaDuck.Khaos.Assets;

        namespace Meadow;

        [AssetFolder("assets")]
        [PlaceholderImage("assets/sprites/boss.png", 64, 64)]
        internal static partial class Assets;
        """;

    private const string LoadNames = """
        using KappaDuck.Khaos.Assets;
        using KappaDuck.Khaos.Graphics.Rendering;

        namespace Meadow;

        public static class Pictures
        {
            public static Texture[] Load(AssetLibrary assets) => [assets.Load(Assets.Ball), assets.Load(Assets.Sprites.Boss), assets.Load(Assets.Sprites.Duck)];
        }

        public sealed class MeadowGame() : KappaDuck.Khaos.Game2D(320, 180)
        {
            protected override void Initialize() => _ = Assets.Load(Assets.Sprites.Duck);

            protected override void Draw(Canvas canvas, KappaDuck.Khaos.Frame frame) => canvas.Draw(Assets.Load(Assets.Ball), Bounds.Center);
        }
        """;

    private const string Controls = """
        using KappaDuck.Khaos.Input;

        namespace Meadow;

        [InputActions]
        public enum Controls
        {
            [Stick(Scancode.A, Scancode.D, Scancode.W, Scancode.S)]
            [Stick(GamepadStick.Left)]
            Move,

            [Axis(Scancode.Q, Scancode.E)]
            Turn,

            [Button(Scancode.Space, GamepadButton.South)]
            Jump,

            [Button(Scancode.Tab, Scancode.Backspace)]
            Back,

            [Button(Scancode.Space, Scancode.Enter, GamepadButton.East)]
            Confirm,
        }
        """;

    private const string Events = """
        using KappaDuck.Khaos.Events;

        namespace Meadow;

        public readonly record struct LevelFinished(int Level);

        public readonly record struct PlayerRenamed(string Name);

        [CustomEvents(typeof(LevelFinished), typeof(PlayerRenamed))]
        public readonly partial struct MeadowEvents;

        public static class Usage
        {
            public static int Match(in Event e) => e switch
            {
                CustomEvent { MeadowEvents: LevelFinished finished } => finished.Level,
                _ => 0
            };
        }
        """;

    [Test]
    public async Task RedundantServiceAnalyzerShouldReportKHAOS007ForAllThatTheRealGame2DGives()
    {
        const string game = """
            using KappaDuck.Khaos;
            using KappaDuck.Khaos.Assets;
            using KappaDuck.Khaos.Graphics;
            using KappaDuck.Khaos.Graphics.Rendering;
            using KappaDuck.Khaos.Input;
            using KappaDuck.Khaos.Windowing;

            namespace Meadow;

            public sealed class MeadowGame : Game2D
            {
                public MeadowGame(InputActions a, AssetLibrary b, GameClock c, GamepadSeats d, Keyboard e, Mouse f, Window g, Color grass) : base(800, 600)
                {
                    Background = grass;
                }

                protected override void Draw(Canvas canvas, Frame frame)
                {
                }
            }
            """;

        AnalyzerResult result = await AnalyzerRunner<RedundantServiceAnalyzer>.RunAsync(KhaosFramework.Compile(game));

        await result.Ids.Should().BeEqualTo("KHAOS007, KHAOS007, KHAOS007, KHAOS007, KHAOS007, KHAOS007, KHAOS007");
    }

    [Test]
    public async Task AssetFolderGeneratorShouldWriteCodeThatCompilesAgainstTheKhaosFramework()
    {
        ListedFiles files = new("assets/ball.png", "assets/sprites/duck.png");

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(KhaosFramework.Compile(Names, LoadNames), files);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task AssetFolderGeneratorShouldNameTheFilesOfAJsonLoaderOfTheKhaosFramework()
    {
        const string loader = """
            using KappaDuck.Khaos.Assets;
            using System.Text.Json.Serialization.Metadata;

            namespace Meadow;

            public sealed record Level(string Name);

            [AssetLoader(".level.json")]
            public sealed class LevelLoader() : JsonAssetLoader<Level>(Type)
            {
                private static JsonTypeInfo<Level> Type => null!;
            }

            public static class Levels
            {
                public static Level Load(AssetLibrary assets) => assets.Load(Assets.Harbor);
            }
            """;

        GeneratorResult result = GeneratorRunner<AssetFolderGenerator>.Run(KhaosFramework.Compile(Names, loader), new ListedFiles("assets/harbor.level.json"));

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task AssetFolderAnalyzerShouldReportKHAOS014ForEachMemberOfTheRealAssetLibrary()
    {
        CSharpCompilation compilation = KhaosFramework.Compile(Names);
        INamedTypeSymbol library = compilation.GetTypeByMetadataName("KappaDuck.Khaos.Assets.AssetLibrary")!;

        string[] members =
        [
            .. library.GetMembers().Concat(library.BaseType!.GetMembers())
                .Where(static member => member.DeclaredAccessibility == Accessibility.Public && member.CanBeReferencedByName)
                .Select(static member => member.Name)
                .Distinct(StringComparer.Ordinal)
        ];

        ListedFiles files = new([.. members.Select(static member => $"assets/{member}.png")]);

        AnalyzerResult result = await AnalyzerRunner<AssetFolderAnalyzer>.RunAsync(files, compilation);

        await members.Should().Contain("Load");
        await result.Diagnostics.Count(static diagnostic => string.Equals(diagnostic.Id, "KHAOS014", StringComparison.Ordinal)).Should().BeEqualTo(members.Length);
    }

    [Test]
    public async Task AssetFolderAnalyzerShouldReportKHAOS018OnTheLoadOfTheRealAssetLibrary()
    {
        const string usage = """
            using KappaDuck.Khaos.Assets;

            namespace Meadow;

            public static class Usage
            {
                public static object Load(AssetLibrary assets) => assets.Load("assets/ball.png");
            }
            """;

        AnalyzerResult result = await AnalyzerRunner<AssetFolderAnalyzer>.RunAsync(new ListedFiles(), KhaosFramework.Compile(usage));

        await result.Ids.Should().BeEqualTo("KHAOS018");
    }

    [Test]
    public async Task AssetPathAnalyzerShouldReportKHAOS025OnThePathsOfTheRealAsset()
    {
        const string usage = """
            using KappaDuck.Khaos.Assets;

            namespace Meadow;

            public static class Usage
            {
                public static string Paths => Asset.Image("assets/duk.png").Path + Asset.Text("assets/stry.txt").Path;
            }
            """;

        AnalyzerResult result = await AnalyzerRunner<AssetPathAnalyzer>.RunAsync(new ListedFiles("assets/duck.png"), KhaosFramework.Compile(usage));

        await result.Ids.Should().BeEqualTo("KHAOS025, KHAOS025");
    }

    [Test]
    public async Task InputActionsGeneratorShouldWriteCodeThatCompilesAgainstTheKhaosFramework()
    {
        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(KhaosFramework.Compile(Controls));

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task InputActionsAnalyzerShouldReportKHAOS008OnASecondEnumOfTheKhaosFramework()
    {
        const string menu = """
            using KappaDuck.Khaos.Input;

            namespace Meadow;

            [InputActions]
            public enum MenuControls
            {
                [Button(Scancode.Enter)]
                Confirm,
            }
            """;

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(KhaosFramework.Compile(Controls, menu));

        await result.Ids.Should().BeEqualTo("KHAOS008");
    }

    [Test]
    public async Task InputActionsAnalyzerShouldReportKHAOS011OnANameOfTheRealInputActions()
    {
        const string controls = """
            using KappaDuck.Khaos.Input;

            namespace Meadow;

            [InputActions]
            public enum Controls
            {
                [Stick(GamepadStick.Left)]
                Stick,
            }
            """;

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(KhaosFramework.Compile(controls));

        await result.Ids.Should().BeEqualTo("KHAOS011");
    }

    [Test]
    public async Task CustomEventsGeneratorShouldWriteCodeThatCompilesAgainstTheKhaosFramework()
    {
        GeneratorResult result = GeneratorRunner<CustomEventsGenerator>.Run(KhaosFramework.Compile(Events));

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task CustomEventsAnalyzerShouldReportKHAOS001OnAGroupOfTheKhaosFramework()
    {
        const string group = """
            using KappaDuck.Khaos.Events;

            namespace Meadow;

            public readonly record struct LevelFinished(int Level);

            [CustomEvents(typeof(LevelFinished))]
            public partial struct MeadowEvents;
            """;

        AnalyzerResult result = await AnalyzerRunner<CustomEventsAnalyzer>.RunAsync(KhaosFramework.Compile(group));

        await result.Ids.Should().BeEqualTo("KHAOS001");
    }

    [Test]
    public async Task CustomEventsAnalyzerShouldReportKHAOS004OnANameOfTheRealCustomEvent()
    {
        const string group = """
            using KappaDuck.Khaos.Events;

            namespace Meadow;

            public readonly record struct LevelFinished(int Level);

            [CustomEvents(typeof(LevelFinished))]
            public readonly partial struct TryGet;
            """;

        AnalyzerResult result = await AnalyzerRunner<CustomEventsAnalyzer>.RunAsync(KhaosFramework.Compile(group));

        await result.Ids.Should().BeEqualTo("KHAOS004");
    }
}
