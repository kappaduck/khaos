// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Tests.Fixtures;

internal sealed class InjectedServices(Window window, Keyboard keyboard, Mouse mouse)
{
    internal Keyboard Keyboard { get; } = keyboard;

    internal Mouse Mouse { get; } = mouse;

    internal Window Window { get; } = window;
}
