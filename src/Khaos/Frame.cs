// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos;

/// <summary>
/// Represents the frame being drawn.
/// </summary>
public readonly record struct Frame
{
    internal Frame(float alpha, in GameTime time)
    {
        Alpha = alpha;
        Time = time;
    }

    /// <summary>
    /// Gets how far the frame is between the last fixed step, at 0, and the next one, at 1.
    /// </summary>
    /// <remarks>
    /// Draw a moving thing at <c>Point.Lerp(previous, current, frame.Alpha)</c> so it moves smoothly on any screen.
    /// </remarks>
    public float Alpha { get; }

    /// <summary>
    /// Gets the time of the frame. Use it for what only shows, such as a light that pulses.
    /// </summary>
    public GameTime Time { get; }
}
