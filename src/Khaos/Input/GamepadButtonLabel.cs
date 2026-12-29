// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input;

/// <summary>
/// What is printed on a face button of a gamepad, to show the right prompt to the player.
/// </summary>
public enum GamepadButtonLabel
{
    /// <summary>The label is not known, or the button is not a face button.</summary>
    Unknown = 0,

    /// <summary>The letter A.</summary>
    A = 1,

    /// <summary>The letter B.</summary>
    B = 2,

    /// <summary>The letter X.</summary>
    X = 3,

    /// <summary>The letter Y.</summary>
    Y = 4,

    /// <summary>The cross of a PlayStation gamepad.</summary>
    Cross = 5,

    /// <summary>The circle of a PlayStation gamepad.</summary>
    Circle = 6,

    /// <summary>The square of a PlayStation gamepad.</summary>
    Square = 7,

    /// <summary>The triangle of a PlayStation gamepad.</summary>
    Triangle = 8
}
