// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// Makes a value of the <see cref="InputActionsAttribute"/> enum an action that reads a direction, such as moving,
/// with the bindings it starts with.
/// </summary>
/// <remarks>
/// Add it more than once to give the action more bindings. The binding that pushes furthest gives the direction.
/// </remarks>
[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
[Conditional("KHAOS_INPUT_ACTIONS_METADATA")]
public sealed class StickAttribute : Attribute
{
    /// <summary>
    /// Makes a stick with no binding yet, for the settings or <see cref="InputStick.Rebind"/> to give one.
    /// </summary>
    public StickAttribute()
    {
    }

    /// <summary>
    /// Makes a stick driven by four keys.
    /// </summary>
    /// <param name="left">The key that points left.</param>
    /// <param name="right">The key that points right.</param>
    /// <param name="up">The key that points up.</param>
    /// <param name="down">The key that points down.</param>
    public StickAttribute(Scancode left, Scancode right, Scancode up, Scancode down) => _ = (left, right, up, down);

    /// <summary>
    /// Makes a stick driven by four buttons of a gamepad, such as the directional pad.
    /// </summary>
    /// <param name="left">The button that points left.</param>
    /// <param name="right">The button that points right.</param>
    /// <param name="up">The button that points up.</param>
    /// <param name="down">The button that points down.</param>
    public StickAttribute(GamepadButton left, GamepadButton right, GamepadButton up, GamepadButton down) => _ = (left, right, up, down);

    /// <summary>
    /// Makes a stick driven by a stick of a gamepad.
    /// </summary>
    /// <param name="stick">The stick of the gamepad.</param>
    public StickAttribute(GamepadStick stick) => _ = stick;
}
