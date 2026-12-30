// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Configuration;

namespace KappaDuck.Khaos.Tests.Fixtures;

internal sealed class InjectedServices(Window window, AssetLibrary assets, Keyboard keyboard, Mouse mouse, GamepadSeats gamepads, InputActions actions, IReadOnlyList<PlayerInput> players, IConfiguration configuration)
{
    internal InputActions Actions { get; } = actions;

    internal AssetLibrary Assets { get; } = assets;

    internal IConfiguration Configuration { get; } = configuration;

    internal GamepadSeats Gamepads { get; } = gamepads;

    internal Keyboard Keyboard { get; } = keyboard;

    internal Mouse Mouse { get; } = mouse;

    internal IReadOnlyList<PlayerInput> Players { get; } = players;

    internal Window Window { get; } = window;
}
