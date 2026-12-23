// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting;
using KappaDuck.Khaos.Hosting.Logging.Console;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KappaDuck.Khaos.Tests.Hosting.Logging.Console;

internal sealed class ConsoleLogOptionsTests
{
    private readonly ServiceCollection _services = new();

    [Test]
    public async Task ConfigureConsoleShouldApplyToTheConsole()
    {
        _services.AddLogging(static logging => logging.ConfigureConsole(static console => console.UseUtcTimestamp = true));

        ConsoleLogOptions console = Bind([]);

        await console.UseUtcTimestamp.Should().BeTrue();
    }

    [Test]
    public async Task BindShouldReadEverySetting()
    {
        ConsoleLogOptions console = Bind(new()
        {
            ["logging:console:colorMode"] = "Never",
            ["logging:console:maxQueueLength"] = "100",
            ["logging:console:queueFullMode"] = "Drop",
            ["logging:console:timestampFormat"] = "HH:mm",
            ["logging:console:useUtcTimestamp"] = "true"
        });

        await console.ColorMode.Should().BeEqualTo(ConsoleColorMode.Never);
        await console.MaxQueueLength.Should().BeEqualTo(100);
        await console.QueueFullMode.Should().BeEqualTo(ConsoleQueueFullMode.Drop);
        await console.TimestampFormat.Should().BeEqualTo("HH:mm");
        await console.UseUtcTimestamp.Should().BeTrue();
    }

    [Test]
    public async Task BindShouldAcceptAnEmptyTimestampFormat()
    {
        ConsoleLogOptions console = Bind(new() { ["logging:console:timestampFormat"] = "" });

        await console.TimestampFormat.Should().BeEqualTo(string.Empty);
    }

    [Test]
    public async Task BindShouldWinOverConfigureConsole()
    {
        _services.AddLogging(static logging => logging.ConfigureConsole(static console => console.ColorMode = ConsoleColorMode.Always));

        ConsoleLogOptions console = Bind(new() { ["logging:console:colorMode"] = "Never" });

        await console.ColorMode.Should().BeEqualTo(ConsoleColorMode.Never);
    }

    [Test]
    [Arguments("logging:console:colorMode", "Rainbow")]
    [Arguments("logging:console:maxQueueLength", "0")]
    [Arguments("logging:console:queueFullMode", "Block")]
    [Arguments("logging:console:timestampFormat", "x")]
    public async Task BindShouldRefuseAnInvalidSetting(string key, string value)
    {
        await Assert.That(() => Bind(new() { [key] = value }))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining(key);
    }

    [Test]
    public async Task ConfigureConsoleShouldRefuseAQueueWithoutRoom()
    {
        _services.AddLogging(static logging => logging.ConfigureConsole(static console => console.MaxQueueLength = 0));

        await Assert.That(() => Bind([]))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining("logging:console:maxQueueLength");
    }

    private ConsoleLogOptions Bind(Dictionary<string, string?> settings)
    {
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        ConsoleLogSettings.Register(_services, configuration);

        using ServiceProvider services = _services.BuildServiceProvider();
        return services.GetRequiredService<IOptions<ConsoleLogOptions>>().Value;
    }
}
