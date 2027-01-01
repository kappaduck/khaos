// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;
using System.ComponentModel;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// The actions of your game, such as <c>Actions.Jump</c>.
/// </summary>
/// <remarks>
/// Each value of the enum marked <see cref="InputActionsAttribute"/> is a property here. <see cref="Game2D.Actions"/>
/// reads every device, and <see cref="PlayerInput.Actions"/> the ones of one player.
/// </remarks>
public sealed class InputActions
{
    private readonly int _slot;
    private readonly InputActionTable _table;

    internal InputActions(InputActionTable table, int slot)
    {
        _table = table;
        _slot = slot;
    }

    /// <summary>
    /// Whether any key or button just went down, such as for "Press any key".
    /// </summary>
    /// <remarks>
    /// In <see cref="Game2D.FixedUpdate"/>, it counts since the last step, and elsewhere since the last frame. The
    /// sticks, the triggers and the wheel do not count.
    /// </remarks>
    public bool AnyPressed => _table.AnyPressed(_slot);

    /// <summary>
    /// Reads an action that goes from -1 to 1. Use its own property instead, such as <c>Actions.Steer</c>.
    /// </summary>
    /// <param name="action">The place of the action in its enum, from 0.</param>
    /// <returns>The action.</returns>
    /// <exception cref="InvalidOperationException">The action is not an axis, or the game has no action at that place.</exception>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public InputAxis Axis(int action)
    {
        _table.ThrowUnlessKind(action, InputActionKind.Axis);

        return new InputAxis(_table, _slot, action);
    }

    /// <summary>
    /// Reads an action that is down or up. Use its own property instead, such as <c>Actions.Jump</c>.
    /// </summary>
    /// <param name="action">The place of the action in its enum, from 0.</param>
    /// <returns>The action.</returns>
    /// <exception cref="InvalidOperationException">The action is not a button, or the game has no action at that place.</exception>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public InputButton Button(int action)
    {
        _table.ThrowUnlessKind(action, InputActionKind.Button);

        return new InputButton(_table, _slot, action);
    }

    /// <summary>
    /// Reads an action that is a direction. Use its own property instead, such as <c>Actions.Move</c>.
    /// </summary>
    /// <param name="action">The place of the action in its enum, from 0.</param>
    /// <returns>The action.</returns>
    /// <exception cref="InvalidOperationException">The action is not a stick, or the game has no action at that place.</exception>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public InputStick Stick(int action)
    {
        _table.ThrowUnlessKind(action, InputActionKind.Stick);

        return new InputStick(_table, _slot, action);
    }
}
