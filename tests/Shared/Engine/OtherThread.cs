// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using System.Runtime.ExceptionServices;

namespace KappaDuck.Khaos.Testing.Engine;

internal static class OtherThread
{
    internal static void Call(Action action)
    {
        ExceptionDispatchInfo? failure = null;

        GameThread.Enter();

        try
        {
            Thread thread = new(() =>
            {
                try
                {
                    action();
                }
                catch (Exception exception)
                {
                    failure = ExceptionDispatchInfo.Capture(exception);
                }
            });

            thread.Start();
            thread.Join();
        }
        finally
        {
            GameThread.Leave();
        }

        failure?.Throw();
    }
}
