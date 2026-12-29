// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace KappaDuck.Khaos;

internal sealed class LoopSettings(IConfigurationSection section) : SettingReader<LoopOptions>(section)
{
    private const int MaxFixedRate = 1000;
    private const double MaxFrameSeconds = 1;

    private static readonly string _frameTimeRange = $"between one fixed step and {MaxFrameSeconds} second";

    internal static void Register(IServiceCollection services, IConfiguration configuration)
    {
        IConfigurationSection section = configuration.GetSection(LoopOptions.Section);

        _ = services.AddSingleton(static provider => provider.GetRequiredService<IOptions<LoopOptions>>().Value);
        _ = services.AddOptions<LoopOptions>()
                    .PostConfigure(options => new LoopSettings(section).ApplyTo(options))
                    .ValidateOnStart();
    }

    protected override void Bind(LoopOptions options)
    {
        options.MaxFrameTime = ReadFrameTime("maxFrameTime", options.MaxFrameTime);
        options.PauseWhenMinimized = ReadBoolean("pauseWhenMinimized", options.PauseWhenMinimized);

        if (options.FixedRate is <= 0 or > MaxFixedRate)
        {
            Fail($"{nameof(LoopOptions)}.{nameof(LoopOptions.FixedRate)} must be between 1 and {MaxFixedRate}, but it is {options.FixedRate}");
            return;
        }

        TimeSpan step = TimeSpan.FromTicks(TimeSpan.TicksPerSecond / options.FixedRate);

        if (options.MaxFrameTime < step || options.MaxFrameTime > TimeSpan.FromSeconds(MaxFrameSeconds))
        {
            string seconds = options.MaxFrameTime.TotalSeconds.ToString(CultureInfo.InvariantCulture);
            Fail($"The setting {LoopOptions.Section}:maxFrameTime must be {_frameTimeRange}, but it is {seconds}");
        }
    }

    private TimeSpan ReadFrameTime(string key, TimeSpan current)
    {
        if (!TryGetValue(key, out string? value))
            return current;

        if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double seconds))
            return Refuse(key, value, Number, current);

        return seconds is >= 0 and <= MaxFrameSeconds ? TimeSpan.FromSeconds(seconds) : Refuse(key, value, _frameTimeRange, current);
    }
}
