// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Hosting.Engine;

internal sealed partial class GameLoop
{
    private readonly AssetLibrary _assets;
    private readonly Canvas _canvas;
    private readonly TimeProvider _clock;
    private readonly Game2D _game;
    private readonly InputDevices _input;
    private readonly ILogger _logger;
    private readonly LoopClock _loop;
    private readonly FramePacing _pacing;
    private readonly NativeEventReader _reader;
    private readonly Renderer _renderer;
    private readonly Window _window;

    internal GameLoop(Game2D game, GameContext context, LoopClock loop, FramePacing pacing, Renderer renderer, TimeProvider clock, ILogger logger)
    {
        _assets = context.Assets;
        _canvas = new Canvas(renderer);
        _clock = clock;
        _game = game;
        _input = context.Input;
        _logger = logger;
        _loop = loop;
        _pacing = pacing;
        _reader = new NativeEventReader(context.Window, renderer, context.Input.Gamepads);
        _renderer = renderer;
        _window = context.Window;
    }

    internal void Dispatch(in Event e)
    {
        if (_input.Ignores(in e))
            return;

        if (e is WindowFocusLost)
            ReleaseMouseButtons();

        _input.Apply(in e);
        _game.OnEvent(e);

        if (e is QuitRequested)
            _game.OnQuitRequested();

        UpdatePause(in e);
    }

    internal void End() => _game.Shutdown();

    internal SDL_AppResult Iterate()
    {
        if (_game.ExitRequested)
            return SDL_AppResult.Success;

        if (_pacing.Paused)
            return SDL_AppResult.Continue;

        bool stopped = _loop.Clock.Speed == 0f;
        _assets.Refresh();

        int steps = _loop.Advance(_clock.GetTimestamp());
        GameTime time = _loop.Frame;

        _input.AdvanceRumble(time.Real.Delta);
        _input.BeginFrame(time.Delta);

        RunFixedSteps(steps);
        _game.Update(time);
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
        CleanUpAfter(in e);
    }

    internal void Start()
    {
        _game.Reset();
        _game.Initialize();

        _pacing.Limit();
        _loop.Start(_clock.GetTimestamp());
    }

    private void ReleaseMouseButtons()
    {
        while (_input.TryReleaseMouseButton(out Event released))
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

            default:
                break;
        }
    }

    private void RunFixedSteps(int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameTime step = _loop.NextStep();

            _input.BeginStep(step.Delta);
            _game.FixedUpdate(step);
            _input.EndStep();
        }
    }

    private void DrawFrame(in GameTime time)
    {
        Frame frame = new(_loop.Alpha, in time);

        _canvas.Clear(_game.Background);
        _game.Draw(_canvas, frame);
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

    private void CleanUpAfter(in Event e)
    {
        switch (e)
        {
            case CustomEvent custom:
                custom.Release();
                break;

            case DisplayRemoved removed:
                _ = Display.Forget(removed.Display);
                break;

            case GamepadDisconnected disconnected:
                _input.Release(disconnected.Seat);
                break;
        }
    }

    private void Pause(PauseCause cause)
    {
        if (_pacing.Pause(cause))
            _input.PauseRumble();
    }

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
