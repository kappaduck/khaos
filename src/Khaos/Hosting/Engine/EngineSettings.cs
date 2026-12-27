// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Collections.Frozen;

namespace KappaDuck.Khaos.Hosting.Engine;

internal sealed class EngineSettings(IConfigurationSection section) : SettingReader<EngineOptions>(section)
{
    private const string Prefix = "SDL_";

    private static readonly FrozenSet<string> _invariants = FrozenSet.Create(StringComparer.OrdinalIgnoreCase, SDL3.NoSignalHandlers);

    private static readonly FrozenDictionary<string, string> _ownedByOptions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        [SDL3.MainCallbackRate] = "graphics:maxFrameRate",
        [SDL3.RenderDriver] = "graphics:renderDriver",
        [SDL3.VideoDriver] = "engine:videoDriver"
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    internal static void Register(IServiceCollection services, IConfiguration configuration)
    {
        IConfigurationSection section = configuration.GetSection(EngineOptions.Section);

        _ = services.AddSingleton(static provider => provider.GetRequiredService<IOptions<EngineOptions>>().Value);
        _ = services.AddOptions<EngineOptions>()
                    .PostConfigure(options => new EngineSettings(section).ApplyTo(options))
                    .ValidateOnStart();
    }

    protected override void Bind(EngineOptions options)
    {
        options.VideoDriver = ReadEnum("videoDriver", options.VideoDriver);

        foreach (IConfigurationSection setting in Section.GetSection(EngineOptions.NativeSection).GetChildren())
        {
            if (setting.Value is string value)
            {
                options.Native[setting.Key] = value;
            }
            else
            {
                Fail($"The setting {setting.Path} needs a value");
            }
        }

        foreach (string name in options.Native.Keys)
        {
            if (!name.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
            {
                Fail($"The setting {EngineOptions.Section}:{EngineOptions.NativeSection}:{name} is not a native setting. Their names start with {Prefix}, such as SDL_VIDEO_ALLOW_SCREENSAVER");
            }
            else if (_ownedByOptions.TryGetValue(name, out string? option))
            {
                Fail($"The native setting {name} comes from the setting {option}. Use {option} instead");
            }
            else if (_invariants.Contains(name))
            {
                Fail($"The native setting {name} is kept by Khaos and cannot be changed");
            }
        }
    }
}
