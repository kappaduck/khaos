// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Input;

namespace KappaDuck.Khaos.Analyzers.Tests.Input;

internal sealed class InputActionsGeneratorTests
{
    private const string HintName = "Meadow.Controls.InputActions.g.cs";
    private const string SetsTracking = "InputActionSets";

    [Test]
    public async Task RunShouldGenerateCodeThatCompiles()
    {
        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, InputActionSources.Controls);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldGenerateCodeThatCompilesAtTheLanguageVersionOfAGame()
    {
        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(Parsing.Framework, InputActionSources.Framework, InputActionSources.Controls);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldLetTheGameReadEachActionByItsName()
    {
        const string usage = """
            using KappaDuck.Khaos.Input;
            using System.Numerics;

            namespace Meadow;

            public static class Usage
            {
                public static bool Jumps(InputActions actions) => actions.Jump.WasPressed;

                public static float Steers(InputActions actions) => actions.Steer.Value;

                public static Vector2 Moves(InputActions actions) => actions.Move.Value;
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, InputActionSources.Controls, usage);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldLetAnotherNamespaceReadTheActionsWithOneUsing()
    {
        const string usage = """
            using KappaDuck.Khaos.Input;
            using Meadow;

            namespace Barn;

            public static class Usage
            {
                public static bool Jumps(InputActions actions) => actions.Jump.IsDown;
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, InputActionSources.Controls, usage);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldReadEachActionAtItsPlaceInTheEnum()
    {
        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, InputActionSources.Controls);

        await result.Source(HintName).Should().Contain("public global::KappaDuck.Khaos.Input.InputStick Move => actions.Stick(2);");
    }

    [Test]
    public async Task RunShouldRegisterTheBindingsOfAButtonByTheirNames()
    {
        const string jump = "global::KappaDuck.Khaos.Input.InputActionDefinition.Button(\"Jump\", global::KappaDuck.Khaos.Input.Scancode.Space, global::KappaDuck.Khaos.Input.GamepadButton.South),";

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, InputActionSources.Controls);

        await result.Source(HintName).Should().Contain(jump);
    }

    [Test]
    [Arguments("Scancode.Space, Scancode.Up", "global::KappaDuck.Khaos.Input.Scancode.Space, global::KappaDuck.Khaos.Input.Scancode.Up")]
    [Arguments("Scancode.Space, Scancode.Up, GamepadButton.South", "global::KappaDuck.Khaos.Input.Scancode.Space, global::KappaDuck.Khaos.Input.Scancode.Up, global::KappaDuck.Khaos.Input.GamepadButton.South")]
    public async Task RunShouldRegisterEachKeyOfAButtonAsABinding(string keys, string bindings)
    {
        string controls = $$"""
            using KappaDuck.Khaos.Input;

            [InputActions]
            internal enum Pad
            {
                [Button({{keys}})]
                Confirm
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.Source("Pad.InputActions.g.cs").Should().Contain($"InputActionDefinition.Button(\"Confirm\", {bindings}),");
    }

    [Test]
    public async Task RunShouldRegisterTheWheelOfTheMouse()
    {
        const string controls = """
            using KappaDuck.Khaos.Input;

            [InputActions]
            internal enum Hands
            {
                [Button(MouseWheel.Up)]
                NextWeapon
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.Source("Hands.InputActions.g.cs").Should().Contain("InputActionDefinition.Button(\"NextWeapon\", global::KappaDuck.Khaos.Input.MouseWheel.Up),");
    }

    [Test]
    public async Task RunShouldRegisterTwoKeysAsOneBindingOfAnAxis()
    {
        const string keys = "global::KappaDuck.Khaos.Input.InputBinding.Keys(global::KappaDuck.Khaos.Input.Scancode.A, global::KappaDuck.Khaos.Input.Scancode.D)";

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, InputActionSources.Controls);

        await result.Source(HintName).Should().Contain(keys);
    }

    [Test]
    public async Task RunShouldRegisterFourButtonsAsOneBindingOfAStick()
    {
        const string controls = """
            using KappaDuck.Khaos.Input;

            [InputActions]
            internal enum Pad
            {
                [Stick(GamepadButton.DPadLeft, GamepadButton.DPadRight, GamepadButton.DPadUp, GamepadButton.DPadDown)]
                Move
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.Source("Pad.InputActions.g.cs").Should().Contain("global::KappaDuck.Khaos.Input.InputBinding.Buttons(global::KappaDuck.Khaos.Input.GamepadButton.DPadLeft,");
    }

    [Test]
    public async Task RunShouldRegisterAnActionWithNoBinding()
    {
        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, InputActionSources.Controls);

        await result.Source(HintName).Should().Contain("global::KappaDuck.Khaos.Input.InputActionDefinition.Button(\"Pause\"),");
    }

    [Test]
    public async Task RunShouldPutTheActionsOnTheAssemblyOfTheGame()
    {
        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, InputActionSources.Controls);

        await result.Source(HintName).Should().StartWith("// <auto-generated/>\n#nullable enable\n\n[assembly: global::Meadow.ControlsInputActionsAttribute]");
    }

    [Test]
    public async Task RunShouldPutTheActionsOfAnEnumWithoutANamespaceOnTheAssembly()
    {
        const string controls = """
            using KappaDuck.Khaos.Input;

            [InputActions]
            internal enum Pad
            {
                [Button(Scancode.Space)]
                Jump
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.Source("Pad.InputActions.g.cs").Should().Contain("[assembly: global::PadInputActionsAttribute]");
    }

    [Test]
    public async Task RunShouldGiveTheActionsThroughAnAttributeKhaosReads()
    {
        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, InputActionSources.Controls);

        await result.Source(HintName).Should().Contain("internal sealed class ControlsInputActionsAttribute : global::KappaDuck.Khaos.Input.InputActionSetAttribute");
    }

    [Test]
    public async Task RunShouldKeepTheClassInternalForAnInternalEnum()
    {
        const string controls = """
            using KappaDuck.Khaos.Input;

            [InputActions]
            internal enum Pad
            {
                [Button(Scancode.Space)]
                Jump
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.Source("Pad.InputActions.g.cs").Should().Contain("internal static class PadInputActions");
    }

    [Test]
    public async Task RunShouldAcceptAnEnumNestedInAClass()
    {
        const string controls = """
            using KappaDuck.Khaos.Input;

            namespace Meadow;

            public static class Game
            {
                [InputActions]
                private enum Controls
                {
                    [Button(Scancode.Space)]
                    Jump
                }
            }

            public static class Usage
            {
                public static bool Jumps(InputActions actions) => actions.Jump.IsDown;
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    [Arguments("Dash")]
    [Arguments("[Button(Scancode.Up)] [Stick(GamepadStick.Left)] Dash")]
    public async Task RunShouldKeepTheOtherActionsWhenOneIsNotReady(string dash)
    {
        string controls = $$"""
            using KappaDuck.Khaos.Input;

            namespace Meadow;

            [InputActions]
            public enum Controls
            {
                [Button(Scancode.Space)]
                Jump,

                {{dash}},

                [Stick(GamepadStick.Left)]
                Move
            }

            public static class Usage
            {
                public static bool Jumps(InputActions actions) => actions.Jump.IsDown;

                public static float Moves(InputActions actions) => actions.Move.Value.X;
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldNotReportAnActionThatIsNotReady()
    {
        const string controls = """
            using KappaDuck.Khaos.Input;

            [InputActions]
            internal enum Pad
            {
                Jump
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    [Arguments("Scancode.Spa, GamepadButton.South")]
    [Arguments("(Scancode)Spa")]
    public async Task RunShouldKeepTheActionsWhileAKeyIsTyped(string keys)
    {
        string controls = $$"""
            using KappaDuck.Khaos.Input;

            [InputActions]
            internal enum Pad
            {
                [Button({{keys}})]
                Jump
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.Source("Pad.InputActions.g.cs").Should().Contain("InputButton Jump => actions.Button(0);");
    }

    [Test]
    public async Task RunShouldGenerateCodeThatCompilesForAnEnumWithNoActionYet()
    {
        const string controls = """
            using KappaDuck.Khaos.Input;

            namespace Meadow;

            [InputActions]
            public enum Controls;
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldReadAnActionWithAnotherAttribute()
    {
        const string controls = """
            using KappaDuck.Khaos.Input;
            using System;

            [InputActions]
            internal enum Pad
            {
                [Button(Scancode.Space)]
                [Obsolete]
                Jump
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.Source("Pad.InputActions.g.cs").Should().Contain("InputActionDefinition.Button(\"Jump\", global::KappaDuck.Khaos.Input.Scancode.Space),");
    }

    [Test]
    public async Task RunShouldGiveThePropertyTheDocumentationOfItsAction()
    {
        const string controls = """
            using KappaDuck.Khaos.Input;

            namespace Meadow;

            [InputActions]
            public enum Controls
            {
                /// <summary>Jumps, or climbs when a wall is near.</summary>
                [Button(Scancode.Space)]
                Jump
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.Source(HintName).Should().Contain("/// <inheritdoc cref=\"global::Meadow.Controls.Jump\"/>\n        public global::KappaDuck.Khaos.Input.InputButton Jump");
    }

    [Test]
    public async Task EditOfAnActionShouldRecomputeTheSet()
    {
        string[] sources = [InputActionSources.Framework, InputActionSources.Controls];
        string[] edited = [InputActionSources.Framework, InputActionSources.Controls.Replace("Scancode.Space", "Scancode.Up", StringComparison.Ordinal)];
        string[] recomputed = [SetsTracking];

        string failures = IncrementalChecks.Edit<InputActionsGenerator>(sources, edited, [], recomputed);

        await failures.Should().BeEmpty();
    }

    [Test]
    public async Task EditOfTheDocumentationShouldReuseTheSet()
    {
        string documented = InputActionSources.Controls.Replace("    [Button]\n", "    /// <summary>Stops the game.</summary>\n    [Button]\n", StringComparison.Ordinal);
        string[] sources = [InputActionSources.Framework, documented];
        string[] edited = [InputActionSources.Framework, documented.Replace("Stops", "Pauses", StringComparison.Ordinal)];
        string[] reused = [SetsTracking];

        string failures = IncrementalChecks.Edit<InputActionsGenerator>(sources, edited, reused, []);

        await failures.Should().BeEmpty();
    }

    [Test]
    public async Task EditOfAnUnrelatedFileShouldReuseTheSet()
    {
        string[] sources = [InputActionSources.Framework, InputActionSources.Controls, "public static class Score;"];
        string[] edited = [InputActionSources.Framework, InputActionSources.Controls, "public static class Score { public const int Best = 3; }"];
        string[] reused = [SetsTracking];

        string failures = IncrementalChecks.Edit<InputActionsGenerator>(sources, edited, reused, []);

        await failures.Should().BeEmpty();
    }

    [Test]
    public async Task RerunShouldReuseTheSet()
    {
        string[] sources = [InputActionSources.Framework, InputActionSources.Controls];

        string failures = IncrementalChecks.Rerun<InputActionsGenerator>(sources, SetsTracking);

        await failures.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldGenerateCodeThatCompilesForAnActionNamedLikeAKeyword()
    {
        const string controls = """
            using KappaDuck.Khaos.Input;

            namespace Meadow;

            [InputActions]
            public enum Controls
            {
                [Button(Scancode.Space)]
                @event
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public async Task RunShouldGenerateCodeThatCompilesForABindingBelowZero()
    {
        const string controls = """
            using KappaDuck.Khaos.Input;

            namespace Meadow;

            [InputActions]
            public enum Controls
            {
                [Button((Scancode)(-1))]
                Jump
            }
            """;

        GeneratorResult result = GeneratorRunner<InputActionsGenerator>.Run(InputActionSources.Framework, controls);

        await result.CompilationErrors.Should().BeEmpty();
    }

    [Test]
    public Task VerifyAsyncShouldSnapshotTheActions()
    {
        string[] sources = [InputActionSources.Framework, InputActionSources.Controls];

        return GeneratorRunner<InputActionsGenerator>.VerifyAsync(sources);
    }
}
