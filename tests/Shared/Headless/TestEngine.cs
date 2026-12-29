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
    internal static int Run(Game2D game) => ArgumentsOf(game).ToRunner().Run();

    internal static RunningLoop Start(Game2D game) => RunningLoop.Start(ArgumentsOf(game));

    internal static RunningLoop Start(Game2D game, AssetLibrary assets)
        => RunningLoop.Start(ArgumentsOf(game) with { Assets = assets });

    internal static RunningLoop Start(Game2D game, Keyboard keyboard, Mouse mouse)
        => RunningLoop.Start(ArgumentsOf(game) with { Input = new InputDevices(keyboard, mouse, new GamepadSeats()) });

    internal static RunningLoop Start(Game2D game, GamepadSeats gamepads)
        => RunningLoop.Start(ArgumentsOf(game) with { Input = Devices(gamepads) });

    internal static RunningLoop Start(Game2D game, GamepadSeats gamepads, ILoggerFactory loggers)
        => RunningLoop.Start(ArgumentsOf(game) with { Input = Devices(gamepads), Loggers = loggers });

    internal static RunningLoop Start(Game2D game, TimeProvider clock)
        => RunningLoop.Start(ArgumentsOf(game) with { Input = Devices(new GamepadSeats()), Clock = clock });

    internal static RunningLoop Start(Game2D game, InputOptions input, ILoggerFactory loggers)
        => RunningLoop.Start(ArgumentsOf(game) with { Input = Devices(new GamepadSeats()), InputOptions = input, Loggers = loggers });

    internal static RunningLoop Start(Game2D game, GamepadSeats gamepads, InputOptions input)
        => RunningLoop.Start(ArgumentsOf(game) with { Input = Devices(gamepads), InputOptions = input });

    internal static RunningLoop Start(Game2D game, GamepadSeats gamepads, TimeProvider clock)
        => RunningLoop.Start(ArgumentsOf(game) with { Input = Devices(gamepads), Clock = clock });

    internal static RunningLoop Start(Game2D game, InputOptions input)
        => RunningLoop.Start(ArgumentsOf(game) with { InputOptions = input });

    internal static RunningLoop Start(Game2D game, GraphicsOptions graphics)
        => RunningLoop.Start(ArgumentsOf(game) with { Graphics = graphics });

    internal static RunningLoop Start(Game2D game, GraphicsOptions graphics, ILoggerFactory loggers)
        => RunningLoop.Start(ArgumentsOf(game) with { Graphics = graphics, Loggers = loggers });

    internal static RunningLoop Start(Game2D game, LoopOptions loop, TimeProvider clock)
        => RunningLoop.Start(ArgumentsOf(game) with { Loop = loop, Clock = clock });

    internal static RunningLoop Start(Game2D game, EngineOptions engine)
        => RunningLoop.Start(ArgumentsOf(game) with { Engine = engine });

    internal static RunningLoop Start(Game2D game, EngineOptions engine, ILoggerFactory loggers)
        => RunningLoop.Start(ArgumentsOf(game) with { Engine = engine, Loggers = loggers });

    internal static RunningLoop Start(Game2D game, ILoggerFactory loggers)
        => RunningLoop.Start(ArgumentsOf(game) with { Loggers = loggers });

    internal static RunningLoop Start(Game2D game, WindowOptions options)
        => RunningLoop.Start(ArgumentsOf(game) with { WindowOptions = options });

    internal static RunningLoop Start(Game2D game, WindowOptions options, GraphicsOptions graphics)
        => RunningLoop.Start(ArgumentsOf(game) with { WindowOptions = options, Graphics = graphics });

    internal static RunningLoop Start(Game2D game, Window window, IDisposable? services)
        => RunningLoop.Start(ArgumentsOf(game) with { Window = window, Services = services });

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

    private static InputDevices Devices(GamepadSeats gamepads)
        => new(new Keyboard(), new Mouse(), gamepads);
}
