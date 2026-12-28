// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KappaDuck.Khaos.Hosting;

/// <summary>
/// A game with its services and settings, ready to run.
/// </summary>
public sealed class KhaosApplication
{
    private readonly ServiceProvider _provider;
    private readonly Func<IServiceProvider, Game2D> _resolveGame;

    private bool _ran;

    internal KhaosApplication(ServiceProvider provider, Func<IServiceProvider, Game2D> resolveGame)
    {
        _provider = provider;
        _resolveGame = resolveGame;
    }

    /// <summary>
    /// Starts building the application of a game.
    /// </summary>
    /// <param name="args">The command line of the game.</param>
    /// <returns>The builder, to add services and settings to.</returns>
    /// <exception cref="OptionsValidationException">The name of the environment is empty.</exception>
    public static KhaosApplicationBuilder CreateBuilder(string[]? args = null) => new(args ?? [], AppContext.BaseDirectory);

    /// <summary>
    /// Creates the game, opens its window and runs it until it exits.
    /// </summary>
    /// <remarks>
    /// In the browser, it returns as soon as the first frame is scheduled, and the game keeps running.
    /// </remarks>
    /// <returns>The exit code of the game: 0 when it exits normally.</returns>
    /// <exception cref="InvalidOperationException">The application has already run, or another game is running.</exception>
    /// <exception cref="OptionsValidationException">A section of the settings has values that are not valid.</exception>
    /// <exception cref="AggregateException">Several sections of the settings have values that are not valid.</exception>
    public int Run()
    {
        if (_ran)
            throw new InvalidOperationException("The application has already run. An application runs its game once.");

        _ran = true;

        GameRunner runner;

        try
        {
            GameRunner.ThrowIfRunning();
            ValidateOptions();

            KhaosEngine engine = _provider.GetRequiredService<KhaosEngine>();
            Game2D game = _resolveGame(_provider);

            runner = new GameRunner(engine, game, _provider);
        }
        catch
        {
            ServiceDisposal.Dispose(_provider);
            throw;
        }

        return runner.Run();
    }

    [SuppressMessage("Usage", "VSTHRD002:Avoid problematic synchronous waits", Justification = "No loop runs yet, and only a game can add a validation that is not done at once.")]
    private void ValidateOptions()
    {
        IAsyncStartupValidator validator = _provider.GetRequiredService<IAsyncStartupValidator>();
        validator.ValidateAsync().GetAwaiter().GetResult();
    }
}
