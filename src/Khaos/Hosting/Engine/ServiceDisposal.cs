// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Logging;

namespace KappaDuck.Khaos.Hosting.Engine;

internal static class ServiceDisposal
{
    private const string Failure = "The services of the game could not be disposed";

    [SuppressMessage("Usage", "VSTHRD002:Avoid problematic synchronous waits", Justification = "A native callback cannot await, and the desktop loop has no synchronization context to deadlock on.")]
    internal static void Dispose(IDisposable? services)
    {
        if (services is not IAsyncDisposable asyncServices)
        {
            services?.Dispose();
            return;
        }

        Task disposal = asyncServices.DisposeAsync().AsTask();

        if (OperatingSystem.IsBrowser() && !disposal.IsCompleted)
        {
            _ = disposal.ContinueWith(static task => LogFailure.TryReport(Failure, task.Exception!), CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
            return;
        }

        disposal.GetAwaiter().GetResult();
    }
}
