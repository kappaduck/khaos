// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Gamepads;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// A way to shake a gamepad that changes over time, such as a few short hits. Play it with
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
    /// How long the effect lasts.
    /// </summary>
    public TimeSpan Duration => TimeSpan.FromSeconds(Seconds);

    internal double Seconds => _shape == Shape.Pulse ? _length * ((2d * _count) - 1d) : _length;

    /// <summary>
    /// Creates a rumble that keeps the same strength.
    /// </summary>
    /// <param name="strong">How strong the big motor is, from 0 to 1. It feels deep.</param>
    /// <param name="weak">How strong the small motor is, from 0 to 1. It feels like a buzz.</param>
    /// <param name="duration">How long the rumble lasts.</param>
    /// <returns>The effect, ready to play.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="duration"/> is negative.</exception>
    public static RumbleEffect Constant(float strong, float weak, TimeSpan duration)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(duration, TimeSpan.Zero);
        return new RumbleEffect(Shape.Constant, strong, weak, duration.TotalSeconds, 1);
    }

    /// <summary>
    /// Creates a rumble that goes from one strength to another, such as an engine that stops.
    /// </summary>
    /// <param name="from">How strong it is at the start, from 0 to 1.</param>
    /// <param name="to">How strong it is at the end, from 0 to 1.</param>
    /// <param name="duration">How long the rumble lasts.</param>
    /// <returns>The effect, ready to play.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="duration"/> is negative.</exception>
    public static RumbleEffect Fade(float from, float to, TimeSpan duration)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(duration, TimeSpan.Zero);
        return new RumbleEffect(Shape.Fade, from, to, duration.TotalSeconds, 1);
    }

    /// <summary>
    /// Creates a few hits in a row, with a pause as long as a hit between them.
    /// </summary>
    /// <param name="strength">How strong each hit is, from 0 to 1.</param>
    /// <param name="length">How long each hit and each pause last.</param>
    /// <param name="count">How many hits there are, 1 or more.</param>
    /// <returns>The effect, ready to play.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative, or <paramref name="count"/> is less than 1.</exception>
    public static RumbleEffect Pulse(float strength, TimeSpan length, int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(length, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        return new RumbleEffect(Shape.Pulse, strength, strength, length.TotalSeconds, count);
    }

    /// <summary>
    /// Describes the effect for the logs, such as <c>Fade from 1 to 0 over 2 s</c>.
    /// </summary>
    /// <returns>The kind of effect, its strength and how long it lasts.</returns>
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
