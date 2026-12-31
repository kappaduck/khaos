// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input.Gamepads;

internal readonly record struct MotorStrengths(float Strong, float Weak)
{
    private const float SmallestStep = 0.05f;

    internal bool IsFarFrom(MotorStrengths other) => IsFar(Strong, other.Strong) || IsFar(Weak, other.Weak);

    private static bool IsFar(float strength, float other)
        => strength == 0f != (other == 0f) || MathF.Abs(strength - other) >= SmallestStep;
}
