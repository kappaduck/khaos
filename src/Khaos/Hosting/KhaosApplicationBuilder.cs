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
/// Collects the services and the settings of a game, then builds the <see cref="KhaosApplication"/> that runs it.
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
    /// Gets the settings of the game, from the strongest to the weakest: the command line (the page address in the
    /// browser), the environment variables that start with <c>KHAOS_</c>, <c>appsettings.{environment}.json</c> and
    /// <c>appsettings.json</c>.
    /// </summary>
    public ConfigurationManager Configuration { get; }

    /// <summary>
    /// Gets the environment the game runs in, such as <c>Development</c> or <c>Production</c>.
    /// </summary>
    public IHostEnvironment Environment { get; }

    /// <summary>
    /// Gets the logging of the game: where messages go and which ones are kept. The <c>logging</c> section of the
    /// settings wins over what you set here.
    /// </summary>
    public ILoggingBuilder Logging { get; }

    /// <summary>
    /// Gets the services of the game. Register yours here, and the game's constructor can ask for them.
    /// </summary>
    public IServiceCollection Services => _services;

    /// <summary>
    /// Builds the application that runs <typeparamref name="TGame"/>. Khaos creates the game, so its constructor can
    /// ask for any registered service.
    /// </summary>
    /// <typeparam name="TGame">The game to run.</typeparam>
    /// <returns>The application, ready to run.</returns>
    /// <exception cref="InvalidOperationException"><see cref="Build{TGame}"/> was already called.</exception>
    /// <exception cref="AggregateException">
    /// A service cannot be created, because something it needs is not registered or the game reads the window options
    /// in its constructor.
    /// </exception>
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
