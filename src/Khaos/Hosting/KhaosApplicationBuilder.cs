// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Hosting.Logging;
using KappaDuck.Khaos.Hosting.Logging.Console;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Input.Actions;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KappaDuck.Khaos.Hosting;

/// <summary>
/// Sets up a game before it starts, with its settings, its logs and its services.
/// </summary>
public sealed class KhaosApplicationBuilder
{
    private readonly ServiceCollection _services = [];

    private bool _built;

    internal KhaosApplicationBuilder(string[] args, string contentRoot)
    {
        GameEnvironment environment = GameEnvironment.Resolve(args, contentRoot);
        Environment = environment;

        Configuration = new ConfigurationManager();
        Configuration.Sources.Add(new SettingsFile(Path.Combine(contentRoot, "appsettings.json")));
        Configuration.Sources.Add(new SettingsFile(Path.Combine(contentRoot, $"appsettings.{environment.EnvironmentName}.json")));
        _ = Configuration.AddEnvironmentVariables(GameEnvironment.KhaosPrefix);
        _ = Configuration.AddCommandLine(args);

        _ = _services.AddSingleton<IHostEnvironment>(environment);
        _ = _services.AddSingleton(TimeProvider.System);

        WindowSettings.Register(_services, Configuration);
        GraphicsSettings.Register(_services, Configuration);
        LoopSettings.Register(_services, Configuration);
        InputSettings.Register(_services, Configuration);
        EngineSettings.Register(_services, Configuration);
        ConsoleLogSettings.Register(_services, Configuration);

        _ = _services.AddLogging();
        _ = _services.AddSingleton<ILoggerProvider>(KhaosConsoleLoggerProvider.Create);

        Logging = new LoggingBuilder(_services);
        _ = Logging.SetMinimumLevel(environment.IsDevelopment() ? LogLevel.Debug : LogLevel.Information);
        _ = Logging.AddFilter(NativeLog.Category, LogLevel.Warning);
    }

    /// <summary>
    /// The settings of the game, from its files, the environment variables and the command line.
    /// </summary>
    /// <remarks>
    /// The command line wins over the environment variables that start with <c>KHAOS_</c>, then come
    /// <c>appsettings.{environment}.json</c> and <c>appsettings.json</c>. In the browser, the address of the page takes
    /// the place of the command line.
    /// </remarks>
    public ConfigurationManager Configuration { get; }

    /// <summary>
    /// Where the game runs, such as <c>Development</c> while you work on it, and <c>Production</c> once you publish it.
    /// </summary>
    public IHostEnvironment Environment { get; }

    /// <summary>
    /// The logs of the game, to choose which ones to keep and where they go.
    /// </summary>
    /// <remarks>
    /// The <c>logging</c> section of the settings wins over what you set here.
    /// </remarks>
    public ILoggingBuilder Logging { get; }

    /// <summary>
    /// The services of the game. The constructor of your game can ask for what you add here.
    /// </summary>
    /// <remarks>
    /// This is the <see href="https://learn.microsoft.com/dotnet/core/extensions/dependency-injection">dependency injection</see> of .NET.
    /// </remarks>
    public IServiceCollection Services => _services;

    /// <summary>
    /// Builds the application that runs your game. Khaos creates the game, with the services that its constructor asks
    /// for.
    /// </summary>
    /// <typeparam name="TGame">Your game.</typeparam>
    /// <returns>The application, ready to run.</returns>
    /// <exception cref="InvalidOperationException">The application is already built.</exception>
    /// <exception cref="AggregateException">A service cannot be created, because something it needs was not added, or because the game asks for the window options in its constructor.</exception>
    public KhaosApplication Build<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TGame>() where TGame : Game2D
    {
        if (_built)
            throw new InvalidOperationException("The application is already built. Call Build once, then Run on what it returns.");

        _built = true;

        Keyboard keyboard = new();
        Mouse mouse = new();
        GamepadSeats gamepads = new();
        InputActionTable actions = new(InputActionSetAttribute.Find(typeof(TGame).Assembly), keyboard, mouse, gamepads);

        _ = Logging.AddConfiguration(Configuration.GetSection("logging"));

        _ = Services.AddSingleton<IConfiguration>(Configuration);
        _ = Services.AddSingleton<TGame>();

        _ = Services.AddSingleton<KhaosEngine>();
        _ = Services.AddSingleton(new AssetLibrary());
        _ = Services.AddSingleton(new Window());

        _ = Services.AddSingleton<InputDevices>();
        _ = Services.AddSingleton(keyboard);
        _ = Services.AddSingleton(mouse);
        _ = Services.AddSingleton(gamepads);
        _ = Services.AddSingleton(actions);
        _ = Services.AddSingleton(actions.Everyone);
        _ = Services.AddSingleton(actions.PlayerList);

        Services.Insert(0, ServiceDescriptor.Singleton<IConfigureOptions<WindowOptions>, WindowConfigureOptions<TGame>>());

        ServiceProvider provider = Services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });

        _services.MakeReadOnly();

        return new KhaosApplication(provider, static services => services.GetRequiredService<TGame>());
    }

    private sealed class LoggingBuilder(IServiceCollection services) : ILoggingBuilder
    {
        public IServiceCollection Services { get; } = services;
    }
}
