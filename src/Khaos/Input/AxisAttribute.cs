// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// Makes a value of the <see cref="InputActionsAttribute"/> enum an action that reads from -1 to 1, such as steering,
/// with the bindings it starts with.
/// </summary>
/// <remarks>
/// Add it more than once to give the action more bindings. The binding that pushes furthest gives the value.
/// </remarks>
[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
[Conditional("KHAOS_INPUT_ACTIONS_METADATA")]
public sealed class AxisAttribute : Attribute
{
    /// <summary>
    /// Makes an axis with no binding yet, for the settings or <see cref="InputAxis.Rebind"/> to give one.
    /// </summary>
    public AxisAttribute()
    {
    }

    /// <summary>
    /// Makes an axis driven by one key, from 0 when it is up to 1 when it is held.
    /// </summary>
    /// <param name="key">The key.</param>
    public AxisAttribute(Scancode key) => _ = key;

    /// <summary>
    /// Makes an axis driven by two keys, -1 for the first one and 1 for the second one.
    /// </summary>
    /// <param name="negative">The key that pushes the axis to -1.</param>
    /// <param name="positive">The key that pushes the axis to 1.</param>
    public AxisAttribute(Scancode negative, Scancode positive) => _ = (negative, positive);

    /// <summary>
    /// Makes an axis driven by one button of a gamepad, from 0 when it is up to 1 when it is held.
    /// </summary>
    /// <param name="button">The button of the gamepad.</param>
    public AxisAttribute(GamepadButton button) => _ = button;

    /// <summary>
    /// Makes an axis driven by two buttons of a gamepad, -1 for the first one and 1 for the second one.
    /// </summary>
    /// <param name="negative">The button that pushes the axis to -1.</param>
    /// <param name="positive">The button that pushes the axis to 1.</param>
    public AxisAttribute(GamepadButton negative, GamepadButton positive) => _ = (negative, positive);

    /// <summary>
    /// Makes an axis driven by an axis of a gamepad: a stick direction, or a trigger from 0 to 1.
    /// </summary>
    /// <param name="axis">The axis of the gamepad.</param>
    public AxisAttribute(GamepadAxis axis) => _ = axis;
}
