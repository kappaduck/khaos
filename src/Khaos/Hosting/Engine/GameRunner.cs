// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Logging;
using KappaDuck.Khaos.Interop.Web;
using System.Runtime.ExceptionServices;

namespace KappaDuck.Khaos.Hosting.Engine;

internal sealed class GameRunner(KhaosEngine engine, Game2D game, IDisposable? services)
{
    private static GameRunner? _current;

    private bool _started;
    private bool _ended;
    private ExceptionDispatchInfo? _failure;

    internal static void ThrowIfRunning()
    {
        if (NativeSession.Started)
            throw new InvalidOperationException("A game is already running. Only one game runs at a time.");
    }

    internal void End(GameLoop? loop)
    {
        if (_ended)
            return;

        _ended = true;

        try
        {
            loop?.End();
        }
        finally
        {
            NativeLog.Detach();

            try
            {
                ServiceDisposal.Dispose(services);
            }
            finally
            {
                engine.Stop();
            }
        }
    }

    internal int Run()
    {
        if (NativeSession.Started)
        {
            ServiceDisposal.Dispose(services);
            ThrowIfRunning();
        }

        _current = this;

        try
        {
            int exitCode = EnterLoop();

            _failure?.Throw();
            return exitCode;
        }
        finally
        {
            GameThread.Leave();

            if (!_started)
            {
                _current = null;
                End(null);
            }
        }
    }

    internal GameLoop Start()
    {
        GameLoop loop = engine.Start(game);
        _started = true;

        return loop;
    }

    private static int EnterLoop()
    {
        if (OperatingSystem.IsBrowser())
            return EnterCallbacks();

        using ShutdownSignals signals = new();
        return EnterCallbacks();
    }

    private static int EnterCallbacks()
    {
        unsafe
        {
            return SDL3.EnterAppMainCallbacks(0, null, &OnInit, &OnIterate, &OnEvent, &OnQuit);
        }
    }

    [UnmanagedCallersOnly]
    private static SDL_AppResult OnEvent(GCHandle<GameLoop> state, SDL_Event* e)
    {
        try
        {
            unsafe
            {
                state.Target.Receive(in *e);
            }

            return SDL_AppResult.Continue;
        }
        catch (Exception ex)
        {
            return Fail(ex);
        }
    }

    [UnmanagedCallersOnly]
    private static SDL_AppResult OnInit(GCHandle<GameLoop>* state, int argc, byte** argv)
    {
        GameRunner? runner = _current;

        if (runner is null)
            return SDL_AppResult.Failure;

        try
        {
            GameThread.Enter();
            GameLoop loop = runner.Start();

            unsafe
            {
                *state = new GCHandle<GameLoop>(loop);
            }

            return SDL_AppResult.Continue;
        }
        catch (Exception ex)
        {
            return runner.KeepFailure(ex);
        }
    }

    [UnmanagedCallersOnly]
    private static SDL_AppResult OnIterate(GCHandle<GameLoop> state)
    {
        try
        {
            return state.Target.Iterate();
        }
        catch (Exception ex)
        {
            return Fail(ex);
        }
    }

    [UnmanagedCallersOnly]
    private static void OnQuit(GCHandle<GameLoop> state, SDL_AppResult result)
    {
        if (!state.IsAllocated)
            return;

        try
        {
            _current?.End(state.Target);

            if (OperatingSystem.IsBrowser() && result == SDL_AppResult.Success)
                Browser.ShowEnded();
        }
        catch (Exception exception)
        {
            _ = Fail(exception);
        }
        finally
        {
            _current = null;
            state.Dispose();
        }
    }

    private static SDL_AppResult Fail(Exception exception)
    {
        if (!OperatingSystem.IsBrowser())
            return _current?.KeepFailure(exception) ?? SDL_AppResult.Failure;

        Browser.ShowFailed(exception.ToString());
        return SDL_AppResult.Failure;
    }

    private SDL_AppResult KeepFailure(Exception exception)
    {
        _failure ??= ExceptionDispatchInfo.Capture(exception);
        return SDL_AppResult.Failure;
    }
}
