// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Hosting.Logging.Console;

internal static class LogFailure
{
    internal static bool TryReport(string message, Exception exception)
    {
        try
        {
            System.Console.Error.WriteLine($"{message}: {exception}");
            return true;
        }
        catch
        {
            return false;
        }
    }
}
