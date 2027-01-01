// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Globalization;
using System.Numerics;

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// How the game waits for the screen before it shows a frame.
/// </summary>
/// <remarks>
/// <see cref="Enabled"/> by default. In the browser, it does nothing, since the page always follows the screen.
/// </remarks>
public readonly struct VSync : IEqualityOperators<VSync, VSync, bool>, IEquatable<VSync>
{
    private const int AdaptiveInterval = -1;
    private const string AdaptiveName = "adaptive";
    private const int MaxRefreshes = 4;

    private VSync(int interval) => Interval = interval;

    /// <summary>
    /// Waits for the screen, but shows a late frame right away.
    /// </summary>
    /// <remarks>
    /// The picture can tear a little, but the game does not stutter. When the graphics card cannot do it, the game uses
    /// <see cref="Enabled"/>.
    /// </remarks>
    public static VSync Adaptive => new(AdaptiveInterval);

    /// <summary>
    /// Does not wait for the screen, so the game draws as fast as it can.
    /// </summary>
    public static VSync Disabled => default;

    /// <summary>
    /// Shows one frame each time the screen refreshes.
    /// </summary>
    public static VSync Enabled => new(1);

    internal int Interval { get; }

    /// <inheritdoc/>
    public static bool operator ==(VSync left, VSync right) => left.Equals(right);

    /// <inheritdoc/>
    public static bool operator !=(VSync left, VSync right) => !left.Equals(right);

    /// <summary>
    /// Shows one frame, then waits for several refreshes of the screen.
    /// </summary>
    /// <remarks>
    /// <c>Every(2)</c> gives 30 frames per second on a screen that refreshes 60 times. When the graphics card cannot do
    /// it, the game uses <see cref="Enabled"/>.
    /// </remarks>
    /// <param name="refreshes">How many refreshes each frame lasts, from 1 to 4.</param>
    /// <returns>What to give to <see cref="GraphicsOptions.VSync"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="refreshes"/> is not from 1 to 4.</exception>
    public static VSync Every(int refreshes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(refreshes);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(refreshes, MaxRefreshes);

        return new(refreshes);
    }

    /// <inheritdoc/>
    public bool Equals(VSync other) => Interval == other.Interval;

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is VSync vsync && Equals(vsync);

    /// <inheritdoc/>
    public override int GetHashCode() => Interval.GetHashCode();

    /// <summary>
    /// Gives its name, such as <c>Enabled</c> or <c>Every(2)</c>.
    /// </summary>
    /// <returns>The name.</returns>
    public override string ToString() => Interval switch
    {
        0 => nameof(Disabled),
        1 => nameof(Enabled),
        AdaptiveInterval => nameof(Adaptive),
        _ => $"{nameof(Every)}({Interval.ToString(CultureInfo.InvariantCulture)})",
    };

    internal static bool TryParse(ReadOnlySpan<char> value, out VSync vsync)
    {
        value = value.Trim();

        if (bool.TryParse(value, out bool enabled))
        {
            vsync = enabled ? Enabled : Disabled;
            return true;
        }

        if (value.Equals(AdaptiveName, StringComparison.OrdinalIgnoreCase))
        {
            vsync = Adaptive;
            return true;
        }

        if (int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int refreshes) && refreshes <= MaxRefreshes)
        {
            vsync = new VSync(refreshes);
            return true;
        }

        vsync = default;
        return false;
    }
}
