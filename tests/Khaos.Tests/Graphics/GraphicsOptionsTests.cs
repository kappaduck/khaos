// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KappaDuck.Khaos.Tests.Graphics;

internal sealed class GraphicsOptionsTests
{
    private readonly ServiceCollection _services = new();

    [Test]
    public async Task LetterboxColorShouldBeBlackByDefault()
    {
        GraphicsOptions graphics = Bind([]);

        await graphics.LetterboxColor.Should().BeEqualTo(Color.Black);
    }

    [Test]
    public async Task MaxFrameRateShouldBe0ByDefault()
    {
        GraphicsOptions graphics = Bind([]);

        await graphics.MaxFrameRate.Should().BeZero();
    }

    [Test]
    public async Task PixelArtShouldBeFalseByDefault()
    {
        GraphicsOptions graphics = Bind([]);

        await graphics.PixelArt.Should().BeFalse();
    }

    [Test]
    public async Task RenderDriverShouldBeAutoByDefault()
    {
        GraphicsOptions graphics = Bind([]);

        await graphics.RenderDriver.Should().BeEqualTo(RenderDriver.Auto);
    }

    [Test]
    public async Task ScalingShouldBeLetterboxByDefault()
    {
        GraphicsOptions graphics = Bind([]);

        await graphics.Scaling.Should().BeEqualTo(Scaling.Letterbox);
    }

    [Test]
    public async Task VSyncShouldBeEnabledByDefault()
    {
        GraphicsOptions graphics = Bind([]);

        await graphics.VSync.Should().BeEqualTo(VSync.Enabled);
    }

    [Test]
    public async Task BindShouldReadEverySetting()
    {
        GraphicsOptions graphics = Bind(new()
        {
            ["graphics:letterboxColor"] = "#101820",
            ["graphics:maxFrameRate"] = "60",
            ["graphics:pixelArt"] = "true",
            ["graphics:renderDriver"] = "vulkan",
            ["graphics:scaling"] = "integerScale",
            ["graphics:vsync"] = "2"
        });

        await graphics.LetterboxColor.Should().BeEqualTo(new Color(16, 24, 32));
        await graphics.MaxFrameRate.Should().BeEqualTo(60);
        await graphics.PixelArt.Should().BeTrue();
        await graphics.RenderDriver.Should().BeEqualTo(RenderDriver.Vulkan);
        await graphics.Scaling.Should().BeEqualTo(Scaling.IntegerScale);
        await graphics.VSync.Should().BeEqualTo(VSync.Every(2));
    }

    [Test]
    public async Task BindShouldKeepTheCodeWhenASettingIsEmpty()
    {
        _services.Configure<GraphicsOptions>(static graphics =>
        {
            graphics.LetterboxColor = Color.Teal;
            graphics.VSync = VSync.Adaptive;
        });

        GraphicsOptions graphics = Bind(new() { ["graphics:letterboxColor"] = "", ["graphics:vsync"] = "" });

        await graphics.LetterboxColor.Should().BeEqualTo(Color.Teal);
        await graphics.VSync.Should().BeEqualTo(VSync.Adaptive);
    }

    [Test]
    public async Task BindShouldWinOverTheCode()
    {
        _services.Configure<GraphicsOptions>(static graphics => graphics.VSync = VSync.Adaptive);

        GraphicsOptions graphics = Bind(new() { ["graphics:vsync"] = "false" });

        await graphics.VSync.Should().BeEqualTo(VSync.Disabled);
    }

    [Test]
    [Arguments("graphics:letterboxColor", "night")]
    [Arguments("graphics:maxFrameRate", "-5")]
    [Arguments("graphics:pixelArt", "blurry")]
    [Arguments("graphics:renderDriver", "glide")]
    [Arguments("graphics:scaling", "zoom")]
    [Arguments("graphics:vsync", "maybe")]
    [Arguments("graphics:vsync", "60")]
    public async Task BindShouldRefuseAnInvalidSetting(string key, string value)
    {
        await Assert.That(() => Bind(new() { [key] = value }))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining(key);
    }

    [Test]
    public async Task BindShouldRefuseANegativeMaxFrameRateOfTheCode()
    {
        _services.Configure<GraphicsOptions>(static graphics => graphics.MaxFrameRate = -1);

        await Assert.That(() => Bind([]))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining("graphics:maxFrameRate");
    }

    private GraphicsOptions Bind(Dictionary<string, string?> settings)
    {
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        GraphicsSettings.Register(_services, configuration);

        using ServiceProvider services = _services.BuildServiceProvider();
        return services.GetRequiredService<IOptions<GraphicsOptions>>().Value;
    }
}
