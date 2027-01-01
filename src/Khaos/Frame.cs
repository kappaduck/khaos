// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos;

/// <summary>
/// The frame being drawn, which <see cref="Game2D.Draw"/> receives.
/// </summary>
public readonly record struct Frame
{
    internal Frame(float alpha, in GameTime time)
    {
        Alpha = alpha;
        Time = time;
    }

    /// <summary>
    /// How far the frame is between the last fixed step, at 0, and the next one, at 1.
    /// </summary>
    /// <remarks>
    /// Draw what moves at <c>Point.Lerp(previous, current, frame.Alpha)</c>, and it stays smooth on any screen.
    /// </remarks>
    public float Alpha { get; }

    /// <summary>
    /// The time of the frame, for what only shows, such as a light that pulses.
    /// </summary>
    public GameTime Time { get; }
}
