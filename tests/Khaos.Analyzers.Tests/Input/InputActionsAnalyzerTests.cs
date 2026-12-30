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
    public async Task ActionWithNoKindShouldReportKHAOS010()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, NoKind);

        await result.Reported.Should().BeEqualTo("Source1.cs(8,5): error KHAOS010: 'Jump' in 'Controls' has no kind; mark it [Button], [Axis] or [Stick]");
    }

    [Test]
    public async Task ActionWithTwoKindsShouldReportKHAOS010()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, TwoKinds);

        await result.Reported.Should().BeEqualTo("Source1.cs(10,5): error KHAOS010: 'Jump' in 'Controls' is marked both [Button] and [Stick]; give it one kind");
    }

    [Test]
    public async Task ActionNamedLikeAMemberOfInputActionsShouldWarnKHAOS011()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, NamedLikeMember);

        await result.Ids.Should().BeEqualTo("KHAOS011");
    }

    [Test]
    public async Task ActionNamedGetTypeShouldWarnKHAOS011()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, NamedGetType);

        await result.Ids.Should().BeEqualTo("KHAOS011");
    }

    [Test]
    public async Task ActionNamedToStringShouldWarnKHAOS011()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, NamedToString);

        await result.Ids.Should().BeEqualTo("KHAOS011");
    }

    [Test]
    public async Task ActionNamedEqualsShouldWarnKHAOS011()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, NamedEquals);

        await result.Ids.Should().BeEqualTo("KHAOS011");
    }

    [Test]
    public async Task SecondEnumShouldReportKHAOS008()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, TwoEnums);

        await result.Reported.Should().BeEqualTo("Source1.cs(13,13): error KHAOS008: 'MenuControls' is marked [InputActions], and so is 'Controls'; a game declares its input actions on one enum");
    }

    [Test]
    public async Task SecondEnumInAnotherFileShouldReportKHAOS008InTheOrderOfTheFiles()
    {
        const string controls = Usings + "[InputActions]\npublic enum Controls;";
        const string menu = Usings + "[InputActions]\npublic enum MenuControls;";

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, controls, menu);

        await result.Reported.Should().StartWith("Source2.cs(6,13): error KHAOS008: 'MenuControls'");
    }

    [Test]
    public async Task ActionWithAButtonAttributeOfTheGameShouldReportKHAOS010()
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

        await result.Ids.Should().BeEqualTo("KHAOS010");
    }

    [Test]
    public async Task ActionWithAnotherAttributeShouldReportNothing()
    {
        const string controls = Usings + "[InputActions]\npublic enum Controls\n{\n    [Button, System.Obsolete] Jump\n}";

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, controls);

        await result.Ids.Should().BeEmpty();
    }

    [Test]
    public async Task SecondEnumShouldReportKHAOS008WhenTheGameSetsItsSeverityToNone()
    {
        CSharpCompilation compilation = TestCompilation.Create(InputActionSources.Framework, TwoEnums);
        CSharpCompilationOptions options = compilation.Options.WithSpecificDiagnosticOptions([new("KHAOS008", ReportDiagnostic.Suppress)]);

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(compilation.WithOptions(options));

        await result.Ids.Should().BeEqualTo("KHAOS008");
    }

    [Test]
    public async Task SecondEnumShouldReportKHAOS008UnderAPragma()
    {
        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, "#pragma warning disable KHAOS008\n" + TwoEnums);

        await result.Ids.Should().BeEqualTo("KHAOS008");
    }

    [Test]
    public async Task EnumWithSixtyFiveActionsShouldReportKHAOS009()
    {
        string values = string.Join(",\n", Enumerable.Range(0, 65).Select(static i => $"    [Button] Action{i}"));
        string source = Usings + "[InputActions]\npublic enum Controls\n{\n" + values + "\n}\n";

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, source);

        await result.Ids.Should().BeEqualTo("KHAOS009");
    }

    [Test]
    public async Task EnumWithSixtyFourActionsShouldReportNothing()
    {
        string values = string.Join(",\n", Enumerable.Range(0, 64).Select(static i => $"    [Button] Action{i}"));
        string source = Usings + "[InputActions]\npublic enum Controls\n{\n" + values + "\n}\n";

        AnalyzerResult result = await AnalyzerRunner<InputActionsAnalyzer>.RunAsync(InputActionSources.Framework, source);

        await result.Ids.Should().BeEmpty();
    }
}
