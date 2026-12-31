// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Input;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace KappaDuck.Khaos.Analyzers.Tests.Input;

internal sealed class InputActionsAnalyzerTests
{
    private const string Usings = """
        using KappaDuck.Khaos.Input;

        namespace Meadow;


        """;

    private const string NoKind = Usings + """
        [InputActions]
        public enum Controls
        {
            Jump
        }
        """;

    private const string TwoKinds = Usings + """
        [InputActions]
        public enum Controls
        {
            [Button(Scancode.Space)]
            [Stick(GamepadStick.Left)]
            Jump
        }
        """;

    private const string NamedLikeMember = Usings + """
        [InputActions]
        public enum Controls
        {
            [Button(Scancode.Space)]
            Button
        }
        """;

    private const string NamedGetType = Usings + """
        [InputActions]
        public enum Controls
        {
            [Button(Scancode.Space)]
            GetType
        }
        """;

    private const string NamedEquals = Usings + """
        [InputActions]
        public enum Controls
        {
            [Button(Scancode.Space)]
            Equals
        }
        """;

    private const string NamedToString = Usings + """
        [InputActions]
        public enum Controls
        {
            [Button(Scancode.Space)]
            ToString
        }
        """;

    private const string TwoEnums = Usings + """
        [InputActions]
        public enum Controls
        {
            [Button(Scancode.Space)]
            Jump
        }

        [InputActions]
        public enum MenuControls
        {
            [Button(Scancode.Up)]
            Up
        }
        """;

    [Test]
    public async Task ValidEnumShouldReportNothing()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, InputActionSources.Controls);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task ActionWithNoKindShouldReportKHAOS303()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, NoKind);

        await result.Reported.Should().BeEqualTo("Source1.cs(8,5): error KHAOS303: 'Jump' in 'Controls' has no kind; mark it [Button], [Axis] or [Stick]");
    }

    [Test]
    public async Task ActionWithTwoKindsShouldReportKHAOS303()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, TwoKinds);

        await result.Reported.Should().BeEqualTo("Source1.cs(10,5): error KHAOS303: 'Jump' in 'Controls' is marked both [Button] and [Stick]; give it one kind");
    }

    [Test]
    public async Task ActionNamedLikeAMemberOfInputActionsShouldWarnKHAOS304()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, NamedLikeMember);

        await result.Ids.Should().BeEqualTo("KHAOS304");
    }

    [Test]
    public async Task ActionNamedGetTypeShouldWarnKHAOS304()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, NamedGetType);

        await result.Ids.Should().BeEqualTo("KHAOS304");
    }

    [Test]
    public async Task ActionNamedToStringShouldWarnKHAOS304()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, NamedToString);

        await result.Ids.Should().BeEqualTo("KHAOS304");
    }

    [Test]
    public async Task ActionNamedEqualsShouldWarnKHAOS304()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, NamedEquals);

        await result.Ids.Should().BeEqualTo("KHAOS304");
    }

    [Test]
    public async Task SecondEnumShouldReportKHAOS301()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, TwoEnums);

        await result.Reported.Should().BeEqualTo("Source1.cs(13,13): error KHAOS301: 'MenuControls' is marked [InputActions], and so is 'Controls'; a game declares its input actions on one enum");
    }

    [Test]
    public async Task SecondEnumInAnotherFileShouldReportKHAOS301InTheOrderOfTheFiles()
    {
        const string controls = Usings + "[InputActions]\npublic enum Controls;";
        const string menu = Usings + "[InputActions]\npublic enum MenuControls;";

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, controls, menu);

        await result.Reported.Should().StartWith("Source2.cs(6,13): error KHAOS301: 'MenuControls'");
    }

    [Test]
    public async Task ActionWithAButtonAttributeOfTheGameShouldReportKHAOS303()
    {
        const string controls = """
            namespace Meadow;

            public sealed class ButtonAttribute : System.Attribute;

            [KappaDuck.Khaos.Input.InputActions]
            public enum Controls
            {
                [Button] Jump
            }
            """;

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, controls);

        await result.Ids.Should().BeEqualTo("KHAOS303");
    }

    [Test]
    public async Task ActionWithAnotherAttributeShouldReportNothing()
    {
        const string controls = Usings + "[InputActions]\npublic enum Controls\n{\n    [Button, System.Obsolete] Jump\n}";

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, controls);

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task SecondEnumShouldReportKHAOS301WhenTheGameSetsItsSeverityToNone()
    {
        CSharpCompilation compilation = TestCompilation.Create(InputActionSources.Framework, TwoEnums);
        CSharpCompilationOptions options = compilation.Options.WithSpecificDiagnosticOptions([new("KHAOS301", ReportDiagnostic.Suppress)]);

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(compilation.WithOptions(options));

        await result.Ids.Should().BeEqualTo("KHAOS301");
    }

    [Test]
    public async Task SecondEnumShouldReportKHAOS301UnderAPragma()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, "#pragma warning disable KHAOS301\n" + TwoEnums);

        await result.Ids.Should().BeEqualTo("KHAOS301");
    }

    [Test]
    public async Task EnumWithSixtyFiveActionsShouldReportKHAOS302()
    {
        string values = string.Join(",\n", Enumerable.Range(0, 65).Select(static i => $"    [Button] Action{i}"));
        string source = Usings + "[InputActions]\npublic enum Controls\n{\n" + values + "\n}\n";

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, source);

        await result.Ids.Should().BeEqualTo("KHAOS302");
    }

    [Test]
    public async Task EnumWithSixtyFourActionsShouldReportNothing()
    {
        string values = string.Join(",\n", Enumerable.Range(0, 64).Select(static i => $"    [Button] Action{i}"));
        string source = Usings + "[InputActions]\npublic enum Controls\n{\n" + values + "\n}\n";

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, source);

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task ActionsThatOnlyDifferByTheirCaseShouldWarnKHAOS305()
    {
        const string controls = """
            using KappaDuck.Khaos.Input;

            namespace Meadow;

            [InputActions]
            public enum Controls
            {
                [Button(Scancode.Space)]
                Jump,

                [Button(Scancode.A)]
                Run,

                [Button(Scancode.D)]
                jump
            }
            """;

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, controls);

        await result.CompilationErrors.Should().BeEmpty();
        await result.Reported.Should().BeEqualTo("Source1.cs(15,5): warning KHAOS305: 'jump' in 'Controls' only differs from 'Jump' by its case, so the settings always change 'Jump'; rename one of them");
    }
}
