// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;

namespace KappaDuck.Khaos;

/// <summary>
/// The clock of a game, which slows it down, speeds it up or freezes it.
/// </summary>
/// <remarks>
/// A change counts from the next frame. The length of a fixed step never changes, so the game takes fewer steps when it
/// is slow. What must keep the real time reads <see cref="GameTime.Real"/>.
/// </remarks>
public sealed class GameClock
{
    private const float Fastest = 100f;

    private readonly long _frequency;

    private long _frozen;
    private double _rest;

    internal GameClock(long frequency) => _frequency = frequency;

    /// <summary>
    /// Gets whether <see cref="Freeze"/> still holds the game.
    /// </summary>
    public bool Frozen => _frozen > 0;

    /// <summary>
    /// Gets or sets how fast the time of the game goes, from 0, which stops it, to 100. 0.5 is half as fast. 1 by default.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is below 0, above 100 or not a number.</exception>
    /// <exception cref="InvalidOperationException">The call is not on the game's thread.</exception>
    public float Speed
    {
        get;
        set
        {
            GameThread.ThrowIfNotCurrent();

            if (float.IsNaN(value) || value is < 0f or > Fastest)
                throw new ArgumentOutOfRangeException(nameof(value), value, "The speed of the clock goes from 0 to 100.");

            field = value;
        }
    } = 1f;

    /// <summary>
    /// Stops the time of the game for a moment, such as when a sword lands. While it is already frozen, the freeze that
    /// ends last wins.
    /// </summary>
    /// <param name="duration">How long to freeze, in real time.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="duration"/> is negative.</exception>
    /// <exception cref="InvalidOperationException">The call is not on the game's thread.</exception>
    public void Freeze(TimeSpan duration)
    {
        GameThread.ThrowIfNotCurrent();
        ArgumentOutOfRangeException.ThrowIfLessThan(duration, TimeSpan.Zero);

        _frozen = Math.Max(_frozen, (long)(duration.TotalSeconds * _frequency));
    }

    internal long Scale(long elapsed)
    {
        long frozen = Math.Min(elapsed, _frozen);
        _frozen -= frozen;

        double scaled = ((elapsed - frozen) * (double)Speed) + _rest;
        long whole = (long)scaled;
        _rest = scaled - whole;

        return whole;
    }
}
