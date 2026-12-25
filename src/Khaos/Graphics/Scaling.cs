// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// How the game fits a window that does not have its size.
/// </summary>
public enum Scaling
{
    /// <summary>
    /// The game grows as large as the window allows and keeps its proportions. Bars fill the rest of the window.
    /// </summary>
    Letterbox = 0,

    /// <summary>
    /// The game grows by whole multiples only, such as 2 or 3 times its size, so pixel art stays crisp. Bars fill the
    /// rest of the window.
    /// </summary>
    IntegerScale = 1,

    /// <summary>
    /// The game fills the window and keeps its proportions. What does not fit is cut off on two sides.
    /// </summary>
    Overscan = 2,

    /// <summary>
    /// The game fills the window and loses its proportions when the window has other ones.
    /// </summary>
    Stretch = 3,

    /// <summary>
    /// The game is not scaled. It draws in the units of the window and sees more when the window grows.
    /// </summary>
    Disabled = 4
}
