// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;

namespace KappaDuck.Khaos.Input.Gamepads;

internal static class RadialDeadZone
{
    internal const float Default = 0.15f;
    internal const float Largest = 0.95f;

    internal static Vector2 Apply(Vector2 stick, float deadZone)
    {
        float length = stick.Length();

        if (length <= deadZone)
            return Vector2.Zero;

        float rescaled = MathF.Min((length - deadZone) / (1f - deadZone), 1f);

        return stick / length * rescaled;
    }
}
