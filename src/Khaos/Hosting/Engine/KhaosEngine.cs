// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Events.Internals;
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
    private readonly Canvas _canvas;
    private readonly TimeProvider _clock;
    private readonly Game2D _game;
    private readonly InputDevices _input;
    private readonly LoopClock _loop;
    private readonly FramePacing _pacing;
    private readonly NativeEventReader _reader;
    private readonly Renderer _renderer;
    private readonly NativeSession _session;
    private readonly ILogger _logger;
    private readonly Window _window;

    private bool _disposed;
    private IDisposable? _services;
    private bool _started;

    private KhaosEngine(EngineArguments args, NativeSession session, Renderer renderer, ILogger logger)
    {
        _assets = args.Assets;
        _canvas = new Canvas(renderer);
        _clock = args.Clock;
        _game = args.Game;
        _input = new InputDevices(args.Keyboard, args.Mouse);
        _loop = new LoopClock(args.Loop, args.Clock.TimestampFrequency);
        _pacing = new FramePacing(args.Graphics, args.Loop, logger);
        _reader = new NativeEventReader(args.Window, renderer);
        _renderer = renderer;
        _session = session;
        _logger = logger;

        _window = args.Window;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        try
        {
            if (_started)
                _game.Shutdown();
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

    internal static KhaosEngine Start(EngineArguments args)
    {
        KhaosEngine engine = Open(args);

        try
        {
            engine.Initialize(args.Services);
            return engine;
        }
        catch
        {
            engine.Dispose();
            throw;
        }
    }

    internal void Dispatch(in Event e)
    {
        if (_input.Ignores(in e))
            return;

        if (e is WindowFocusLost)
            ReleaseMouseButtons();

        _input.Apply(in e);
        _game.OnEvent(in e);

        if (e is QuitRequested)
            _game.OnQuitRequested();

        UpdatePause(in e);
    }

    internal SDL_AppResult Iterate()
    {
        if (_game.ExitRequested)
            return SDL_AppResult.Success;

        if (_pacing.Paused)
            return SDL_AppResult.Continue;

        bool stopped = _loop.Clock.Speed == 0f;

        int steps = _loop.Advance(_clock.GetTimestamp());
        GameTime time = _loop.Frame;

        RunFixedSteps(steps);

        _game.Update(in time);
        DrawFrame(in time);

        _input.EndFrame();

        if (stopped)
            _input.ForgetPresses();

        return SDL_AppResult.Continue;
    }

    internal void Receive(in SDL_Event native)
    {
        HandleNativeEvent(native.Type);

        if (!_reader.TryRead(in native, out Event e))
            return;

        Dispatch(in e);
        CleanupAfter(in e);
    }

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

    private static KhaosEngine Open(EngineArguments args)
    {
        GraphicsOptions graphics = args.Graphics;
        ILoggerFactory loggers = args.Loggers;
        ILogger logger = loggers.CreateLogger(Category);
        AppMetadata metadata = AppMetadata.FromAppContext();
        Window window = args.Window;

        NativeSession? session = null;
        Renderer? renderer = null;

        NativeLog.Attach(loggers);

        try
        {
            session = NativeSession.Start(metadata, args.Engine, logger);

            window.Open(metadata.Name, args.WindowOptions);

            renderer = Renderer.Create(window, graphics.VSync, graphics.RenderDriver, loggers.CreateLogger<Renderer>(), logger);
            renderer.UsePixelArt(graphics.PixelArt);
            renderer.UseGameSize(args.Game.Size, graphics.Scaling, graphics.LetterboxColor);

            KhaosEngine engine = new(args, session, renderer, logger);
            engine.PrepareGame(args);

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

    private void PrepareGame(EngineArguments args)
    {
        _assets.Ready(_renderer, AppContext.BaseDirectory, args.Loggers.CreateLogger<AssetLibrary>());

        _input.Attach(_window);
        _input.GiveTo(_game);

        _game.Assets = _assets;
        _game.Clock = _loop.Clock;
        _game.Window = _window;
    }

    private void Initialize(IDisposable? services)
    {
        _game.Reset();
        _game.Initialize();

        _pacing.Limit();
        _loop.Start(_clock.GetTimestamp());

        _services = services;
        _started = true;
    }

    private void ReleaseMouseButtons()
    {
        while (_input.TryReleaseAMouseButton(out Event released))
            Dispatch(in released);
    }

    private void UpdatePause(in Event e)
    {
        switch (e)
        {
            case WindowMinimized:
                Pause(PauseCause.Minimized);
                break;

            case WindowRestored:
                Resume(PauseCause.Minimized);
                break;

            case WindowHidden when !_window.HiddenByGame:
                Pause(PauseCause.Hidden);
                break;

            case WindowShown:
                Resume(PauseCause.Hidden);
                break;
        }
    }

    private void RunFixedSteps(int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameTime step = _loop.NextStep();

            _input.BeginStep();
            _game.FixedUpdate(in step);
            _input.EndStep();
        }
    }

    private void DrawFrame(in GameTime time)
    {
        Frame frame = new(_loop.Alpha, in time);

        _canvas.Clear(_game.Background);
        _game.Draw(_canvas, in frame);

        _renderer.Present();
        _canvas.EndFrame();
    }

    private void HandleNativeEvent(SDL_EventType type)
    {
        switch (type)
        {
            case SDL_EventType.RenderDeviceLost:
                throw new PlatformException("The graphics card stopped and could not start again, so the game cannot draw anymore.");

            case SDL_EventType.RenderDeviceReset:
                _assets.Reload();
                GraphicsCardReset(_logger);
                break;

            case SDL_EventType.WindowDisplayScaleChanged:
                _window.ReapplyLimits();
                break;

            case SDL_EventType.WindowOccluded:
                Pause(PauseCause.Occluded);
                break;

            case SDL_EventType.WindowExposed:
                Resume(PauseCause.Occluded);
                break;
        }
    }

    private static void CleanupAfter(in Event e)
    {
        switch (e)
        {
            case CustomEvent custom:
                custom.Release();
                break;

            case DisplayRemoved removed:
                _ = Display.Forget(removed.Display);
                break;
        }
    }

    private void Pause(PauseCause cause) => _ = _pacing.Pause(cause);

    private void Resume(PauseCause cause)
    {
        if (!_pacing.Resume(cause))
            return;

        _input.ForgetPresses();
        _loop.Start(_clock.GetTimestamp());
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The graphics card was reset, so Khaos loaded the images of the game again.")]
    private static partial void GraphicsCardReset(ILogger logger);
}
