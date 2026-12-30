// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Analyzers.Input.Helpers;
using KappaDuck.Khaos.Analyzers.Shared;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Globalization;

namespace KappaDuck.Khaos.Analyzers.Input;

[Generator(LanguageNames.CSharp)]
public sealed class InputActionsGenerator : IIncrementalGenerator
{
    private const string Definition = "global::KappaDuck.Khaos.Input.InputActionDefinition";
    private const string InputActionsType = "global::KappaDuck.Khaos.Input.InputActions";
    private const string SetBase = "global::KappaDuck.Khaos.Input.InputActionSetAttribute";
    private const string SetsTracking = "InputActionSets";

    /// <inheritdoc/>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<InputActionSet> sets = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                InputActionRules.AttributeName,
                static (node, _) => node is EnumDeclarationSyntax,
                static (syntax, token) => InputActionSetReader.Read((INamedTypeSymbol)syntax.TargetSymbol, token))
            .WithTrackingName(SetsTracking);

        context.RegisterSourceOutput(sets, static (output, set) => output.AddSource(HintName(set), Emit(set)));
    }

    private static string HintName(InputActionSet set)
        => set.Namespace is null ? $"{set.Name}.InputActions.g.cs" : $"{set.Namespace}.{set.Name}.InputActions.g.cs";

    private static string Emit(InputActionSet set)
    {
        using CodeSourceBuilder builder = new();
        string setType = set.Namespace is null ? $"global::{SetName(set)}" : $"global::{set.Namespace}.{SetName(set)}";

        builder.AppendLine($"[assembly: {setType}]")
               .AppendLine();

        if (set.Namespace is not null)
        {
            builder.AppendLine($"namespace {set.Namespace};")
                   .AppendLine();
        }

        builder.AppendLine("/// <summary>")
               .AppendLine($"/// The input actions of <c>{set.Name}</c>, read as properties of <see cref=\"{InputActionsType["global::".Length..]}\"/>.")
               .AppendLine("/// </summary>");

        ReadOnlySpan<InputAction> actions = set.Actions.AsSpan();

        using (builder.AppendBlock($"{set.Accessibility} static class {ClassName(set)}"))
            EmitProperties(builder, set);

        builder.AppendLine()
               .AppendLine("/// <summary>")
               .AppendLine($"/// Gives Khaos the input actions of <c>{set.Name}</c> when the game starts.")
               .AppendLine("/// </summary>")
               .AppendLine("[global::System.AttributeUsage(global::System.AttributeTargets.Assembly, Inherited = false)]");

        using (builder.AppendBlock($"internal sealed class {SetName(set)} : {SetBase}"))
        {
            EmitActions(builder, actions);
        }

        return builder.ToString();

        static string SetName(InputActionSet set) => set.Name + "InputActionsAttribute";

        static string ClassName(InputActionSet set) => set.Name + "InputActions";
    }

    private static void EmitProperties(CodeSourceBuilder builder, InputActionSet set)
    {
        ReadOnlySpan<InputAction> actions = set.Actions.AsSpan();

        using (builder.AppendBlock($"extension({InputActionsType} actions)"))
        {
            for (int i = 0; i < actions.Length; i++)
            {
                InputAction action = actions[i];

                if (i > 0)
                    builder.AppendLine();

                EmitDocumentation(builder, set, action);
                builder.AppendLine($"public global::KappaDuck.Khaos.Input.Input{action.Kind} {Identifiers.Escape(action.Name)} => actions.{action.Kind}({i.ToString(CultureInfo.InvariantCulture)});");
            }
        }
    }

    private static void EmitDocumentation(CodeSourceBuilder builder, InputActionSet set, InputAction action)
    {
        if (action.Documented)
        {
            builder.AppendLine($"/// <inheritdoc cref=\"{set.FullName}.{Identifiers.Escape(action.Name)}\"/>");
            return;
        }

        builder.AppendLine("/// <summary>")
               .AppendLine($"/// Gets the input action <c>{action.Name}</c>, {Describe(action.Kind)}.")
               .AppendLine("/// </summary>");

        static string Describe(string kind) => kind switch
        {
            "Axis" => "which reads from -1 to 1",
            "Stick" => "which reads a direction",
            _ => "which is held or not"
        };
    }

    private static void EmitActions(CodeSourceBuilder builder, ReadOnlySpan<InputAction> actions)
    {
        builder.AppendLine("/// <inheritdoc/>");

        if (actions.IsEmpty)
        {
            builder.AppendLine($"public override {Definition}[] CreateActions() => [];");
            return;
        }

        using (builder.AppendBlock($"public override {Definition}[] CreateActions()"))
        {
            builder.AppendLine("return")
                   .AppendLine("[");

            for (int i = 0; i < actions.Length; i++)
            {
                InputAction action = actions[i];
                string bindings = action.Bindings.IsEmpty ? string.Empty : ", " + string.Join(", ", action.Bindings.AsSpan().ToArray());

                builder.AppendLine($"    {Definition}.{action.Kind}(\"{action.Name}\"{bindings}),");
            }

            builder.AppendLine("];");
        }
    }
}
