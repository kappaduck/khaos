// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// Makes an action that goes from -1 to 1, such as steering.
/// </summary>
/// <remarks>
/// Put it on a value of the enum marked <see cref="InputActionsAttribute"/>, several times for more keys and sticks.
/// The one that goes furthest wins.
/// </remarks>
[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
[Conditional("KHAOS_INPUT_ACTIONS_METADATA")]
public sealed class AxisAttribute : Attribute
{
    /// <summary>
    /// Creates an axis without a key yet, for the settings or <see cref="InputAxis.Rebind"/> to give one.
    /// </summary>
    public AxisAttribute()
    {
    }

    /// <summary>
    /// Creates an axis from one key, at 0 when it is up and at 1 when it is down.
    /// </summary>
    /// <param name="key">The key.</param>
    public AxisAttribute(Scancode key) => _ = key;

    /// <summary>
    /// Creates an axis from two keys, one for each side.
    /// </summary>
    /// <param name="negative">The key that goes to -1.</param>
    /// <param name="positive">The key that goes to 1.</param>
    public AxisAttribute(Scancode negative, Scancode positive) => _ = (negative, positive);

    /// <summary>
    /// Creates an axis from one button of a gamepad, at 0 when it is up and at 1 when it is down.
    /// </summary>
    /// <param name="button">The button of the gamepad.</param>
    public AxisAttribute(GamepadButton button) => _ = button;

    /// <summary>
    /// Creates an axis from two buttons of a gamepad, one for each side.
    /// </summary>
    /// <param name="negative">The button that goes to -1.</param>
    /// <param name="positive">The button that goes to 1.</param>
    public AxisAttribute(GamepadButton negative, GamepadButton positive) => _ = (negative, positive);

    /// <summary>
    /// Creates an axis from a stick or a trigger of a gamepad. A trigger goes from 0 to 1.
    /// </summary>
    /// <param name="axis">The trigger, or the direction of the stick.</param>
    public AxisAttribute(GamepadAxis axis) => _ = axis;
}
