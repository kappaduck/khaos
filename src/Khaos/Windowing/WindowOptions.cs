// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Windowing;

/// <summary>
/// How the window of the game opens.
/// </summary>
/// <remarks>
/// In the settings, each option has its name in the <c>window</c> section, such as <c>window:fullscreen</c>.
/// </remarks>
public sealed class WindowOptions
{
    internal const string Section = "window";

    /// <summary>
    /// Whether the window has no title bar and no borders. <see langword="false"/> by default.
    /// </summary>
    public bool Borderless { get; set; }

    /// <summary>
    /// The screen that the window opens on, by its <see cref="Display.Key"/> or its name. <see langword="null"/> by
    /// default, for the main screen.
    /// </summary>
    /// <remarks>
    /// The window opens on the main screen when no connected screen has that name. On Linux with Wayland, only a
    /// fullscreen window follows it.
    /// </remarks>
    public string? Display { get; set; }

    /// <summary>
    /// Whether the window covers the whole screen. <see langword="false"/> by default.
    /// </summary>
    public bool Fullscreen { get; set; }

    /// <summary>
    /// The height of the window in logical units, without its title bar. The height of the game by default.
    /// </summary>
    public int Height { get; set; } = 720;

    /// <summary>
    /// Where the window opens on its screen, in logical units from the top-left corner. <see langword="null"/> by
    /// default, for the middle.
    /// </summary>
    /// <remarks>
    /// Only your code can set it, and not the settings. It does nothing where <see cref="Window.CanMove"/> is
    /// <see langword="false"/>.
    /// </remarks>
    public PointI? Position { get; set; }

    /// <summary>
    /// Whether the player can resize the window by its edges. <see langword="false"/> by default.
    /// </summary>
    /// <remarks>
    /// In the browser, the window always follows the size of the page.
    /// </remarks>
    public bool Resizable { get; set; }

    /// <summary>
    /// The title of the window. The one that the game gives by default, or the name of the game.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The width of the window in logical units, without its borders. The width of the game by default.
    /// </summary>
    public int Width { get; set; } = 1280;
}
