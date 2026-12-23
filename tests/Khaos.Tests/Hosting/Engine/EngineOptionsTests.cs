// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

internal sealed class EngineOptionsTests
{
    private readonly ServiceCollection _services = new();

    [Test]
    public async Task VideoDriverShouldBeAutoByDefault()
    {
        EngineOptions engine = Bind([]);

        await engine.VideoDriver.Should().BeEqualTo(VideoDriver.Auto);
    }

    [Test]
    public async Task BindShouldReadTheVideoDriver()
    {
        EngineOptions engine = Bind(new() { ["engine:videoDriver"] = "x11" });

        await engine.VideoDriver.Should().BeEqualTo(VideoDriver.X11);
    }

    [Test]
    public async Task BindShouldRefuseAnUnknownVideoDriver()
    {
        await Assert.That(() => Bind(new() { ["engine:videoDriver"] = "7" }))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining("engine:videoDriver");
    }

    [Test]
    public async Task BindShouldFillNative()
    {
        EngineOptions engine = Bind(new() { [$"engine:native:{NativeNames.AllowScreenSaver}"] = "0" });

        await engine.Native[NativeNames.AllowScreenSaver].Should().BeEqualTo("0");
    }

    [Test]
    public async Task BindShouldWinOverTheCode()
    {
        _services.Configure<EngineOptions>(static engine => engine.Native[NativeNames.AllowScreenSaver] = "1");

        EngineOptions engine = Bind(new() { [$"engine:native:{NativeNames.AllowScreenSaver}"] = "0" });

        await engine.Native[NativeNames.AllowScreenSaver].Should().BeEqualTo("0");
    }

    [Test]
    public async Task NativeShouldIgnoreTheCaseOfNames()
    {
        _services.Configure<EngineOptions>(static engine => engine.Native[NativeNames.AllowScreenSaver] = "1");

        EngineOptions engine = Bind(new() { ["engine:native:sdl_video_allow_screensaver"] = "0" });

        await engine.Native.Count.Should().BeEqualTo(1);
    }

    [Test]
    [Arguments("VIDEO_ALLOW_SCREENSAVER", "VIDEO_ALLOW_SCREENSAVER")]
    [Arguments(NativeNames.MainCallbackRate, "graphics:maxFrameRate")]
    [Arguments(NativeNames.NoSignalHandlers, NativeNames.NoSignalHandlers)]
    [Arguments(NativeNames.RenderDriver, "graphics:renderDriver")]
    [Arguments(NativeNames.VideoDriver, "engine:videoDriver")]
    public async Task BindShouldRefuseANativeNameTheGameCannotSet(string name, string reported)
    {
        await Assert.That(() => Bind(new() { [$"engine:native:{name}"] = "1" }))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining(reported);
    }

    [Test]
    public async Task BindShouldRefuseANativeNameWithoutAValue()
    {
        await Assert.That(() => Bind(new() { [$"engine:native:{NativeNames.AllowScreenSaver}:enabled"] = "1" }))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining(NativeNames.AllowScreenSaver);
    }

    private EngineOptions Bind(Dictionary<string, string?> settings)
    {
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        EngineSettings.Register(_services, configuration);

        using ServiceProvider services = _services.BuildServiceProvider();
        return services.GetRequiredService<IOptions<EngineOptions>>().Value;
    }
}
