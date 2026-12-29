// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Tests.Fixtures;

internal sealed class InjectedServices(Window window, AssetLibrary assets, Keyboard keyboard, Mouse mouse, GamepadSeats gamepads)
{
    internal AssetLibrary Assets { get; } = assets;

    internal GamepadSeats Gamepads { get; } = gamepads;

    internal Keyboard Keyboard { get; } = keyboard;

    internal Mouse Mouse { get; } = mouse;

    internal Window Window { get; } = window;
}
