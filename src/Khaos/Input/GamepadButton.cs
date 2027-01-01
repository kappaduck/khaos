// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input;

/// <summary>
/// A button of a gamepad, by its place and not by what is printed on it. <see cref="South"/> is the bottom face button
/// of every gamepad.
/// </summary>
/// <remarks>
/// To show the player what is printed on it, use <see cref="Gamepad.GetLabel"/>.
/// </remarks>
public enum GamepadButton
{
    /// <summary>The bottom face button. A on Xbox, Cross on PlayStation, B on Nintendo.</summary>
    South = 0,

    /// <summary>The right face button. B on Xbox, Circle on PlayStation, A on Nintendo.</summary>
    East = 1,

    /// <summary>The left face button. X on Xbox, Square on PlayStation, Y on Nintendo.</summary>
    West = 2,

    /// <summary>The top face button. Y on Xbox, Triangle on PlayStation, X on Nintendo.</summary>
    North = 3,

    /// <summary>The small button on the left of the center. View on Xbox, Create on PlayStation, - on Nintendo.</summary>
    Back = 4,

    /// <summary>The button with the logo, in the center. The system often keeps it for itself.</summary>
    Guide = 5,

    /// <summary>The small button on the right of the center. Menu on Xbox, Options on PlayStation, + on Nintendo.</summary>
    Start = 6,

    /// <summary>The left stick, pressed like a button.</summary>
    LeftStick = 7,

    /// <summary>The right stick, pressed like a button.</summary>
    RightStick = 8,

    /// <summary>The left button on the top, above the trigger.</summary>
    LeftShoulder = 9,

    /// <summary>The right button on the top, above the trigger.</summary>
    RightShoulder = 10,

    /// <summary>Up, on the D-pad.</summary>
    DPadUp = 11,

    /// <summary>Down, on the D-pad.</summary>
    DPadDown = 12,

    /// <summary>Left, on the D-pad.</summary>
    DPadLeft = 13,

    /// <summary>Right, on the D-pad.</summary>
    DPadRight = 14,

    /// <summary>An extra button, such as Share on Xbox or Capture on Nintendo.</summary>
    Misc1 = 15,

    /// <summary>The first paddle on the back, under the right hand.</summary>
    RightPaddle1 = 16,

    /// <summary>The first paddle on the back, under the left hand.</summary>
    LeftPaddle1 = 17,

    /// <summary>The second paddle on the back, under the right hand.</summary>
    RightPaddle2 = 18,

    /// <summary>The second paddle on the back, under the left hand.</summary>
    LeftPaddle2 = 19,

    /// <summary>The touchpad of a PlayStation gamepad, pressed like a button.</summary>
    Touchpad = 20,

    /// <summary>A second extra button.</summary>
    Misc2 = 21,

    /// <summary>A third extra button.</summary>
    Misc3 = 22,

    /// <summary>A fourth extra button.</summary>
    Misc4 = 23,

    /// <summary>A fifth extra button.</summary>
    Misc5 = 24,

    /// <summary>A sixth extra button.</summary>
    Misc6 = 25
}
