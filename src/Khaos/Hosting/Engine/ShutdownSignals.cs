// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Runtime.Versioning;

namespace KappaDuck.Khaos.Hosting.Engine;

[UnsupportedOSPlatform("browser")]
internal sealed class ShutdownSignals : IDisposable
{
    private static readonly TimeSpan GameEndTimeout = TimeSpan.FromSeconds(30);

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "A signal can still arrive on another thread and wait on it after Dispose.")]
    private readonly ManualResetEventSlim _ended = new();

    private readonly PosixSignalRegistration[] _registrations;

    private int _received;

    internal ShutdownSignals()
    {
        ReadOnlySpan<PosixSignal> handled = Handled;
        _registrations = new PosixSignalRegistration[handled.Length];

        for (int i = 0; i < handled.Length; i++)
            _registrations[i] = PosixSignalRegistration.Create(handled[i], Handle);
    }

    internal static ReadOnlySpan<PosixSignal> Handled => [PosixSignal.SIGHUP, PosixSignal.SIGINT, PosixSignal.SIGQUIT, PosixSignal.SIGTERM];

    public void Dispose()
    {
        _ended.Set();

        foreach (PosixSignalRegistration registration in _registrations)
            registration.Dispose();
    }

    internal void Handle(PosixSignalContext context)
    {
        if (Interlocked.Exchange(ref _received, 1) != 0)
            return;

        SDL_Event quit = new(SDL_EventType.Quit);
        context.Cancel = SDL3.PushEvent(ref quit);

        if (context.Cancel && WindowsEndsTheProcess(context.Signal))
            _ = _ended.Wait(GameEndTimeout);
    }

    private static bool WindowsEndsTheProcess(PosixSignal signal) => OperatingSystem.IsWindows() && signal is PosixSignal.SIGHUP or PosixSignal.SIGTERM;
}
