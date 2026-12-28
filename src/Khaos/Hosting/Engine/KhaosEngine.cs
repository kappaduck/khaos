// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Logging;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Hosting.Engine;

internal sealed partial class KhaosEngine : IDisposable
{
    private const string Category = "KappaDuck.Khaos.Hosting";

    private readonly AssetLibrary _assets;
    private readonly GameContext _context;
    private readonly Game2D _game;
    private readonly InputDevices _input;
    private readonly ILogger _logger;
    private readonly GameLoop _loop;
    private readonly Renderer _renderer;
    private readonly NativeSession _session;
    private readonly Window _window;

    private bool _disposed;
    private IDisposable? _services;
    private bool _started;

    private KhaosEngine(EngineArguments arguments, NativeSession session, Renderer renderer, ILogger logger)
    {
        _assets = arguments.Assets;
        _game = arguments.Game;
        _input = arguments.Input;
        _logger = logger;
        _renderer = renderer;
        _session = session;
        _window = arguments.Window;

        LoopClock clock = new(arguments.Loop, arguments.Clock.TimestampFrequency);
        FramePacing pacing = new(arguments.Graphics, arguments.Loop, logger);

        _context = new GameContext(_assets, clock.Clock, _input, _window);
        _loop = new GameLoop(_game, _context, clock, pacing, renderer, arguments.Clock, logger);
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        try
        {
            if (_started)
                _loop.End();
        }
        finally
        {
            NativeLog.Detach();

            try
            {
                ServiceDisposal.Dispose(_services);
            }
            finally
            {
                ReleaseNative();
            }
        }
    }

    internal static KhaosEngine Start(EngineArguments arguments)
    {
        KhaosEngine engine = Open(arguments);

        try
        {
            engine.Initialize(arguments.Services);
            return engine;
        }
        catch
        {
            engine.Dispose();
            throw;
        }
    }

    internal void Dispatch(in Event e) => _loop.Dispatch(in e);

    internal SDL_AppResult Iterate() => _loop.Iterate();

    internal void Receive(in SDL_Event native) => _loop.Receive(in native);

    private void ReleaseNative()
    {
        try
        {
            _assets.Unload();
        }
        finally
        {
            _renderer.Dispose();
            _window.Close();

            _session.Dispose();
        }
    }

    private static KhaosEngine Open(EngineArguments arguments)
    {
        GraphicsOptions graphics = arguments.Graphics;
        ILoggerFactory loggers = arguments.Loggers;
        ILogger logger = loggers.CreateLogger(Category);
        AppMetadata metadata = AppMetadata.FromAppContext();
        Window window = arguments.Window;

        NativeSession? session = null;
        Renderer? renderer = null;

        NativeLog.Attach(loggers);

        try
        {
            session = NativeSession.Start(metadata, arguments.Engine, logger);

            window.Open(metadata.Name, arguments.WindowOptions);

            renderer = Renderer.Create(window, graphics.VSync, graphics.RenderDriver, loggers.CreateLogger<Renderer>(), logger);
            renderer.UsePixelArt(graphics.PixelArt);
            renderer.UseGameSize(arguments.Game.Size, graphics.Scaling, graphics.LetterboxColor);

            KhaosEngine engine = new(arguments, session, renderer, logger);
            engine.PrepareGame(arguments);

            StartupLog.Write(logger, SDL3.GetCurrentVideoDriver(), renderer.Name);

            return engine;
        }
        catch
        {
            NativeLog.Detach();

            renderer?.Dispose();
            window.Close();
            session?.Dispose();

            throw;
        }
    }

    private void PrepareGame(EngineArguments arguments)
    {
        _assets.Ready(_renderer, AppContext.BaseDirectory, arguments.Loggers.CreateLogger<AssetLibrary>());

        _input.Attach(_window);
        _game.Attach(_context);
    }

    private void Initialize(IDisposable? services)
    {
        _loop.Start();

        _services = services;
        _started = true;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The assets are not followed, so a change needs a new start of the game. {Reason}")]
    private static partial void AssetsNotFollowed(ILogger logger, string reason);
}
