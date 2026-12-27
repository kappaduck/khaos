// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KappaDuck.Khaos.Graphics;

internal sealed class GraphicsSettings(IConfigurationSection section) : SettingReader<GraphicsOptions>(section)
{
    internal static void Register(IServiceCollection services, IConfiguration configuration)
    {
        IConfigurationSection section = configuration.GetSection(GraphicsOptions.Section);

        _ = services.AddSingleton(static provider => provider.GetRequiredService<IOptions<GraphicsOptions>>().Value);
        _ = services.AddOptions<GraphicsOptions>()
                    .PostConfigure(options => new GraphicsSettings(section).ApplyTo(options))
                    .ValidateOnStart();
    }

    protected override void Bind(GraphicsOptions options)
    {
        options.LetterboxColor = ReadColor("letterboxColor", options.LetterboxColor);
        options.MaxFrameRate = ReadInteger("maxFrameRate", options.MaxFrameRate);
        options.PixelArt = ReadBoolean("pixelArt", options.PixelArt);
        options.RenderDriver = ReadEnum("renderDriver", options.RenderDriver);
        options.Scaling = ReadEnum("scaling", options.Scaling);
        options.VSync = ReadVSync("vsync", options.VSync);

        if (options.MaxFrameRate < 0)
            Fail($"The setting {GraphicsOptions.Section}:maxFrameRate must be 0 or more, but it is {options.MaxFrameRate}");
    }

    private Color ReadColor(string key, Color current)
    {
        if (!TryGetValue(key, out string? value))
            return current;

        return Color.TryFromHex(value, out Color color) ? color : Refuse(key, value, "a color such as #101820", current);
    }

    private VSync ReadVSync(string key, VSync current)
    {
        if (!TryGetValue(key, out string? value))
            return current;

        return VSync.TryParse(value, out VSync vsync) ? vsync : Refuse(key, value, "true, false, adaptive or a number of refreshes from 1 to 4", current);
    }
}
