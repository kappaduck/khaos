// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Testing.Headless;

namespace KappaDuck.Khaos.Benchmarks.Frames;

internal static class Headless
{
    private const string OnScreenVariable = "KHAOS_BENCHMARKS_ON_SCREEN";

    internal static KhaosEngine Start(Game2D game) => Start(game, TimeProvider.System);

    internal static KhaosEngine Start(Game2D game, TimeProvider clock)
    {
        if (!RunsOnScreen())
            UseOffscreen();

        return KhaosEngine.Start(TestEngine.ArgumentsOf(game) with { Clock = clock });
    }

    private static bool RunsOnScreen() => Environment.GetEnvironmentVariable(OnScreenVariable) == "1";

    private static void UseOffscreen()
    {
        if (!SDL3.SetHintWithPriority(SDL3.VideoDriver, VideoDriver.Offscreen.Name, SDL_HintPriority.Override))
            throw new InvalidOperationException("SDL refused the offscreen video driver hint.");
    }
}
