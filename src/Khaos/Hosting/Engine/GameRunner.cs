// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.Web;
using System.Runtime.ExceptionServices;

namespace KappaDuck.Khaos.Hosting.Engine;

internal static class GameRunner
{
    private static ExceptionDispatchInfo? _failure;
    private static EngineArguments? _arguments;

    internal static int Run(EngineArguments arguments)
    {
        if (NativeSession.Started)
        {
            ServiceDisposal.Dispose(arguments.Services);
            ThrowIfRunning();
        }

        _failure = null;
        _arguments = arguments;

        try
        {
            int exitCode = EnterLoop();

            TakeFailure()?.Throw();
            return exitCode;
        }
        finally
        {
            GameThread.Leave();

            if (TryReclaim(arguments))
                ServiceDisposal.Dispose(arguments.Services);
        }
    }

    internal static void ThrowIfRunning()
    {
        if (NativeSession.Started)
            throw new InvalidOperationException("A game is already running. Only one game runs at a time.");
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
    private static SDL_AppResult OnEvent(GCHandle<KhaosEngine> state, SDL_Event* e)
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
    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "The GCHandle keeps the engine, and OnQuit disposes it.")]
    private static SDL_AppResult OnInit(GCHandle<KhaosEngine>* state, int argc, byte** argv)
    {
        if (_arguments is not { } arguments)
            return SDL_AppResult.Failure;

        try
        {
            GameThread.Enter();

            KhaosEngine engine = KhaosEngine.Start(arguments);
            _arguments = null;

            unsafe
            {
                *state = new GCHandle<KhaosEngine>(engine);
            }

            return SDL_AppResult.Continue;
        }
        catch (Exception ex)
        {
            return KeepFailure(ex);
        }
    }

    [UnmanagedCallersOnly]
    private static SDL_AppResult OnIterate(GCHandle<KhaosEngine> state)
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
    private static void OnQuit(GCHandle<KhaosEngine> state, SDL_AppResult result)
    {
        if (!state.IsAllocated)
            return;

        try
        {
            state.Target.Dispose();

            if (OperatingSystem.IsBrowser() && result == SDL_AppResult.Success)
                Browser.ShowEnded();
        }
        catch (Exception exception)
        {
            _ = Fail(exception);
        }
        finally
        {
            state.Dispose();
        }
    }

    private static SDL_AppResult Fail(Exception exception)
    {
        if (!OperatingSystem.IsBrowser())
            return KeepFailure(exception);

        Browser.ShowFailed(exception.ToString());
        return SDL_AppResult.Failure;
    }

    private static SDL_AppResult KeepFailure(Exception exception)
    {
        _failure ??= ExceptionDispatchInfo.Capture(exception);
        return SDL_AppResult.Failure;
    }

    private static ExceptionDispatchInfo? TakeFailure()
    {
        ExceptionDispatchInfo? failure = _failure;

        _failure = null;
        return failure;
    }

    private static bool TryReclaim(EngineArguments arguments)
    {
        if (!ReferenceEquals(_arguments, arguments))
            return false;

        _arguments = null;
        return true;
    }
}
