// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Testing.Headless;

namespace KappaDuck.Khaos.Benchmarks.Frames;

internal static class Headless
{
    private const string OnScreenVariable = "KHAOS_BENCHMARKS_ON_SCREEN";

    internal static RunningLoop Start(Game2D game) => Start(game, TimeProvider.System);

    internal static RunningLoop Start(Game2D game, ReadOnlySpan<InputActionDefinition> actions) => Start(game, TimeProvider.System, actions);

    internal static RunningLoop Start(Game2D game, TimeProvider clock) => Start(game, clock, []);

    internal static RunningLoop Start(Game2D game, TimeProvider clock, ReadOnlySpan<InputActionDefinition> actions)
    {
        UseOffscreenUnlessAsked();

        InputDevices input = TestEngine.DevicesWith(new GamepadSeats(), actions);

        return RunningLoop.Start(TestEngine.ArgumentsOf(game) with { Clock = clock, Input = input });
    }

    internal static void UseOffscreenUnlessAsked()
    {
        if (!RunsOnScreen())
            UseOffscreen();
    }

    private static bool RunsOnScreen() => Environment.GetEnvironmentVariable(OnScreenVariable) == "1";

    private static void UseOffscreen()
    {
        if (!SDL3.SetHintWithPriority(SDL3.VideoDriver, VideoDriver.Offscreen.Name, SDL_HintPriority.Override))
            throw new InvalidOperationException("SDL refused the offscreen video driver hint.");
    }
}
