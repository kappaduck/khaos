// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Hosting.Engine;

internal static class GameThread
{
    internal const string Elsewhere = "Khaos runs the game on one thread. Call this from the methods of your game, such as Initialize, Update or Draw, not from Task.Run or after an await that left the game's thread.";

    private static int _id;

    [FeatureSwitchDefinition("KappaDuck.Khaos.Diagnostics.IsSupported")]
    internal static bool IsChecked { get; } = !AppContext.TryGetSwitch("KappaDuck.Khaos.Diagnostics.IsSupported", out bool supported) || supported;

    internal static bool IsHere => _id == 0 || _id == Environment.CurrentManagedThreadId;

    internal static void Enter() => _id = Environment.CurrentManagedThreadId;

    internal static void Leave() => _id = 0;

    internal static void ThrowIfElsewhere()
    {
        if (IsChecked && !IsHere)
            throw new InvalidOperationException(Elsewhere);
    }
}
