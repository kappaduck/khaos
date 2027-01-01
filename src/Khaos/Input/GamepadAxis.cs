// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input;

/// <summary>
/// A part of a gamepad that moves little by little, a stick or a trigger.
/// </summary>
public enum GamepadAxis
{
    /// <summary>The left stick, from left at -1 to right at 1.</summary>
    LeftX = 0,

    /// <summary>The left stick, from up at -1 to down at 1.</summary>
    LeftY = 1,

    /// <summary>The right stick, from left at -1 to right at 1.</summary>
    RightX = 2,

    /// <summary>The right stick, from up at -1 to down at 1.</summary>
    RightY = 3,

    /// <summary>The left trigger, from 0 to 1 when it is fully pressed.</summary>
    LeftTrigger = 4,

    /// <summary>The right trigger, from 0 to 1 when it is fully pressed.</summary>
    RightTrigger = 5
}
