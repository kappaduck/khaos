// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos;

/// <summary>
/// The speed of the game loop, and when it pauses.
/// </summary>
public sealed class LoopOptions
{
    internal const string Section = "loop";

    /// <summary>
    /// How many times per second <see cref="Game2D.FixedUpdate"/> runs, from 1 to 1000. 60 by default.
    /// </summary>
    /// <remarks>
    /// Only your code can set it, and not the settings, since it changes how the game plays.
    /// </remarks>
    public int FixedRate { get; set; } = 60;

    /// <summary>
    /// The most time one frame can count, so the game does not rush to catch up after a slow one. A quarter of a second
    /// by default.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>loop:maxFrameTime</c>, in seconds. It goes from one fixed step to 1 second.
    /// </remarks>
    public TimeSpan MaxFrameTime { get; set; } = TimeSpan.FromSeconds(0.25);

    /// <summary>
    /// Whether the game pauses while nobody can see it, such as when its window is minimized or its browser tab is
    /// hidden. <see langword="true"/> by default.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>loop:pauseWhenMinimized</c>.
    /// </remarks>
    public bool PauseWhenMinimized { get; set; } = true;
}
