// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Hosting.Engine;

internal static class GameThread
{
    private static int _id;

    internal static bool IsCurrent => _id == 0 || _id == Environment.CurrentManagedThreadId;

    internal static void Enter() => _id = Environment.CurrentManagedThreadId;

    internal static void Leave() => _id = 0;

    internal static void ThrowIfNotCurrent()
    {
        if (DiagnosticsFeature.IsSupported && !IsCurrent)
            throw new InvalidOperationException("Khaos runs the game on one thread. Call this from the methods of your game, such as Initialize, Update or Draw, not from Task.Run or after an await that left the game's thread.");
    }
}
