// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Hosting;

/// <summary>
/// When the level of a log is in color in the terminal.
/// </summary>
public enum ConsoleColorMode
{
    /// <summary>
    /// In color, unless the output goes to a file or to another program, or the <c>NO_COLOR</c> environment variable is
    /// set. The default.
    /// </summary>
    Auto = 0,

    /// <summary>
    /// Always in color, even in a file.
    /// </summary>
    Always = 1,

    /// <summary>
    /// Never in color.
    /// </summary>
    Never = 2
}
