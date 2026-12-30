// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Hosting;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Hosting.Logging.Console;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace KappaDuck.Khaos.Tests.Hosting;

[NotInParallel(Sequential.Engine)]
internal sealed class KhaosApplicationBuilderTests : IDisposable
{
    private const string BuildEnvironment = TestHost.BuildEnvironment;
    private const string DotnetEnvironment = TestHost.DotnetEnvironment;
    private const string DotnetLives = "DOTNET_GAME__LIVES";
    private const string KhaosEnvironment = TestHost.KhaosEnvironment;
    private const string KhaosLives = "KHAOS_GAME__LIVES";
    private const string Lives = "game:lives";

    private readonly TestHost _host = new();

    public KhaosApplicationBuilderTests()
    {
        TestHost.ForgetEnvironment();
        ForgetLives();
    }

    public void Dispose()
    {
        ForgetLives();
        _host.Delete();
    }

    [Test]
    public async Task ConfigurationShouldIgnoreDotnetVariables()
    {
        Environment.SetEnvironmentVariable(DotnetLives, "7");

        KhaosApplicationBuilder builder = _host.Create();

        await builder.Configuration[Lives].Should().BeNull();
    }

    [Test]
    public async Task ConfigurationShouldIgnoreTheFileOfAnotherEnvironment()
    {
        WriteSettings("appsettings.Staging.json", 5);

        KhaosApplicationBuilder builder = _host.Create();

        await builder.Configuration[Lives].Should().BeNull();
    }

    [Test]
    public async Task ConfigurationShouldPreferKhaosVariablesOverTheEnvironmentFile()
    {
        AppContext.SetData(BuildEnvironment, Environments.Development);
        WriteSettings("appsettings.Development.json", 5);
        Environment.SetEnvironmentVariable(KhaosLives, "7");

        KhaosApplicationBuilder builder = _host.Create();

        await builder.Configuration[Lives].Should().BeEqualTo("7");
    }

    [Test]
    public async Task ConfigurationShouldPreferTheCommandLineOverKhaosVariables()
    {
        Environment.SetEnvironmentVariable(KhaosLives, "7");

        KhaosApplicationBuilder builder = _host.Create("--game:lives", "9");

        await builder.Configuration[Lives].Should().BeEqualTo("9");
    }

    [Test]
    public async Task ConfigurationShouldPreferTheEnvironmentFileOverAppSettings()
    {
        AppContext.SetData(BuildEnvironment, Environments.Development);
        WriteSettings("appsettings.json", 3);
        WriteSettings("appsettings.Development.json", 5);

        KhaosApplicationBuilder builder = _host.Create();

        await builder.Configuration[Lives].Should().BeEqualTo("5");
    }

    [Test]
    public async Task ConfigurationShouldReadAppSettings()
    {
        WriteSettings("appsettings.json", 3);

        KhaosApplicationBuilder builder = _host.Create();

        await builder.Configuration[Lives].Should().BeEqualTo("3");
    }

    [Test]
    public async Task ConfigurationShouldReadAppSettingsAgainWhenAnotherSourceIsRemoved()
    {
        WriteSettings("appsettings.json", 3);
        KhaosApplicationBuilder builder = _host.Create("--game:lives", "9");

        builder.Configuration.Sources.RemoveAt(builder.Configuration.Sources.Count - 1);

        await builder.Configuration[Lives].Should().BeEqualTo("3");
    }

    [Test]
    [Arguments("{ \"game\": ")]
    [Arguments("[]")]
    public async Task CreateShouldNameTheSettingsThatCannotBeRead(string json)
    {
        _host.Write("appsettings.json", json);

        await Assert.That(() => _host.Create())
                    .ThrowsExactly<InvalidDataException>()
                    .WithMessageContaining("appsettings.json");
    }

    [Test]
    public async Task ContentRootFileProviderShouldGiveTheFilesOfTheGame()
    {
        WriteSettings("appsettings.json", 3);

        KhaosApplicationBuilder builder = _host.Create();

        await builder.Environment.ContentRootFileProvider.GetFileInfo("appsettings.json").Exists.Should().BeTrue();
    }

    [Test]
    public async Task ConfigureEngineShouldReachTheEngineOptions()
    {
        KhaosApplicationBuilder builder = _host.Create().ConfigureEngine(static engine => engine.VideoDriver = VideoDriver.X11);
        await using ServiceProvider services = builder.Services.BuildServiceProvider();

        EngineOptions engine = services.GetRequiredService<IOptions<EngineOptions>>().Value;

        await engine.VideoDriver.Should().BeEqualTo(VideoDriver.X11);
    }

    [Test]
    public async Task ConfigureEngineShouldReturnTheBuilder()
    {
        KhaosApplicationBuilder builder = _host.Create();

        KhaosApplicationBuilder returned = builder.ConfigureEngine(static _ => { });

        await returned.Should().BeSameReferenceAs(builder);
    }

    [Test]
    public async Task ConfigureLoggingShouldReturnTheBuilder()
    {
        KhaosApplicationBuilder builder = _host.Create();

        KhaosApplicationBuilder returned = builder.ConfigureLogging(static _ => { });

        await returned.Should().BeSameReferenceAs(builder);
    }

    [Test]
    public async Task ContentRootPathShouldBeTheFolderOfTheGame()
    {
        KhaosApplicationBuilder builder = KhaosApplication.CreateBuilder();

        await builder.Environment.ContentRootPath.Should().BeEqualTo(AppContext.BaseDirectory);
    }

    [Test]
    public async Task EnvironmentShouldBeAService()
    {
        KhaosApplicationBuilder builder = _host.Create();

        await using ServiceProvider services = builder.Services.BuildServiceProvider();

        await services.GetRequiredService<IHostEnvironment>().Should().BeSameReferenceAs(builder.Environment);
    }

    [Test]
    public async Task ApplicationNameShouldBeTheNameOfTheProgram()
    {
        KhaosApplicationBuilder builder = _host.Create();

        await builder.Environment.ApplicationName.Should().BeEqualTo("KappaDuck.Khaos.Tests");
    }

    [Test]
    public async Task EnvironmentShouldBeProductionWhenNothingNamesIt()
    {
        KhaosApplicationBuilder builder = _host.Create();

        await builder.Environment.EnvironmentName.Should().BeEqualTo(Environments.Production);
    }

    [Test]
    public async Task EnvironmentShouldComeFromTheBuild()
    {
        AppContext.SetData(BuildEnvironment, Environments.Staging);

        KhaosApplicationBuilder builder = _host.Create();

        await builder.Environment.EnvironmentName.Should().BeEqualTo(Environments.Staging);
    }

    [Test]
    public async Task EnvironmentShouldPreferDotnetEnvironmentOverTheBuild()
    {
        AppContext.SetData(BuildEnvironment, Environments.Staging);
        Environment.SetEnvironmentVariable(DotnetEnvironment, Environments.Development);

        KhaosApplicationBuilder builder = _host.Create();

        await builder.Environment.EnvironmentName.Should().BeEqualTo(Environments.Development);
    }

    [Test]
    public async Task EnvironmentShouldPreferKhaosEnvironmentOverDotnetEnvironment()
    {
        Environment.SetEnvironmentVariable(DotnetEnvironment, Environments.Development);
        Environment.SetEnvironmentVariable(KhaosEnvironment, Environments.Staging);

        KhaosApplicationBuilder builder = _host.Create();

        await builder.Environment.EnvironmentName.Should().BeEqualTo(Environments.Staging);
    }

    [Test]
    public async Task EnvironmentShouldPreferTheCommandLineOverKhaosEnvironment()
    {
        Environment.SetEnvironmentVariable(KhaosEnvironment, Environments.Staging);

        KhaosApplicationBuilder builder = _host.Create("--environment", "QA");

        await builder.Environment.EnvironmentName.Should().BeEqualTo("QA");
    }

    [Test]
    public async Task EnvironmentShouldRefuseANameOfSpaces()
    {
        await Assert.That(() => _host.Create("--environment", "  "))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessage("The environment name is empty. Name one, such as --environment Staging, or leave it out for Production");
    }

    [Test]
    public async Task EnvironmentShouldRefuseAnEmptyName()
    {
        await Assert.That(() => _host.Create("--environment="))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessage("The environment name is empty. Name one, such as --environment Staging, or leave it out for Production");
    }

    [Test]
    public async Task EnvironmentShouldNameTheHostEnvironmentWhenItRefusesAName()
    {
        OptionsValidationException exception = Assert.ThrowsExactly<OptionsValidationException>(() => _host.Create("--environment="));

        await exception.OptionsType.Should().BeEqualTo(typeof(IHostEnvironment));
    }

    [Test]
    public async Task ServicesShouldHoldTheOptionsWithoutIOptions()
    {
        KhaosApplicationBuilder builder = _host.Create();

        await using ServiceProvider services = builder.Services.BuildServiceProvider();

        await services.GetRequiredService<GraphicsOptions>().Should().BeSameReferenceAs(services.GetRequiredService<IOptions<GraphicsOptions>>().Value);
    }

    [Test]
    public async Task ServicesShouldFollowTheConsoleSettings()
    {
        KhaosApplicationBuilder builder = _host.Create("--logging:console:timestampFormat=HH:mm");
        await using ServiceProvider services = builder.Services.BuildServiceProvider();

        ConsoleLogOptions console = services.GetRequiredService<IOptions<ConsoleLogOptions>>().Value;

        await console.TimestampFormat.Should().BeEqualTo("HH:mm");
    }

    [Test]
    public async Task ServicesShouldFollowTheEngineSettings()
    {
        KhaosApplicationBuilder builder = _host.Create("--engine:videoDriver=x11");
        await using ServiceProvider services = builder.Services.BuildServiceProvider();

        EngineOptions engine = services.GetRequiredService<IOptions<EngineOptions>>().Value;

        await engine.VideoDriver.Should().BeEqualTo(VideoDriver.X11);
    }

    [Test]
    public async Task ServicesShouldFollowTheLoopSettings()
    {
        KhaosApplicationBuilder builder = _host.Create("--loop:pauseWhenMinimized=false");
        await using ServiceProvider services = builder.Services.BuildServiceProvider();

        LoopOptions loop = services.GetRequiredService<IOptions<LoopOptions>>().Value;

        await loop.PauseWhenMinimized.Should().BeFalse();
    }

    private static void ForgetLives()
    {
        Environment.SetEnvironmentVariable(DotnetLives, null);
        Environment.SetEnvironmentVariable(KhaosLives, null);
    }

    private void WriteSettings(string name, int lives) => _host.Write(name, $$"""{ "game": { "lives": {{lives}} } }""");
}
