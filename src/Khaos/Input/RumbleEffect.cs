// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Gamepads;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// A rumble that changes over time, such as a few short hits or a rumble that dies out. Play it with
/// <see cref="Gamepad.Rumble(RumbleEffect)"/>.
/// </summary>
public readonly record struct RumbleEffect
{
    private readonly int _count;
    private readonly float _first;
    private readonly float _last;
    private readonly double _length;
    private readonly Shape _shape;

    private RumbleEffect(Shape shape, float first, float last, double length, int count)
    {
        _shape = shape;
        _first = Clamped(first);
        _last = Clamped(last);
        _length = length;
        _count = count;
    }

    /// <summary>
    /// Gets how long the effect lasts, from its start to its end.
    /// </summary>
    public TimeSpan Duration => TimeSpan.FromSeconds(Seconds);

    internal double Seconds => _shape == Shape.Pulse ? _length * ((2d * _count) - 1d) : _length;

    /// <summary>
    /// Makes a rumble that keeps the same strength from its start to its end.
    /// </summary>
    /// <param name="strong">The strength of the big motor, from 0 to 1. It gives a deep rumble.</param>
    /// <param name="weak">The strength of the small motor, from 0 to 1. It gives a fine buzz.</param>
    /// <param name="duration">How long the gamepad shakes.</param>
    /// <returns>The effect, ready to play.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The duration is below zero.</exception>
    public static RumbleEffect Constant(float strong, float weak, TimeSpan duration)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(duration, TimeSpan.Zero);
        return new RumbleEffect(Shape.Constant, strong, weak, duration.TotalSeconds, 1);
    }

    /// <summary>
    /// Makes a rumble that goes from one strength to another, such as an engine that dies out.
    /// </summary>
    /// <param name="from">The strength at the start, from 0 to 1.</param>
    /// <param name="to">The strength at the end, from 0 to 1.</param>
    /// <param name="duration">How long the effect takes to go from one strength to the other.</param>
    /// <returns>The effect, ready to play.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The duration is below zero.</exception>
    public static RumbleEffect Fade(float from, float to, TimeSpan duration)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(duration, TimeSpan.Zero);
        return new RumbleEffect(Shape.Fade, from, to, duration.TotalSeconds, 1);
    }

    /// <summary>
    /// Makes a few short hits in a row, with a rest as long as a hit between two of them.
    /// </summary>
    /// <param name="strength">The strength of each hit, from 0 to 1.</param>
    /// <param name="length">How long each hit lasts, and each rest.</param>
    /// <param name="count">The number of hits, 1 or more.</param>
    /// <returns>The effect, ready to play.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The length is below zero, or the count is below 1.</exception>
    public static RumbleEffect Pulse(float strength, TimeSpan length, int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(length, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        return new RumbleEffect(Shape.Pulse, strength, strength, length.TotalSeconds, count);
    }

    /// <summary>
    /// Describes the effect for the debugger and the logs, such as <c>Fade from 1 to 0 over 2 s</c>.
    /// </summary>
    /// <returns>Its shape, its strengths and how long it lasts.</returns>
    public override string ToString() => _shape switch
    {
        Shape.Constant => $"Constant rumble {_first} and {_last} for {_length} s",
        Shape.Fade => $"Fade from {_first} to {_last} over {_length} s",
        Shape.Pulse => $"{_count} {(_count == 1 ? "pulse" : "pulses")} of {_first}, {_length} s each",
        _ => nameof(RumbleEffect)
    };

    internal MotorStrengths StrengthsAt(double seconds)
    {
        if (seconds >= Seconds)
            return default;

        if (_shape == Shape.Constant)
            return new MotorStrengths(_first, _last);

        float strength = _shape == Shape.Fade
            ? float.Lerp(_first, _last, (float)(seconds / _length))
            : IsHit(seconds) ? _first : 0f;

        return new MotorStrengths(strength, strength);
    }

    private bool IsHit(double seconds) => (long)(seconds / _length) % 2 == 0;

    private static float Clamped(float strength) => strength > 0f ? MathF.Min(strength, 1f) : 0f;

    private enum Shape
    {
        Constant,
        Fade,
        Pulse
    }
}
