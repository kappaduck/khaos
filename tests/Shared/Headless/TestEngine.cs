// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Testing.Headless;

internal static class TestEngine
{
    internal static int Run(Game2D game) => GameRunner.Run(ArgumentsOf(game));

    internal static KhaosEngine Start(Game2D game) => KhaosEngine.Start(ArgumentsOf(game));

    internal static KhaosEngine Start(Game2D game, AssetLibrary assets)
        => KhaosEngine.Start(ArgumentsOf(game) with { Assets = assets });

    internal static KhaosEngine Start(Game2D game, Keyboard keyboard, Mouse mouse)
        => KhaosEngine.Start(ArgumentsOf(game) with { Input = new InputDevices(keyboard, mouse) });

    internal static KhaosEngine Start(Game2D game, GraphicsOptions graphics)
        => KhaosEngine.Start(ArgumentsOf(game) with { Graphics = graphics });

    internal static KhaosEngine Start(Game2D game, GraphicsOptions graphics, ILoggerFactory loggers)
        => KhaosEngine.Start(ArgumentsOf(game) with { Graphics = graphics, Loggers = loggers });

    internal static KhaosEngine Start(Game2D game, TimeProvider clock)
        => KhaosEngine.Start(ArgumentsOf(game) with { Clock = clock });

    internal static KhaosEngine Start(Game2D game, LoopOptions loop, TimeProvider clock)
        => KhaosEngine.Start(ArgumentsOf(game) with { Loop = loop, Clock = clock });

    internal static KhaosEngine Start(Game2D game, EngineOptions engine)
        => KhaosEngine.Start(ArgumentsOf(game) with { Engine = engine });

    internal static KhaosEngine Start(Game2D game, EngineOptions engine, ILoggerFactory loggers)
        => KhaosEngine.Start(ArgumentsOf(game) with { Engine = engine, Loggers = loggers });

    internal static KhaosEngine Start(Game2D game, ILoggerFactory loggers)
        => KhaosEngine.Start(ArgumentsOf(game) with { Loggers = loggers });

    internal static KhaosEngine Start(Game2D game, WindowOptions options)
        => KhaosEngine.Start(ArgumentsOf(game) with { WindowOptions = options });

    internal static KhaosEngine Start(Game2D game, WindowOptions options, GraphicsOptions graphics)
        => KhaosEngine.Start(ArgumentsOf(game) with { WindowOptions = options, Graphics = graphics });

    internal static KhaosEngine Start(Game2D game, Window window, IDisposable? services)
        => KhaosEngine.Start(ArgumentsOf(game) with { Window = window, Services = services });

    internal static NativeSession StartSession(AppMetadata metadata, EngineOptions? engine = null)
        => NativeSession.Start(metadata, engine ?? new EngineOptions(), NullLogger.Instance);

    internal static EngineArguments ArgumentsOf(Game2D game)
    {
        WindowOptions options = new();
        game.ApplyTo(options);

        return new EngineArguments
        {
            Game = game,
            WindowOptions = options,
            Graphics = new GraphicsOptions { VSync = VSync.Disabled },
            Clock = new SteppedClock()
        };
    }
}
