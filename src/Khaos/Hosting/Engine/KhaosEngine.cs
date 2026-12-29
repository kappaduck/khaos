// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Logging;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Reflection;

namespace KappaDuck.Khaos.Hosting.Engine;

internal sealed partial class KhaosEngine(
    AssetLibrary assets,
    InputDevices input,
    Window window,
    EngineOptions options,
    GraphicsOptions graphics,
    InputOptions inputOptions,
    LoopOptions loopOptions,
    IOptions<WindowOptions> windowOptions,
    ILoggerFactory loggers,
    TimeProvider clock)
{
    private const string Category = "KappaDuck.Khaos.Hosting";

    private readonly ILogger _logger = loggers.CreateLogger(Category);

    private AssetWatcher? _assetWatcher;
    private Renderer? _renderer;
    private NativeSession? _session;

    internal GameLoop Start(Game2D game)
    {
        NativeLog.Attach(loggers);

        try
        {
            AppMetadata metadata = AppMetadata.FromAppContext();

            _session = NativeSession.Start(metadata, options, _logger);
            bool gamepadsStarted = inputOptions.Gamepads.Enabled && NativeSession.StartGamepads(inputOptions.Gamepads, _logger);

            window.Open(metadata.Name, windowOptions.Value);

            Renderer renderer = CreateRenderer(game.Size);
            _renderer = renderer;

            GameLoop loop = Prepare(game, renderer);

            StartupLog.Write(_logger, SDL3.GetCurrentVideoDriver(), renderer.Name);

            if (gamepadsStarted)
                input.Gamepads.SeatPluggedGamepads();

            loop.Start();
            return loop;
        }
        catch
        {
            NativeLog.Detach();
            Stop();

            throw;
        }
    }

    internal void Stop()
    {
        if (_session is null)
            return;

        _assetWatcher?.Dispose();

        try
        {
            assets.Unload();
        }
        finally
        {
            _renderer?.Dispose();
            window.Close();

            input.Detach();
            _session.Dispose();

            _assetWatcher = null;
            _renderer = null;
            _session = null;
        }
    }

    private Renderer CreateRenderer(SizeI gameSize)
    {
        Renderer renderer = Renderer.Create(window, graphics.VSync, graphics.RenderDriver, loggers.CreateLogger<Renderer>(), _logger);

        try
        {
            renderer.UsePixelArt(graphics.PixelArt);
            renderer.UseGameSize(gameSize, graphics.Scaling, graphics.LetterboxColor);

            return renderer;
        }
        catch
        {
            renderer.Dispose();
            throw;
        }
    }

    private GameLoop Prepare(Game2D game, Renderer renderer)
    {
        LoopClock loopClock = new(loopOptions, clock.TimestampFrequency);
        GameContext context = new(assets, loopClock.Clock, input, window);
        GameLoop loop = new(game, context, loopClock, new FramePacing(graphics, loopOptions, _logger), renderer, clock, _logger);

        assets.Ready(renderer, AppContext.BaseDirectory, loggers.CreateLogger<AssetLibrary>());
        FollowAssets(game);

        input.Attach(window, inputOptions, loggers);
        game.Attach(context);

        return loop;
    }

    private void FollowAssets(Game2D game)
    {
        if (!DiagnosticsFeature.IsSupported || OperatingSystem.IsBrowser())
            return;

        IReadOnlyList<string> sources = AssetWatcher.SourcesOf(game.GetType().Assembly, Assembly.GetEntryAssembly());

        if (sources.Count == 0)
            return;

        ChangedAssetQueue queue = new(TimeProvider.System);

        try
        {
            _assetWatcher = AssetWatcher.Start(sources, queue);
            assets.Follow(queue);
        }
        catch (IOException ex)
        {
            AssetsNotFollowed(_logger, ex.Message);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The assets are not followed, so a change needs a new start of the game. {Reason}")]
    private static partial void AssetsNotFollowed(ILogger logger, string reason);
}
