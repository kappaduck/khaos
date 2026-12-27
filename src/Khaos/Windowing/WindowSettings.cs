// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KappaDuck.Khaos.Windowing;

internal sealed class WindowSettings(IConfigurationSection section) : SettingReader<WindowOptions>(section)
{
    internal static void Register(IServiceCollection services, IConfiguration configuration)
    {
        IConfigurationSection section = configuration.GetSection(WindowOptions.Section);

        _ = services.AddOptions<WindowOptions>()
                    .PostConfigure(options => new WindowSettings(section).ApplyTo(options))
                    .ValidateOnStart();
    }

    protected override void Bind(WindowOptions options)
    {
        options.Borderless = ReadBoolean("borderless", options.Borderless);
        options.Display = ReadText("display", options.Display);
        options.Fullscreen = ReadBoolean("fullscreen", options.Fullscreen);
        options.Height = ReadInteger("height", options.Height);
        options.Resizable = ReadBoolean("resizable", options.Resizable);
        options.Title = ReadText("title", options.Title);
        options.Width = ReadInteger("width", options.Width);

        FailUnlessPositive("width", options.Width);
        FailUnlessPositive("height", options.Height);
    }

    private void FailUnlessPositive(string key, int value)
    {
        if (value <= 0)
            Fail($"The setting {WindowOptions.Section}:{key} must be greater than 0, but it is {value}");
    }
}
