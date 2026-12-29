// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input;

/// <summary>
/// A stick direction or a trigger of a gamepad, something that moves by degrees.
/// </summary>
public enum GamepadAxis
{
    /// <summary>The left stick, from left (-1) to right (1).</summary>
    LeftX = 0,

    /// <summary>The left stick, from up (-1) to down (1).</summary>
    LeftY = 1,

    /// <summary>The right stick, from left (-1) to right (1).</summary>
    RightX = 2,

    /// <summary>The right stick, from up (-1) to down (1).</summary>
    RightY = 3,

    /// <summary>The left trigger, from released (0) to fully pressed (1).</summary>
    LeftTrigger = 4,

    /// <summary>The right trigger, from released (0) to fully pressed (1).</summary>
    RightTrigger = 5
}
