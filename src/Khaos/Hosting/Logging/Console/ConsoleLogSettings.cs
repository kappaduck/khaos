// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace KappaDuck.Khaos.Hosting.Logging.Console;

internal sealed class ConsoleLogSettings(IConfigurationSection section) : SettingReader<ConsoleLogOptions>(section)
{
    internal static void Register(IServiceCollection services, IConfiguration configuration)
    {
        IConfigurationSection section = configuration.GetSection(ConsoleLogOptions.Section);

        _ = services.AddSingleton(static provider => provider.GetRequiredService<IOptions<ConsoleLogOptions>>().Value);
        _ = services.AddOptions<ConsoleLogOptions>()
                    .PostConfigure(options => new ConsoleLogSettings(section).ApplyTo(options))
                    .ValidateOnStart();
    }

    protected override void Bind(ConsoleLogOptions options)
    {
        options.ColorMode = ReadEnum("colorMode", options.ColorMode);
        options.MaxQueueLength = ReadInteger("maxQueueLength", options.MaxQueueLength);
        options.QueueFullMode = ReadEnum("queueFullMode", options.QueueFullMode);
        options.TimestampFormat = ReadText("timestampFormat", options.TimestampFormat);
        options.UseUtcTimestamp = ReadBoolean("useUtcTimestamp", options.UseUtcTimestamp);

        if (options.MaxQueueLength < 1)
            Fail($"The setting {ConsoleLogOptions.Section}:maxQueueLength must be 1 or more, but it is {options.MaxQueueLength}");

        if (!string.IsNullOrEmpty(options.TimestampFormat) && !IsTimeFormat(options.TimestampFormat))
            Fail($"The setting {ConsoleLogOptions.Section}:timestampFormat is not a time format: '{options.TimestampFormat}'");
    }

    private static bool IsTimeFormat(string format)
    {
        try
        {
            _ = DateTimeOffset.UnixEpoch.ToString(format, CultureInfo.InvariantCulture);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
