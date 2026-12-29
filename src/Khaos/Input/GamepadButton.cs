// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input;

/// <summary>
/// A button of a gamepad, named after where it is and not after what is printed on it. <see cref="South"/> is the
/// bottom face button on every gamepad, so the controls of a game feel the same on all of them.
/// </summary>
/// <remarks>
/// To show the player what is printed on a face button, use <see cref="Gamepad.GetLabel"/>.
/// </remarks>
public enum GamepadButton
{
    /// <summary>The bottom face button. A on an Xbox gamepad, Cross on a PlayStation one, B on a Nintendo one.</summary>
    South = 0,

    /// <summary>The right face button. B on an Xbox gamepad, Circle on a PlayStation one, A on a Nintendo one.</summary>
    East = 1,

    /// <summary>The left face button. X on an Xbox gamepad, Square on a PlayStation one, Y on a Nintendo one.</summary>
    West = 2,

    /// <summary>The top face button. Y on an Xbox gamepad, Triangle on a PlayStation one, X on a Nintendo one.</summary>
    North = 3,

    /// <summary>The small button left of the center. View on an Xbox gamepad, Create on a PlayStation one, - on a Nintendo one.</summary>
    Back = 4,

    /// <summary>The button of the brand, at the center. It often opens a menu of the system, so a game rarely gets it.</summary>
    Guide = 5,

    /// <summary>The small button right of the center. Menu on an Xbox gamepad, Options on a PlayStation one, + on a Nintendo one.</summary>
    Start = 6,

    /// <summary>The left stick, pressed like a button.</summary>
    LeftStick = 7,

    /// <summary>The right stick, pressed like a button.</summary>
    RightStick = 8,

    /// <summary>The left button on the top edge, above the trigger.</summary>
    LeftShoulder = 9,

    /// <summary>The right button on the top edge, above the trigger.</summary>
    RightShoulder = 10,

    /// <summary>Up on the directional pad.</summary>
    DPadUp = 11,

    /// <summary>Down on the directional pad.</summary>
    DPadDown = 12,

    /// <summary>Left on the directional pad.</summary>
    DPadLeft = 13,

    /// <summary>Right on the directional pad.</summary>
    DPadRight = 14,

    /// <summary>An extra button, such as Share on an Xbox gamepad or Capture on a Nintendo one.</summary>
    Misc1 = 15,

    /// <summary>The first paddle under the right hand.</summary>
    RightPaddle1 = 16,

    /// <summary>The first paddle under the left hand.</summary>
    LeftPaddle1 = 17,

    /// <summary>The second paddle under the right hand.</summary>
    RightPaddle2 = 18,

    /// <summary>The second paddle under the left hand.</summary>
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
