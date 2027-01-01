// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Hosting;

/// <summary>
/// What happens to a log when the terminal is too slow and too many are already waiting.
/// </summary>
public enum ConsoleQueueFullMode
{
    /// <summary>
    /// The game waits, so no log is lost. The default.
    /// </summary>
    Wait = 0,

    /// <summary>
    /// The log is lost, so the game never waits. A line then says how many were lost.
    /// </summary>
    Drop = 1
}
