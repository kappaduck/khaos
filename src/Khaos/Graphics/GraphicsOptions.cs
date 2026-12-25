// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// How the game draws on the screen.
/// </summary>
public sealed class GraphicsOptions
{
    internal const string Section = "graphics";

    /// <summary>
    /// Gets or sets the color of the bars around the game when the window does not have its proportions.
    /// <see cref="Color.Black"/> by default.
    /// </summary>
    /// <remarks>
    /// In the settings, the key is <c>graphics:letterboxColor</c>, and it accepts a color such as <c>"#101820"</c>.
    /// </remarks>
    public Color LetterboxColor { get; set; } = Color.Black;

    /// <summary>
    /// Gets or sets the most frames the game draws per second. 0 by default, for no limit.
    /// </summary>
    /// <remarks>
    /// In the settings, the key is <c>graphics:maxFrameRate</c>.
    /// </remarks>
    public int MaxFrameRate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the images are drawn as pixel art, with sharp pixels at any size.
    /// <see langword="false"/> by default.
    /// </summary>
    /// <remarks>
    /// In the settings, the key is <c>graphics:pixelArt</c>.
    /// </remarks>
    public bool PixelArt { get; set; }

    /// <summary>
    /// Gets or sets the graphics API the game draws with. <see cref="RenderDriver.Auto"/> by default.
    /// </summary>
    /// <remarks>
    /// In the settings, the key is <c>graphics:renderDriver</c>. When the computer does not support it, Khaos writes a
    /// warning and picks another one.
    /// </remarks>
    public RenderDriver RenderDriver { get; set; }

    /// <summary>
    /// Gets or sets how the game fits a window that does not have its size. <see cref="Scaling.Letterbox"/> by
    /// default.
    /// </summary>
    /// <remarks>
    /// In the settings, the key is <c>graphics:scaling</c>, and it accepts <c>"letterbox"</c>,
    /// <c>"integerScale"</c>, <c>"overscan"</c>, <c>"stretch"</c> or <c>"disabled"</c>.
    /// </remarks>
    public Scaling Scaling { get; set; }

    /// <summary>
    /// Gets or sets how the game waits for the screen before it shows each frame. <see cref="VSync.Enabled"/> by
    /// default.
    /// </summary>
    /// <remarks>
    /// In the settings, the key is <c>graphics:vsync</c>, and it accepts <c>true</c>, <c>false</c>, <c>"adaptive"</c>
    /// or a number of refreshes per frame, from 1 to 4. It does nothing in the browser.
    /// </remarks>
    public VSync VSync { get; set; } = VSync.Enabled;
}
