// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting;
using KappaDuck.Khaos.Input.Gamepads;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace KappaDuck.Khaos.Input;

internal sealed class InputSettings(IConfigurationSection section) : SettingReader<InputOptions>(section)
{
    private const string ActionsSection = "actions";

    internal static void Register(IServiceCollection services, IConfiguration configuration)
    {
        IConfigurationSection section = configuration.GetSection(InputOptions.Section);

        _ = services.AddSingleton(static provider => provider.GetRequiredService<IOptions<InputOptions>>().Value);
        _ = services.AddOptions<InputOptions>()
                    .PostConfigure(options => new InputSettings(section).ApplyTo(options))
                    .ValidateOnStart();
    }

    protected override void Bind(InputOptions options)
    {
        GamepadOptions gamepads = options.Gamepads;

        gamepads.DeadZone = ReadSingle("gamepads:deadZone", gamepads.DeadZone);
        gamepads.Enabled = ReadBoolean("gamepads:enabled", gamepads.Enabled);
        gamepads.RumbleStrength = ReadSingle("gamepads:rumbleStrength", gamepads.RumbleStrength);

        if (Section["gamepads:mappingsPath"] is string mappings)
            gamepads.MappingsPath = string.IsNullOrWhiteSpace(mappings) ? null : mappings;

        options.ActionBindings = ActionsOf(Section.GetSection(ActionsSection)) ?? options.ActionBindings;

        CheckRange("gamepads:deadZone", gamepads.DeadZone, RadialDeadZone.Largest);
        CheckRange("gamepads:rumbleStrength", gamepads.RumbleStrength, 1f);
    }

    private void CheckRange(string key, float value, float largest)
    {
        if (value >= 0f && value <= largest)
            return;

        Fail(string.Create(CultureInfo.InvariantCulture, $"The setting {InputOptions.Section}:{key} must be between 0 and {largest}, but it is {value}"));
    }

    private static Dictionary<string, string?[]>? ActionsOf(IConfigurationSection section)
    {
        Dictionary<string, string?[]>? actions = null;

        foreach (IConfigurationSection action in section.GetChildren())
        {
            actions ??= [with(StringComparer.OrdinalIgnoreCase)];
            actions[action.Key] = BindingsOf(action);
        }

        return actions;
    }

    private static string?[] BindingsOf(IConfigurationSection action)
    {
        if (!string.IsNullOrWhiteSpace(action.Value))
            return [action.Value];

        List<string?> bindings = [];

        foreach (IConfigurationSection binding in action.GetChildren())
            bindings.Add(binding.Value);

        return action.Value is null && bindings.Count == 0 ? [null] : [.. bindings];
    }
}
