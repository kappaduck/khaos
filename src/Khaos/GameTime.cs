// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos;

/// <summary>
/// The time that <see cref="Game2D.FixedUpdate"/> and <see cref="Game2D.Update"/> receive.
/// </summary>
public readonly record struct GameTime
{
    private readonly bool _fromLoop;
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

        _fromLoop = true;
        _realDelta = realDelta;
        _realTotal = realTotal;
    }

    /// <summary>
    /// The time since the last step or the last frame, in seconds. Multiply a speed by it to know how far to move.
    /// </summary>
    public float Delta { get; init; }

    /// <summary>
    /// The same moment in real time, for what keeps going while <see cref="GameClock"/> slows the game down or freezes it.
    /// </summary>
    public GameTime Real => _fromLoop ? new GameTime(_realDelta, _realTotal, Tick) : this;

    /// <summary>
    /// The number of the step or of the frame. The first one is 1.
    /// </summary>
    public long Tick { get; init; }

    /// <summary>
    /// The time counted since the game started, in seconds.
    /// </summary>
    public double Total { get; init; }

    private float RealDelta => _fromLoop ? _realDelta : Delta;

    private double RealTotal => _fromLoop ? _realTotal : Total;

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
    public override int GetHashCode() => Tick.GetHashCode();

    /// <inheritdoc/>
    public override string ToString() => $"GameTime {{ Delta = {Delta}, Total = {Total}, Tick = {Tick} }}";
}
