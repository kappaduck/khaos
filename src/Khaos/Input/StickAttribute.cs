// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// Makes an action that is a direction, such as walking.
/// </summary>
/// <remarks>
/// Put it on a value of the enum marked <see cref="InputActionsAttribute"/>, several times for more keys and sticks.
/// The one that goes furthest wins.
/// </remarks>
[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
[Conditional("KHAOS_INPUT_ACTIONS_METADATA")]
public sealed class StickAttribute : Attribute
{
    /// <summary>
    /// Creates a stick without a key yet, for the settings or <see cref="InputStick.Rebind"/> to give one.
    /// </summary>
    public StickAttribute()
    {
    }

    /// <summary>
    /// Creates a stick from four keys.
    /// </summary>
    /// <param name="left">The key that goes left.</param>
    /// <param name="right">The key that goes right.</param>
    /// <param name="up">The key that goes up.</param>
    /// <param name="down">The key that goes down.</param>
    public StickAttribute(Scancode left, Scancode right, Scancode up, Scancode down) => _ = (left, right, up, down);

    /// <summary>
    /// Creates a stick from four buttons of a gamepad, such as the D-pad.
    /// </summary>
    /// <param name="left">The button that goes left.</param>
    /// <param name="right">The button that goes right.</param>
    /// <param name="up">The button that goes up.</param>
    /// <param name="down">The button that goes down.</param>
    public StickAttribute(GamepadButton left, GamepadButton right, GamepadButton up, GamepadButton down) => _ = (left, right, up, down);

    /// <summary>
    /// Creates a stick from a stick of a gamepad.
    /// </summary>
    /// <param name="stick">The stick of the gamepad.</param>
    public StickAttribute(GamepadStick stick) => _ = stick;
}
