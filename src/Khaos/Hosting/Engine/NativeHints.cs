// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Hosting.Engine;

internal static partial class NativeHints
{
    internal static void Apply(IDictionary<string, string> native, ILogger logger)
    {
        foreach ((string name, string value) in native)
            _ = TrySet(name.ToUpperInvariant(), value, logger);
    }

    internal static void Force(string name, string value)
        => SDL3.ThrowIfFailed(SDL3.SetHintWithPriority(name, value, SDL_HintPriority.Override));

    internal static void Reset(string name) => SDL3.ThrowIfFailed(SDL3.ResetHint(name));

    internal static bool TrySet(string name, string value, ILogger logger)
    {
        if (SDL3.GetEnv(name) is { } kept)
        {
            KeptFromEnvironment(logger, name, kept, value);
            return false;
        }

        SDL3.ThrowIfFailed(SDL3.SetHint(name, value));
        return true;
    }

    internal static void SetDefault(string name, string value)
        => _ = SDL3.SetHintWithPriority(name, value, SDL_HintPriority.Default);

    [LoggerMessage(Level = LogLevel.Debug, Message = "The native setting {Name} keeps {Kept} from the environment, instead of {Value}.")]
    private static partial void KeptFromEnvironment(ILogger logger, string name, string kept, string value);
}
