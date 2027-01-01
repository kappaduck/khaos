// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// Makes an action that is down or up, such as a jump.
/// </summary>
/// <remarks>
/// Put it on a value of the enum marked <see cref="InputActionsAttribute"/>, several times for more keys and buttons.
/// </remarks>
[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
[Conditional("KHAOS_INPUT_ACTIONS_METADATA")]
public sealed class ButtonAttribute : Attribute
{
    /// <summary>
    /// Creates a button without a key yet, for the settings or <see cref="InputButton.Rebind"/> to give one.
    /// </summary>
    public ButtonAttribute()
    {
    }

    /// <summary>
    /// Creates a button from a key.
    /// </summary>
    /// <param name="key">The key.</param>
    public ButtonAttribute(Scancode key) => _ = key;

    /// <summary>
    /// Creates a button from a button of the mouse.
    /// </summary>
    /// <param name="button">The button of the mouse.</param>
    public ButtonAttribute(MouseButton button) => _ = button;

    /// <summary>
    /// Creates a button from the wheel of the mouse, with one press for each notch.
    /// </summary>
    /// <param name="wheel">The way that the wheel turns.</param>
    public ButtonAttribute(MouseWheel wheel) => _ = wheel;

    /// <summary>
    /// Creates a button from a button of a gamepad.
    /// </summary>
    /// <param name="button">The button of the gamepad.</param>
    public ButtonAttribute(GamepadButton button) => _ = button;

    /// <summary>
    /// Creates a button from a key and a button of a gamepad.
    /// </summary>
    /// <param name="key">The key.</param>
    /// <param name="button">The button of the gamepad.</param>
    public ButtonAttribute(Scancode key, GamepadButton button) => _ = (key, button);

    /// <summary>
    /// Creates a button from two keys. Either one works.
    /// </summary>
    /// <param name="first">The first key.</param>
    /// <param name="second">The second key.</param>
    public ButtonAttribute(Scancode first, Scancode second) => _ = (first, second);

    /// <summary>
    /// Creates a button from two keys and a button of a gamepad. Any of them works.
    /// </summary>
    /// <param name="first">The first key.</param>
    /// <param name="second">The second key.</param>
    /// <param name="button">The button of the gamepad.</param>
    public ButtonAttribute(Scancode first, Scancode second, GamepadButton button) => _ = (first, second, button);

    /// <summary>
    /// Creates a button from a button of the mouse and a button of a gamepad.
    /// </summary>
    /// <param name="mouse">The button of the mouse.</param>
    /// <param name="button">The button of the gamepad.</param>
    public ButtonAttribute(MouseButton mouse, GamepadButton button) => _ = (mouse, button);
}
