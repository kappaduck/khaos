// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KappaDuck.Khaos.Tests.Windowing;

internal sealed class WindowOptionsTests
{
    private readonly ServiceCollection _services = new();

    [Test]
    public async Task SizeShouldBe1280By720ByDefault()
    {
        WindowOptions window = Bind([]);

        await window.Width.Should().BeEqualTo(1280);
        await window.Height.Should().BeEqualTo(720);
    }

    [Test]
    public async Task DisplayAndPositionShouldBeNullByDefault()
    {
        WindowOptions window = Bind([]);

        await window.Display.Should().BeNull();
        await window.Position.Should().BeNull();
    }

    [Test]
    public async Task BindShouldReadEverySetting()
    {
        WindowOptions window = Bind(new()
        {
            ["window:borderless"] = "true",
            ["window:display"] = "U28E590 #2",
            ["window:fullscreen"] = "true",
            ["window:height"] = "480",
            ["window:resizable"] = "true",
            ["window:title"] = "Pong",
            ["window:width"] = "640"
        });

        await window.Borderless.Should().BeTrue();
        await window.Display.Should().BeEqualTo("U28E590 #2");
        await window.Fullscreen.Should().BeTrue();
        await window.Height.Should().BeEqualTo(480);
        await window.Resizable.Should().BeTrue();
        await window.Title.Should().BeEqualTo("Pong");
        await window.Width.Should().BeEqualTo(640);
    }

    [Test]
    public async Task BindShouldKeepTheCodeWithoutASetting()
    {
        _services.Configure<WindowOptions>(static window => window.Title = "Ball");

        WindowOptions window = Bind([]);

        await window.Title.Should().BeEqualTo("Ball");
    }

    [Test]
    public async Task BindShouldWinOverTheCode()
    {
        _services.Configure<WindowOptions>(static window => window.Title = "Ball");

        WindowOptions window = Bind(new() { ["window:title"] = "Pong" });

        await window.Title.Should().BeEqualTo("Pong");
    }

    [Test]
    public async Task BindShouldIgnoreAPosition()
    {
        _services.Configure<WindowOptions>(static window => window.Position = new PointI(40, 30));

        WindowOptions window = Bind(new() { ["window:position:x"] = "120", ["window:position:y"] = "-80" });

        await window.Position.Should().BeEqualTo(new PointI(40, 30));
    }

    [Test]
    [Arguments("window:borderless", "maybe")]
    [Arguments("window:fullscreen", "maybe")]
    [Arguments("window:height", "0")]
    [Arguments("window:height", "tall")]
    [Arguments("window:resizable", "maybe")]
    [Arguments("window:width", "0")]
    [Arguments("window:width", "wide")]
    public async Task BindShouldRefuseAnInvalidSetting(string key, string value)
    {
        await Assert.That(() => Bind(new() { [key] = value }))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining(key);
    }

    private WindowOptions Bind(Dictionary<string, string?> settings)
    {
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        WindowSettings.Register(_services, configuration);

        using ServiceProvider services = _services.BuildServiceProvider();
        return services.GetRequiredService<IOptions<WindowOptions>>().Value;
    }
}
