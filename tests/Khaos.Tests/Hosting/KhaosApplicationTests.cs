// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Hosting;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Hosting;

[NotInParallel(Sequential.Engine)]
internal sealed class KhaosApplicationTests : IDisposable
{
    private readonly TestHost _host = new();

    public KhaosApplicationTests()
    {
        TestHost.ForgetEnvironment();
    }

    public void Dispose() => _host.Delete();

    [Test]
    public async Task BuildShouldThrowWhenCalledTwice()
    {
        KhaosApplicationBuilder builder = _host.Create();
        _ = builder.Build<HostedGame>();

        await Assert.That(() => builder.Build<HostedGame>())
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("already built");
    }

    [Test]
    public async Task BuildShouldRefuseTheServicesAddedAfterIt()
    {
        KhaosApplicationBuilder builder = _host.Create();
        _ = builder.Build<HostedGame>();

        await Assert.That(() => builder.ConfigureWindow(static window => window.Title = "Too late"))
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task BuildShouldThrowWhenAServiceOfTheGameIsMissing()
    {
        KhaosApplicationBuilder builder = KhaosApplication.CreateBuilder();

        await Assert.That(() => builder.Build<HostedGame>())
                    .ThrowsExactly<AggregateException>();
    }

    [Test]
    public async Task RunShouldReturnZeroWhenTheGameExits()
    {
        KhaosApplication application = _host.Create().Build<HostedGame>();

        int exitCode = application.Run();

        await exitCode.Should().BeZero();
    }

    [Test]
    public async Task RunShouldThrowWhenCalledTwice()
    {
        KhaosApplication application = _host.Create().Build<HostedGame>();
        _ = application.Run();

        await Assert.That(application.Run)
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task RunShouldCreateTheGameWithItsServices()
    {
        KhaosApplication application = _host.Create().Build<HostedGame>();

        _ = application.Run();

        await _host.HasGame.Should().BeTrue();
    }

    [Test]
    public async Task RunShouldGiveTheGameTheWindowInjectedIntoItsServices()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<InjectedServices>();

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.Window.Should().BeSameReferenceAs(_host.Game.Injected?.Window);
    }

    [Test]
    public async Task RunShouldGiveTheGameTheAssetsInjectedIntoItsServices()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<InjectedServices>();

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.Assets.Should().BeSameReferenceAs(_host.Game.Injected?.Assets);
    }

    [Test]
    public async Task RunShouldGiveTheServicesTheConfigurationOfTheBuilder()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<InjectedServices>();

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.Injected!.Configuration.Should().BeSameReferenceAs(builder.Configuration);
    }

    [Test]
    public async Task RunShouldGiveTheGameTheKeyboardInjectedIntoItsServices()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<InjectedServices>();

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.Keyboard.Should().BeSameReferenceAs(_host.Game.Injected?.Keyboard);
    }

    [Test]
    public async Task RunShouldGiveTheGameTheMouseInjectedIntoItsServices()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<InjectedServices>();

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.Mouse.Should().BeSameReferenceAs(_host.Game.Injected?.Mouse);
    }

    [Test]
    public async Task RunShouldGiveTheGameTheGamepadsInjectedIntoItsServices()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<InjectedServices>();

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.Gamepads.Should().BeSameReferenceAs(_host.Game.Injected?.Gamepads);
    }

    [Test]
    public async Task RunShouldGiveTheGameTheActionsInjectedIntoItsServices()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<InjectedServices>();

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.Actions.Should().BeSameReferenceAs(_host.Game.Injected?.Actions);
    }

    [Test]
    public async Task RunShouldGiveTheGameThePlayersInjectedIntoItsServices()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<InjectedServices>();

        _ = builder.Build<HostedGame>().Run();

        PlayerInput player = _host.Game.Players[1];

        await player.Should().BeSameReferenceAs(_host.Game.Injected?.Players[1]);
    }

    [Test]
    public async Task RunShouldGiveTheActionsDeclaredOnTheAssemblyOfTheGame()
    {
        _ = _host.Create().Build<HostedGame>().Run();

        string bindings = string.Join(' ', _host.Game.Actions.Button(0).Bindings.ToArray());

        await bindings.Should().BeEqualTo("Key.Space Gamepad.South");
    }

    [Test]
    public async Task RunShouldLetTheSettingsReplaceTheBindingsOfAnAction()
    {
        _host.Write("appsettings.json", """{ "input": { "actions": { "Jump": [ "Key.Up" ] } } }""");

        _ = _host.Create().Build<HostedGame>().Run();

        string bindings = string.Join(' ', _host.Game.Actions.Button(0).Bindings.ToArray());

        await bindings.Should().BeEqualTo("Key.Up");
    }

    [Test]
    public async Task RunShouldLetTheCommandLineWinOverTheSettingsForABinding()
    {
        _host.Write("appsettings.json", """{ "input": { "actions": { "Jump": [ "Key.Up" ] } } }""");

        _ = _host.Create("--input:actions:Jump:0", "Key.Enter").Build<HostedGame>().Run();

        string bindings = string.Join(' ', _host.Game.Actions.Button(0).Bindings.ToArray());

        await bindings.Should().BeEqualTo("Key.Enter");
    }

    [Test]
    public async Task RunShouldOpenTheWindowWithTheTitleOfTheGame()
    {
        KhaosApplication application = _host.Create().Build<HostedGame>();

        _ = application.Run();

        await _host.Game.TitleAtStart.Should().BeEqualTo("Hosted");
    }

    [Test]
    public async Task RunShouldPreferTheOptionsOfProgramOverTheGame()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.Configure<WindowOptions>(static options => options.Title = "From Program");

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.TitleAtStart.Should().BeEqualTo("From Program");
    }

    [Test]
    public async Task BuildShouldThrowWhenTheGameReadsTheWindowOptionsInItsConstructor()
    {
        KhaosApplicationBuilder builder = _host.Create();

        await Assert.That(builder.Build<OptionsReadingGame>)
                    .ThrowsExactly<AggregateException>()
                    .WithMessageContaining("circular dependency");
    }

    [Test]
    public async Task RunShouldThrowAnInvalidOptionBeforeTheGameStarts()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.Configure<WindowOptions>(static options => options.Width = 0);
        KhaosApplication application = builder.Build<HostedGame>();

        await Assert.That(application.Run)
                    .ThrowsExactly<OptionsValidationException>();
    }

    [Test]
    public async Task RunShouldReportEveryInvalidSectionAtOnce()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.Configure<WindowOptions>(static options => options.Width = 0);
        builder.Services.Configure<GraphicsOptions>(static options => options.MaxFrameRate = -1);

        AggregateException exception = Assert.ThrowsExactly<AggregateException>(() => builder.Build<HostedGame>().Run());

        Type[] sections = [.. exception.InnerExceptions.Cast<OptionsValidationException>().Select(static inner => inner.OptionsType)];
        await sections.Should().BeEquivalentTo([typeof(WindowOptions), typeof(GraphicsOptions)], EqualityComparer<Type>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task RunShouldValidateTheOptionsOfTheGame()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddOptions<DuckOptions>()
                        .Validate(static options => options.Lives > 0, "A duck needs a life")
                        .ValidateOnStart();

        await Assert.That(() => builder.Build<HostedGame>().Run())
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessage("A duck needs a life");
    }

    [Test]
    public async Task RunShouldNotOpenTheWindowWhenAnOptionIsInvalid()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.Configure<WindowOptions>(static options => options.Width = 0);

        _ = Assert.ThrowsExactly<OptionsValidationException>(() => builder.Build<HostedGame>().Run());

        await _host.Game.TitleAtStart.Should().BeNull();
    }

    [Test]
    public async Task RunShouldDisposeTheGameWhenAnOptionIsInvalid()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.Configure<WindowOptions>(static options => options.Width = 0);

        _ = Assert.ThrowsExactly<OptionsValidationException>(() => builder.Build<HostedGame>().Run());

        await _host.Game.Disposed.Should().BeTrue();
    }

    [Test]
    public async Task RunShouldNotCallShutdownWhenAnOptionIsInvalid()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.Configure<WindowOptions>(static options => options.Width = 0);

        _ = Assert.ThrowsExactly<OptionsValidationException>(() => builder.Build<HostedGame>().Run());

        await _host.Game.TitleAtShutdown.Should().BeNull();
    }

    [Test]
    public async Task RunShouldCallShutdownWhileTheWindowIsOpen()
    {
        KhaosApplication application = _host.Create().Build<HostedGame>();

        _ = application.Run();

        await _host.Game.TitleAtShutdown.Should().BeEqualTo("Hosted");
    }

    [Test]
    public async Task RunShouldDisposeTheGameOnceItExits()
    {
        KhaosApplication application = _host.Create().Build<HostedGame>();

        _ = application.Run();

        await _host.Game.Disposed.Should().BeTrue();
    }

    [Test]
    public async Task RunShouldDisposeTheServicesWhileTheWindowIsOpen()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<WindowReader>();

        _ = builder.Build<HostedGame>().Run();

        await (_host.Game.Reader?.TitleAtDispose).Should().BeEqualTo("Hosted");
    }

    [Test]
    public async Task RunShouldDisposeAGameThatIsOnlyAsyncDisposable()
    {
        AsyncDisposableGame? game = null;
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<Action<AsyncDisposableGame>>(created => game = created);

        _ = builder.Build<AsyncDisposableGame>().Run();

        await (game?.Disposed).Should().BeEqualTo(true);
    }

    [Test]
    public async Task RunShouldReturnZeroWhenAServiceIsOnlyAsyncDisposable()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<SaveFile>();

        int exitCode = builder.Build<HostedGame>().Run();

        await exitCode.Should().BeZero();
    }

    [Test]
    public async Task RunShouldDisposeAServiceThatIsOnlyAsyncDisposable()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<SaveFile>();

        _ = builder.Build<HostedGame>().Run();

        await (_host.Game.Save?.Flushed).Should().BeEqualTo(true);
    }

    [Test]
    public async Task RunShouldDisposeAServiceThatIsOnlyAsyncDisposableWhenAnOptionIsInvalid()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<SaveFile>();
        builder.Services.Configure<WindowOptions>(static options => options.Width = 0);

        _ = Assert.ThrowsExactly<OptionsValidationException>(() => builder.Build<HostedGame>().Run());

        await (_host.Game.Save?.Flushed).Should().BeEqualTo(true);
    }

    [Test]
    public async Task RunShouldNotCreateTheGameWhenAnotherGameIsRunning()
    {
        KhaosApplication application = _host.Create().Build<HostedGame>();
        using RunningLoop loop = TestEngine.Start(Game2D.Mock(30, 30));

        _ = Assert.ThrowsExactly<InvalidOperationException>(() => application.Run());

        await _host.HasGame.Should().BeFalse();
    }

    [Test]
    public async Task ConfigureWindowShouldChangeTheWindow()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.ConfigureWindow(static window => window.Title = "From ConfigureWindow");

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.TitleAtStart.Should().BeEqualTo("From ConfigureWindow");
    }

    [Test]
    public async Task ConfigureWindowShouldReturnTheBuilder()
    {
        KhaosApplicationBuilder builder = _host.Create();

        KhaosApplicationBuilder returned = builder.ConfigureWindow(static _ => { });

        await returned.Should().BeSameReferenceAs(builder);
    }

    [Test]
    public async Task ConfigureWindowShouldYieldToTheSettings()
    {
        KhaosApplicationBuilder builder = _host.Create("--window:title", "From the settings");
        builder.ConfigureWindow(static window => window.Title = "From ConfigureWindow");

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.TitleAtStart.Should().BeEqualTo("From the settings");
    }

    [Test]
    public async Task ConfigureGraphicsShouldChangeTheGraphics()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.ConfigureGraphics(static graphics => graphics.VSync = VSync.Disabled);

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.VSync.Should().BeEqualTo(0);
    }

    [Test]
    public async Task ConfigureGraphicsShouldReturnTheBuilder()
    {
        KhaosApplicationBuilder builder = _host.Create();

        KhaosApplicationBuilder returned = builder.ConfigureGraphics(static _ => { });

        await returned.Should().BeSameReferenceAs(builder);
    }

    [Test]
    public async Task ConfigureLoopShouldChangeTheLoop()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<TimeProvider>(new SteppedClock { TicksPerRead = SteppedClock.TicksPerStepAt60Hz });
        builder.ConfigureLoop(static loop => loop.FixedRate = 120);

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.FixedSteps.Should().BeEqualTo(2);
    }

    [Test]
    public async Task ConfigureLoopShouldReturnTheBuilder()
    {
        KhaosApplicationBuilder builder = _host.Create();

        KhaosApplicationBuilder returned = builder.ConfigureLoop(static _ => { });

        await returned.Should().BeSameReferenceAs(builder);
    }

    [Test]
    public async Task ConfigureInputShouldChangeTheInput()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.ConfigureInput(static input => input.Gamepads.DeadZone = 0.3f);

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.Gamepads[0].DeadZone.Should().BeEqualTo(0.3f);
    }

    [Test]
    public async Task ConfigureInputShouldReturnTheBuilder()
    {
        KhaosApplicationBuilder builder = _host.Create();

        KhaosApplicationBuilder returned = builder.ConfigureInput(static _ => { });

        await returned.Should().BeSameReferenceAs(builder);
    }

    [Test]
    public async Task RunShouldTimeTheLoopWithTheClockOfTheServices()
    {
        KhaosApplicationBuilder builder = _host.Create();
        builder.Services.AddSingleton<TimeProvider>(new SteppedClock { TicksPerRead = SteppedClock.TicksPerStepAt60Hz });

        _ = builder.Build<HostedGame>().Run();

        await _host.Game.FixedSteps.Should().BeEqualTo(1);
    }

    [Test]
    public async Task RunShouldGiveTheRendererTheVSyncOfTheSettings()
    {
        KhaosApplication application = _host.Create("--graphics:vsync", "false").Build<HostedGame>();

        _ = application.Run();

        await _host.Game.VSync.Should().BeEqualTo(0);
    }

    private sealed class DuckOptions
    {
        public int Lives { get; set; }
    }
}
