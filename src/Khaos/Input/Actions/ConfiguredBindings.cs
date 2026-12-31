// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Input.Actions;

internal static partial class ConfiguredBindings
{
    internal static void Apply(IReadOnlyDictionary<string, string?[]> settings, InputActionTable actions, ILogger logger)
    {
        foreach ((string name, string?[] texts) in settings)
        {
            int action = Find(actions, name);

            if (action < 0)
            {
                UnknownAction(logger, InputOptions.Section, name, NamesOf(actions));
                continue;
            }

            if (TryRead(actions, action, texts, logger, out InputBinding[] bindings))
                actions.StartWith(action, bindings);
        }
    }

    private static int Find(InputActionTable actions, string name)
    {
        for (int action = 0; action < actions.Count; action++)
        {
            if (string.Equals(actions.NameOf(action), name, StringComparison.OrdinalIgnoreCase))
                return action;
        }

        return -1;
    }

    private static string NamesOf(InputActionTable actions)
    {
        string[] names = new string[actions.Count];

        for (int action = 0; action < names.Length; action++)
            names[action] = actions.NameOf(action);

        return string.Join(", ", names);
    }

    private static bool TryRead(InputActionTable actions, int action, string?[] texts, ILogger logger, out InputBinding[] bindings)
    {
        InputActionKind kind = actions.KindOf(action);
        string kept = string.Join(' ', actions.BindingsOf(action).ToArray());
        bindings = new InputBinding[texts.Length];

        for (int i = 0; i < texts.Length; i++)
        {
            if (!InputBinding.TryParse(texts[i], out InputBinding binding))
            {
                BindingNotRead(logger, InputOptions.Section, actions.NameOf(action), texts[i], kept);
                return false;
            }

            if (!binding.Fits(kind))
            {
                BindingDoesNotFit(logger, InputOptions.Section, actions.NameOf(action), binding.ToString(), kind.ToString().ToLowerInvariant(), kept);
                return false;
            }

            bindings[i] = binding;
        }

        return true;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The setting {Section}:actions:{Action} holds {Binding}, which cannot drive a {Kind} action. {Action} keeps {Bindings}.")]
    private static partial void BindingDoesNotFit(ILogger logger, string section, string action, string binding, string kind, string bindings);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The setting {Section}:actions:{Action} holds '{Binding}', which is not a binding Khaos can read, such as Key.Space or Gamepad.South. {Action} keeps {Bindings}.")]
    private static partial void BindingNotRead(ILogger logger, string section, string action, string? binding, string bindings);

    [LoggerMessage(Level = LogLevel.Warning, Message = "The setting {Section}:actions:{Action} names no input action of the game. The actions are {Actions}.")]
    private static partial void UnknownAction(ILogger logger, string section, string action, string actions);
}
