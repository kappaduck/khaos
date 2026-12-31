// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input.Gamepads;

internal readonly record struct MotorCommand(ushort Strong, ushort Weak, uint Milliseconds)
{
    internal static MotorCommand Stop => default;

    internal static MotorCommand For(MotorStrengths strengths, TimeSpan duration)
    {
        if (duration == TimeSpan.Zero)
            return Stop;

        double milliseconds = Math.Min(Math.Ceiling(duration.TotalMilliseconds), uint.MaxValue);
        return new MotorCommand(ToNative(strengths.Strong), ToNative(strengths.Weak), (uint)milliseconds);
    }

    internal MotorCommand ScaledBy(float strength) => this with { Strong = Scaled(Strong, strength), Weak = Scaled(Weak, strength) };

    private static ushort Scaled(ushort motor, float strength) => (ushort)MathF.Round(motor * strength);

    private static ushort ToNative(float strength) => (ushort)MathF.Round((strength > 0f ? MathF.Min(strength, 1f) : 0f) * ushort.MaxValue);
}
