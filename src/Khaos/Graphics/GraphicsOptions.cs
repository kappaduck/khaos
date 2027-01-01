// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// How the game is drawn.
/// </summary>
public sealed class GraphicsOptions
{
    internal const string Section = "graphics";

    /// <summary>
    /// The color of the bars around the game, when the window is wider or taller than it. Black by default.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>graphics:letterboxColor</c>, such as <c>"#101820"</c>.
    /// </remarks>
    public Color LetterboxColor { get; set; } = Color.Black;

    /// <summary>
    /// The most frames that the game draws per second. 0 by default, without a limit.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>graphics:maxFrameRate</c>.
    /// </remarks>
    public int MaxFrameRate { get; set; }

    /// <summary>
    /// Whether images keep their pixels sharp when they are drawn larger, for pixel art. <see langword="false"/> by
    /// default.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>graphics:pixelArt</c>.
    /// </remarks>
    public bool PixelArt { get; set; }

    /// <summary>
    /// What the game draws with. <see cref="RenderDriver.Auto"/> by default.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>graphics:renderDriver</c>. When the computer does not have it, Khaos picks another one
    /// and writes a warning.
    /// </remarks>
    public RenderDriver RenderDriver { get; set; }

    /// <summary>
    /// How the game fits a window of another size. <see cref="Scaling.Letterbox"/> by default.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>graphics:scaling</c>, such as <c>"integerScale"</c>.
    /// </remarks>
    public Scaling Scaling { get; set; }

    /// <summary>
    /// How the game waits for the screen before it shows a frame. <see cref="VSync.Enabled"/> by default.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>graphics:vsync</c>, with <c>true</c>, <c>false</c>, <c>"adaptive"</c> or a number from
    /// 1 to 4.
    /// </remarks>
    public VSync VSync { get; set; } = VSync.Enabled;
}
