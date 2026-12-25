// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos;

/// <summary>
/// Represents where a clock of the game stands.
/// </summary>
public readonly record struct GameTime
{
    private readonly bool _fromTheLoop;
    private readonly float _realDelta;
    private readonly double _realTotal;

    internal GameTime(float delta, double total, long tick) : this(delta, total, tick, delta, total)
    {
    }

    internal GameTime(float delta, double total, long tick, float realDelta, double realTotal)
    {
        Delta = delta;
        Total = total;
        Tick = tick;

        _fromTheLoop = true;
        _realDelta = realDelta;
        _realTotal = realTotal;
    }

    /// <summary>
    /// Gets the time since the previous tick, in seconds.
    /// </summary>
    public float Delta { get; init; }

    /// <summary>
    /// Gets the same tick in real time, which does not slow down or freeze.
    /// </summary>
    public GameTime Real => _fromTheLoop ? new GameTime(_realDelta, _realTotal, Tick) : this;

    /// <summary>
    /// Gets the time this clock has counted since the game started, in seconds.
    /// </summary>
    public double Total { get; init; }

    /// <summary>
    /// Gets how many times this clock has ticked, this tick included.
    /// </summary>
    public long Tick { get; init; }

    private float RealDelta => _fromTheLoop ? _realDelta : Delta;

    private double RealTotal => _fromTheLoop ? _realTotal : Total;

    /// <inheritdoc/>
    public bool Equals(GameTime other)
    {
        return Delta.Equals(other.Delta)
            && Total.Equals(other.Total)
            && Tick == other.Tick
            && RealDelta.Equals(other.RealDelta)
            && RealTotal.Equals(other.RealTotal);
    }

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Delta, Total, Tick, RealDelta, RealTotal);

    /// <inheritdoc/>
    public override string ToString() => $"GameTime {{ Delta = {Delta}, Total = {Total}, Tick = {Tick} }}";
}
