// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Hosting;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;

namespace KappaDuck.Khaos.Benchmarks.Engine;

internal static class Headless
{
    private const string Diagnostics = "KappaDuck.Khaos.Diagnostics.IsSupported";
    private const string OnScreenVariable = "KHAOS_BENCHMARKS_ON_SCREEN";
    private const int WindowSide = 16;

    internal static RunningLoop Start(Game2D game, TimeProvider clock, ReadOnlySpan<InputActionDefinition> actions)
    {
        SetupEngine();

        InputDevices input = TestEngine.DevicesWith(new GamepadSeats(), actions);
        EngineArguments args = TestEngine.ArgumentsOf(game) with { Clock = clock, Input = input };

        if (!RunsOnScreen())
        {
            args.Graphics.Scaling = Scaling.Disabled;
            args.WindowOptions.Height = WindowSide;
            args.WindowOptions.Width = WindowSide;
        }

        return RunningLoop.Start(args);
    }

    internal static RunningLoop Start(Game2D game, TimeProvider clock) => Start(game, clock, []);

    internal static RunningLoop Start(Game2D game) => Start(game, TimeProvider.System);

    internal static TestGraphics StartGraphics()
    {
        SetupEngine();
        return new TestGraphics();
    }

    internal static RunningLoop StartWithBars(Game2D game)
    {
        SetupEngine();

        EngineArguments args = TestEngine.ArgumentsOf(game);
        int side = RunsOnScreen() ? game.Size.Height : WindowSide;

        args.WindowOptions.Height = side;
        args.WindowOptions.Width = side;

        return RunningLoop.Start(args);
    }

    private static void SetupEngine()
    {
        AppContext.SetSwitch(Diagnostics, false);

        if (!RunsOnScreen())
            UseOffscreen();

        static void UseOffscreen()
        {
            if (!SDL3.SetHintWithPriority(SDL3.VideoDriver, VideoDriver.Offscreen.Name, SDL_HintPriority.Override))
                throw new InvalidOperationException("SDL refused the offscreen video driver hint.");
        }
    }

    private static bool RunsOnScreen() => Environment.GetEnvironmentVariable(OnScreenVariable) == "1";
}
