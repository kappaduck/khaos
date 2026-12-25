// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos;

/// <summary>
/// How the game loop keeps time.
/// </summary>
public sealed class LoopOptions
{
    internal const string Section = "loop";

    /// <summary>
    /// Gets or sets how many fixed steps the game takes per second, from 1 to 1000. 60 by default.
    /// </summary>
    /// <remarks>
    /// Only the code sets it, since it changes how the game plays: the settings cannot replace it.
    /// </remarks>
    public int FixedRate { get; set; } = 60;

    /// <summary>
    /// Gets or sets the most time one frame counts, so a slow frame does not make the game catch up for long. A quarter
    /// of a second by default.
    /// </summary>
    /// <remarks>
    /// In the settings, the key is <c>loop:maxFrameTime</c>, in seconds, such as <c>0.25</c>. It must be at least one
    /// fixed step and at most 1 second.
    /// </remarks>
    public TimeSpan MaxFrameTime { get; set; } = TimeSpan.FromSeconds(0.25);

    /// <summary>
    /// Gets or sets whether the game stops while its window is minimized or the desktop says nobody can see it (in the
    /// browser, while its tab is in the background), and picks up where it left off when it comes back.
    /// <see langword="true"/> by default.
    /// </summary>
    /// <remarks>
    /// In the settings, the key is <c>loop:pauseWhenMinimized</c>. To handle it yourself, turn it off and react to
    /// <c>WindowMinimized</c>, <c>WindowRestored</c>, <c>WindowHidden</c> and <c>WindowShown</c>.
    /// </remarks>
    public bool PauseWhenMinimized { get; set; } = true;
}
