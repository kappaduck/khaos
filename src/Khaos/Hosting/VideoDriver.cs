// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Hosting;

/// <summary>
/// What opens the window of the game.
/// </summary>
public enum VideoDriver
{
    /// <summary>
    /// The one that fits the computer. The default.
    /// </summary>
    Auto = 0,

    /// <summary>
    /// Wayland, on Linux.
    /// </summary>
    Wayland = 1,

    /// <summary>
    /// X11, on Linux. It also works on a Wayland desktop, through XWayland.
    /// </summary>
    X11 = 2,

    /// <summary>
    /// No window on the screen, for tests and servers.
    /// </summary>
    Offscreen = 3
}
