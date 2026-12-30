// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// Makes a value of the <see cref="InputActionsAttribute"/> enum an action that is held or not, such as jump, with the
/// keys and buttons it starts with.
/// </summary>
/// <remarks>
/// Add it more than once to give the action more bindings.
/// </remarks>
[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
[Conditional("KHAOS_INPUT_ACTIONS_METADATA")]
public sealed class ButtonAttribute : Attribute
{
    /// <summary>
    /// Makes a button with no binding yet, for the settings or <see cref="InputButton.Rebind"/> to give one.
    /// </summary>
    public ButtonAttribute()
    {
    }

    /// <summary>
    /// Makes a button driven by a key.
    /// </summary>
    /// <param name="key">The key.</param>
    public ButtonAttribute(Scancode key) => _ = key;

    /// <summary>
    /// Makes a button driven by a button of the mouse.
    /// </summary>
    /// <param name="button">The button of the mouse.</param>
    public ButtonAttribute(MouseButton button) => _ = button;

    /// <summary>
    /// Makes a button driven by the wheel of the mouse, one press for each notch.
    /// </summary>
    /// <param name="wheel">The way the wheel turns.</param>
    public ButtonAttribute(MouseWheel wheel) => _ = wheel;

    /// <summary>
    /// Makes a button driven by a button of a gamepad.
    /// </summary>
    /// <param name="button">The button of the gamepad.</param>
    public ButtonAttribute(GamepadButton button) => _ = button;

    /// <summary>
    /// Makes a button driven by a key and by a button of a gamepad.
    /// </summary>
    /// <param name="key">The key.</param>
    /// <param name="button">The button of the gamepad.</param>
    public ButtonAttribute(Scancode key, GamepadButton button) => _ = (key, button);

    /// <summary>
    /// Makes a button driven by either of two keys.
    /// </summary>
    /// <param name="first">The first key.</param>
    /// <param name="second">The second key.</param>
    public ButtonAttribute(Scancode first, Scancode second) => _ = (first, second);

    /// <summary>
    /// Makes a button driven by either of two keys and by a button of a gamepad.
    /// </summary>
    /// <param name="first">The first key.</param>
    /// <param name="second">The second key.</param>
    /// <param name="button">The button of the gamepad.</param>
    public ButtonAttribute(Scancode first, Scancode second, GamepadButton button) => _ = (first, second, button);

    /// <summary>
    /// Makes a button driven by a button of the mouse and by a button of a gamepad.
    /// </summary>
    /// <param name="mouse">The button of the mouse.</param>
    /// <param name="button">The button of the gamepad.</param>
    public ButtonAttribute(MouseButton mouse, GamepadButton button) => _ = (mouse, button);
}
