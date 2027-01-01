// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// How the game fits a window of another size.
/// </summary>
public enum Scaling
{
    /// <summary>
    /// The game is as large as the window allows, with bars around it. The default.
    /// </summary>
    Letterbox = 0,

    /// <summary>
    /// The game is 2 times larger, 3 times larger and so on, with bars around it. Pixel art stays sharp.
    /// </summary>
    IntegerScale = 1,

    /// <summary>
    /// The game fills the window, and two of its sides are cut.
    /// </summary>
    Overscan = 2,

    /// <summary>
    /// The game fills the window, and looks wider or taller than it is.
    /// </summary>
    Stretch = 3,

    /// <summary>
    /// The game keeps its size, and a larger window shows more of it.
    /// </summary>
    Disabled = 4
}
